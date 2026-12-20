import { GraphTokenService } from '../graph-token';
import { AppState } from '../appstate';
/**
 * Normalize scheduled start/finish for Dataverse/PSS.
 *
 * CRITICAL — do NOT strip UTC date prefix:
 *   `2026-04-08T18:30:00Z` is 9 Apr in India; `2026-04-08T00:00:00Z` shows as 8 Apr (−1 day).
 *
 * CRITICAL — do NOT rewrite full ISO via TZ to `YYYY-MM-DDT00:00:00Z`:
 *   That was the failed "timezone fix". India local midnight must stay `…T18:30:00Z`,
 *   not become `…T00:00:00Z` of the calendar day (wrong instant; Finish −1 / duration drift).
 *   Using timezone=UTC on an India instant also collapses to the previous UTC calendar day.
 *
 * Rules:
 *   - Full ISO with time → preserve source instant as-is
 *   - Pure YYYY-MM-DD + non-UTC TZ → local midnight in that TZ as real UTC ISO
 *   - Pure YYYY-MM-DD otherwise → T00:00:00Z
 */
export declare function normalizeDateForDataverse(dateValue: any, timeZone?: string | null): string | null;
/**
 * Calendar day (YYYY-MM-DD) in the project timezone — not the UTC date prefix.
 * `2026-04-08T18:30:00Z` in India Standard Time is 2026-04-09.
 */
export declare function toProjectCalendarDate(value: any, timeZone?: string | null): string;
/**
 * Write instant for Grid Start/Finish: source calendar day as local midnight in `timeZone`.
 * PSS then derives duration from those two instants on the target calendar.
 */
export declare function toScheduleWriteInstant(value: any, timeZone?: string | null): string | null;
export interface BatchOperation {
    httpMethod: 'POST' | 'PATCH' | 'DELETE';
    url: string;
    requestBody?: any;
    operationKey: string;
}
export declare class OperationSetBatch {
    operations: Map<string, BatchOperation>;
    operationIndex: number;
    /** Project/PSS timezone for task start/finish normalize (Windows or IANA). */
    scheduleTimeZone: string | null;
    addCreateBucket(projectId: string, bucket: any, key?: string): string;
    addCreateTask(projectId: string, task: any, key?: string, includeBucketBinding?: boolean): string;
    /**
     * Set parent task on a child task (creates subtask relationship).
     * Must be called AFTER all tasks are created (parent must exist in target).
     */
    addUpdateTaskParent(taskId: string, parentTaskId: string, key?: string): string;
    addUpdateTaskWithBucket(taskId: string, bucketId: string, key?: string): string;
    addCreateResourceAssignment(projectId: string, taskId: string, projectTeamId: string, name?: string, key?: string): string;
    addCreateGoal(projectId: string, goal: any, navPropName?: string, key?: string, options?: {
        minimal?: boolean;
    }): string;
    addCreateSprint(projectId: string, sprint: any, key?: string, navPropName?: string): string;
    addCreateDependency(projectId: string, predecessorTaskId: string, successorTaskId: string, linkType?: number, lagDuration?: number, lagType?: number, key?: string): string;
    addCreateChecklist(projectId: string, taskId: string, checklist: any, navPropCase?: 'pascal' | 'lower', key?: string, useDisplayOrder?: boolean): string;
    addCreateTaskLabel(taskId: string, labelId: string, navPropCase?: 'pascal' | 'lower', key?: string): string;
    addCreateTaskGoal(taskId: string, goalId: string, navPropCase?: 'pascal' | 'lower', key?: string): string;
    getOperations(): BatchOperation[];
}
export declare class DataverseApiService {
    private appState;
    private static readonly PROJECTTASK_ATTR_LOGICAL_BY_DISPLAY_CACHE;
    private static readonly PROJECTTASK_ATTR_METADATA_BY_LOGICAL_CACHE;
    graphTokenService: GraphTokenService;
    private srcHeaders;
    private trgtHeaders;
    private srcPssHeaders;
    private trgtPssHeaders;
    private sourceDataverseUrl;
    private targetDataverseUrl;
    private teamRoleIdCache;
    private systemUserBasicRoleAssigned;
    private pssSessionLastOpenedAt;
    private pssNodeSessions;
    /** null = unknown, true = supported, false = not supported (fallback will always be used) */
    private _lagFieldsSupported;
    /** null = unknown, true = supported, false = org rejects msdyn_projecttaskdependency on msdyn_PssUpdateV1 */
    private _dependencyPssUpdateSupported;
    /**
     * Cache of resolved project-lookup attribute logical names per (tokenName, entityLogicalName).
     * Populated from EntityDefinitions metadata on first call to resolveProjectLookupAttribute.
     * key: `${tokenName}|${entityLogicalName}`  → value: lookup logical name (e.g. "msdyn_project")
     * "" (empty string) means "metadata returned no lookup with target msdyn_project" → caller
     * must use code-side filtering against fetch-all.
     */
    private _projectLookupAttrCache;
    /**
     * Public read accessor for the lag-fields schema probe result.
     * - null: unprobed
     * - true: msdyn_lagduration / msdyn_lagtype are queryable on this org
     * - false: org schema does NOT expose lag fields; writes to those attributes will 400.
     * Callers should skip lag write-back when this returns false and rely on PSS PATCH
     * /links({linkId}) (the authoritative source for the user-visible lag/lead).
     */
    get lagFieldsSupported(): boolean | null;
    constructor(appState: AppState);
    private isSchemaFieldError;
    private isMalformedTokenError;
    private flattenErrorText;
    /** Dataverse missing-privilege 403 — not an expired/missing token. */
    private isPrivilegeMissingError;
    private isAuthOrSessionError;
    private recreateTokenSessionSafe;
    private normalizeGuidLikeId;
    /**
     * Per-entity read-only fields that PSS rejects on msdyn_PssUpdateV1 with errors like
     *   "Input to column <field> is not allowed".
     * These are computed/derived columns owned by the PSS scheduling engine — must NOT be
     * sent on UPDATE. They CAN be sent on CREATE for some entities, so the lists here are
     * UPDATE-only unless noted.
     *
     * Maintain this map as new "Input to column X is not allowed" errors are observed.
     */
    private static readonly READ_ONLY_FIELDS_ON_UPDATE;
    /**
     * Strip read-only / unsupported fields from an entity payload before sending to PSS.
     *
     * Removed always:
     *   - calendar_calendar_rules               (navigation collection)
     *   - All `_xxx_value` lookup fields        (read-only; use @odata.bind instead)
     *   - undefined values
     * Removed only on CREATE (isUpdate=false) when lag schema is unsupported:
     *   - msdyn_lagduration / msdyn_lagtype     (cause 0x80060888 on CREATE in envs without the columns)
     *     On UPDATE these are handled by updateDependencyLagViaPss which already has its own guard.
     * Removed only on UPDATE:
     *   - Per-entity entries from READ_ONLY_FIELDS_ON_UPDATE
     *
     * Logs every stripped field once per call so root-cause is visible in the migration log.
     */
    private sanitizeEntityPayload;
    /**
     * Returns the correct Dataverse base URL for the given token name.
     * Source tokens → sourceDataverseUrl, Target tokens → targetDataverseUrl.
     */
    private getDataverseUrl;
    getTokensFromDb(tokenName: any): Promise<any>;
    setAuthorizationToken(tokenName: string): Promise<void>;
    getHeaders(tokenName: string): any;
    getRequest(apiUrl: string, _headers: any, data?: any, fun_name?: any): Promise<any>;
    postRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<any>;
    patchRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    putRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    deleteRequest(apiUrl: string, _headers: any): Promise<any>;
    getRetryAfterHeaderValue(error: any): any;
    private isTransientNetworkError;
    requestWithThrottleHandling(apiUrl: string, reqType: string, data: any, _headers: any, fun_name: any, tokenName?: string): Promise<any>;
    listProjects(tokenName: string): Promise<any>;
    listAllProjects(tokenName: string): Promise<any[]>;
    getProjectById(tokenName: string, projectId: string): Promise<any>;
    /**
     * Assign project owner via Dataverse Assign action (more reliable than PATCH ownerid).
     */
    assignProjectOwner(tokenName: string, projectId: string, systemUserId: string): Promise<void>;
    /**
     * Personal plans only: set owner + project manager AFTER create via a single project PATCH.
     * CreateProjectV1 must not receive owner/PM binds (undeclared property / ignored owner).
     */
    assignPersonalPlanOwnerAndProjectManager(tokenName: string, projectId: string, ownership: {
        ownerSystemUserId?: string;
        projectManagerSystemUserId?: string;
    }): Promise<{
        applied: string[];
        warnings: string[];
    }>;
    createProject(tokenName: string, srcPremiumPlanInfo: {
        subject: string;
        description?: string;
        scheduleMode?: number;
        scheduledStart?: string;
        scheduledEnd?: string;
        TargetGroupId?: string;
    }): Promise<any>;
    /**()
     * Creates a Planner Premium project and links it to an existing M365 Group.
     * Steps:
     *  1. Find or create a Dataverse Team linked to the M365 Group (AAD Object ID)
     *  2. Create the project using msdyn_CreateProjectV1 action with the team as owner
     *     (this also creates a default bucket automatically)
     */
    createProjectWithGroup(tokenName: string, projectData: {
        msdyn_subject: string;
        msdyn_scheduledstart?: string;
        msdyn_scheduledend?: string;
        msdyn_description?: string;
        [key: string]: any;
    }, groupId: string, groupName?: string, personalOwnership?: {
        ownerSystemUserId?: string;
        projectManagerSystemUserId?: string;
    }): Promise<any>;
    /**
     * Find a Dataverse Team by its Azure AD Group Object ID
     */
    getTeamIdByGroupId(tokenName: string, groupId: string): Promise<string | null>;
    /**
     * Create a Dataverse Team linked to an M365 Group (AAD Object ID).
     * teamtype = 3 (AAD Office Group), membershiptype = 0 (Members)
     */
    createTeamForGroup(tokenName: string, groupId: string, teamName: string): Promise<string>;
    /**
     * Assign suitable Dataverse security roles to a team.
     * Assigns 'Basic User' (enables JIT systemuser provisioning for M365 group members
     * on sign-in) plus any Project-specific role found. Each role is associated via the
     * teamroles_association N:N relationship. Idempotent: already-linked roles are ignored.
     */
    teamsRoleAssign(tokenName: string, teamId: string): Promise<void>;
    /**
     * Resolve all suitable roles for a planner team. Returns both a JIT-enabling role
     * ('Basic User') and a Project-access role when available. Each role is looked up
     * in the team's business unit.
     */
    private resolvePlannerTeamRoleIds;
    /**
     * Look up the first role matching any of the supplied names, preferring the team's BU.
     */
    private resolveRoleIdByNames;
    /**
     * Assign 'Basic User' role directly to a systemuser (independent of any team).
     * Required for users who are assigned to tasks but are not in the project M365 group,
     * so they have the Dataverse privileges to be assigned as a bookable resource / task owner.
     * Idempotent and best-effort: failures are logged but do not throw.
     */
    assignBasicUserRoleToSystemUser(tokenName: string, systemUserId: string): Promise<void>;
    /**
     * Resolve a suitable Dataverse security role for newly created planner teams.
     * Uses dynamic lookup per tenant to avoid hardcoded GUID failures across environments.
     */
    private resolvePlannerTeamRoleId;
    private getTeamBusinessUnitId;
    /**
     * Batch-resolve Dataverse Team IDs to M365 Group IDs (azureactivedirectoryobjectid).
     * Only returns mappings for teams with teamtype=3 (AAD Office Group).
     * Chunks requests into batches of 15 to stay within OData filter limits.
     */
    getGroupIdsByTeamIds(tokenName: string, teamIds: string[]): Promise<Map<string, string>>;
    updateProject(tokenName: string, projectId: string, projectData: {
        [key: string]: any;
    }): Promise<any>;
    /**
     * Best-effort copy of project-level calendar behavior flags (Plan Details UI mode/toggles).
     * These settings can be separate from calendar entity/rules data.
     */
    copyProjectCalendarBehaviorSettings(sourceTokenName: string, targetTokenName: string, sourceProjectId: string, targetProjectId: string): Promise<{
        attempted: number;
        applied: number;
        appliedFields: string[];
    }>;
    getProjectCalendarId(tokenName: string, projectId: string): Promise<string | null>;
    updateProjectCalendar(tokenName: string, projectId: string, calendarId: string): Promise<any>;
    recalculateProject(tokenName: string, projectId: string): Promise<any>;
    /**
     * Fetch calendarrule records for a given calendar using FetchXML.
     *
     * Both OData approaches are unsupported by the Dataverse Web API:
     *   - $expand=calendarrules → "Could not find a property named 'calendarrules'"
     *   - calendarrules?$filter=_calendarid_value eq → "RetrieveMultiple does not support calendarrule"
     *
     * FetchXML targets the logical entity name 'calendarrule' (singular) and filters by the
     * calendarid attribute directly, which works on all Dataverse environments.
     */
    private getCalendarRules;
    /**
     * Read a calendar entity (standard D365 'calendars' entity) and its rules.
     *
     * Rules are fetched via FetchXML — both OData $expand and $filter approaches are
     * unsupported by the Dataverse Web API for the calendarrule entity.
     */
    getCalendarEntity(tokenName: string, calendarId: string): Promise<any>;
    /**
     * Update a calendar entity (standard D365 'calendars' entity).
     * Direct PATCH on calendars is allowed (it's not PSS-protected).
     */
    updateCalendarEntity(tokenName: string, calendarId: string, calendarData: any): Promise<any>;
    createCalendarEntity(tokenName: string, calendarData: any): Promise<any>;
    /**
     * Copy calendar settings from a source project's calendar to a target project.
     *
     * Correct flow (based on Dataverse API constraints):
     *   1. Read source calendarrules (queried separately — NOT via $expand)
     *   2. Transform rules to PSS format
     *   3. Call PSS CreateProjectCalendar on target
     *
     * IMPORTANT: Do NOT create a Dataverse calendar entity — it's business-owned and
     * requires owningbusinessunit. PSS CreateProjectCalendar handles calendar creation
     * internally; creating one manually is unnecessary and error-prone.
     */
    buildPssCreateProjectCalendarPayloadFromDataverse(sourceTokenName: string, sourceCalendarId: string): Promise<{
        calendarId: string;
        timeZoneStandardName: string;
        calendarWeeklyRules: any[];
    }>;
    applyPssCreateProjectCalendarFromDataverseRules(sourceTokenName: string, targetTokenName: string, sourceCalendarId: string, targetProjectId: string, pssTokenName?: string): Promise<{
        rulesPrepared: number;
        rulesApplied: number;
    }>;
    copyCalendarSettingsToProject(sourceTokenName: string, targetTokenName: string, sourceCalendarId: string, targetProjectId: string, pssTokenName?: string): Promise<{
        targetCalendarId: string;
        fieldsCopied: number;
        rulesPrepared: number;
        rulesApplied: number;
        createdAndBoundNewCalendar: boolean;
    }>;
    /**
     * Convert Dataverse calendar_calendar_rules to PSS CreateProjectCalendar payload.
     *
     * Dataverse rules have: starttime/endtime (ISO datetime), timecode (0=working),
     * daysofweekmask (bitmask: Sun=1,Mon=2,Tue=4,Wed=8,Thu=16,Fri=32,Sat=64).
     *
     * PSS expects: calendarWeeklyRules[] with startDate, daysOfWeek (same bitmask),
     * daySlots[] with startTime/endTime {hour,minute} and workHourType.
     */
    private convertDataverseCalendarRulesToPss;
    /**
     * Parse iCal BYDAY values from an RRULE pattern string into a PSS/Dataverse day-of-week bitmask.
     * E.g. "FREQ=WEEKLY;INTERVAL=1;BYDAY=MO,TU,WE,TH,FR,SA" → 126
     */
    private parseByDayToBitmask;
    /**
     * PSS CreateProjectCalendar — sets the project's calendar rules via the Project Service API.
     * POST https://project.microsoft.com/pss/api/v1.0/projects({identifier})/CreateProjectCalendar
     */
    createProjectCalendar(tokenName: string, projectId: string, calendarPayload: {
        calendarId: string;
        timeZoneStandardName: string;
        calendarWeeklyRules: any[];
    }): Promise<any>;
    getProjectTasks(tokenName: string, projectId: string): Promise<{
        value: any[];
    }>;
    getTaskById(tokenName: string, taskId: string, odataSelect?: string): Promise<any>;
    createTask(tokenName: string, taskData: {
        msdyn_subject: string;
        'msdyn_project@odata.bind': string;
        msdyn_scheduledstart?: string;
        msdyn_scheduledend?: string;
        msdyn_effort?: number;
        msdyn_description?: string;
        [key: string]: any;
    }): Promise<any>;
    getBuckets(tokenName: string, projectId?: string): Promise<any>;
    getBucketById(tokenName: string, bucketId: string): Promise<any>;
    createBucket(tokenName: string, bucketData: {
        msdyn_name: string;
        'msdyn_project@odata.bind': string;
        [key: string]: any;
    }): Promise<any>;
    createOperationSet(tokenName: string, operationSetData: {
        projectId: string;
        msdyn_name: string;
        [key: string]: any;
    }): Promise<any>;
    updateTask(tokenName: string, taskId: string, taskData: {
        msdyn_subject?: string;
        'msdyn_bucket@odata.bind'?: string;
        'msdyn_projectbucket@odata.bind'?: string;
        msdyn_start?: string;
        msdyn_finish?: string;
        msdyn_scheduledstart?: string;
        msdyn_scheduledend?: string;
        msdyn_effort?: number;
        msdyn_description?: string;
        [key: string]: any;
    }): Promise<any>;
    /**
     * Associate a task with a bucket using the Dataverse $ref endpoint (PUT).
     * This uses a different code path than PATCH or PssUpdateV1 and may bypass
     * 0x80040265 restrictions that block direct entity updates.
     */
    associateTaskBucket(tokenName: string, taskId: string, bucketId: string): Promise<void>;
    updateBucket(tokenName: string, bucketId: string, bucketData: {
        msdyn_name?: string;
        [key: string]: any;
    }): Promise<any>;
    /**
     * Rename a bucket via PSS OperationSet (msdyn_PssUpdateV1).
     * Direct PATCH on msdyn_projectbucket is blocked by Dataverse — must go through PSS.
     */
    renameBucketViaPss(tokenName: string, projectId: string, bucketId: string, newName: string): Promise<void>;
    updateLabel(tokenName: string, labelId: string, labelData: any): Promise<any>;
    createGoal(tokenName: string, goalData: any): Promise<any>;
    createSprint(tokenName: string, sprintData: any): Promise<any>;
    getProjectGoals(tokenName: string, projectId: string): Promise<any>;
    /**
     * Get task-goal junction records for a project.
     * The junction table msdyn_projecttasktogoals links tasks to goals (many-to-many).
     *
     * Many environments do NOT expose `_msdyn_projectid_value` / `_msdyn_project_value` on this
     * entity (only task + goal lookups). Filtering by project id then throws 0x80060888.
     * Prefer metadata-resolved project lookup when present; otherwise filter by task ids.
     */
    getTaskGoals(tokenName: string, projectId: string, taskIds?: string[]): Promise<any[]>;
    getProjectSprints(tokenName: string, projectId: string): Promise<any>;
    /**
     * Discover the actual lookup attribute on `entityLogicalName` that targets `msdyn_project`.
     *
     * Why: the legacy assumption was that every Project-related entity exposes the project
     * relationship as `_msdyn_project_value` (lookup `msdyn_project`). Some orgs / older
     * msdyn_projectlabel deployments name it differently (e.g. `msdyn_projectid`,
     * `msdyn_parentprojectid`), causing OData errors:
     *   "Could not find a property named '_msdyn_project_value' on type
     *    'Microsoft.Dynamics.CRM.msdyn_projectlabel'."
     *
     * This helper queries EntityDefinitions metadata once per (token, entity) and caches the
     * resolved lookup name. Callers convert the logical name to its `_<name>_value` filter
     * field. If metadata doesn't expose any lookup with target `msdyn_project`, we cache an
     * empty string so callers can switch to a code-side filter (fetch-all + filter).
     */
    private resolveProjectLookupAttribute;
    getProjectLabels(tokenName: string, projectId: string): Promise<any>;
    getProjectDependencies(tokenName: string, projectId: string): Promise<any>;
    /**
     * Update attributes on an already-created msdyn_projecttaskdependency via PSS PssUpdateV1.
     *
     * Direct Dataverse PATCH and msdyn_PssCreateV1 both reject lag fields with 0x80060888 in many
     * environments. msdyn_PssUpdateV1 via OperationSet is the supported path.
     *
     * Also used to explicitly confirm msdyn_projecttaskdependencylinktype on PSS direct /links
     * deps — PSS /links 'type' drives the scheduling engine but may not write the Dataverse field
     * back for non-FS (StartToStart / StartToFinish / FinishToFinish) link types.
     *
     * lagDuration: minutes — positive = lag, negative = lead (0 = no lag/lead).
     * lagType: 0 = Duration (minutes), 1 = Percentage. Omitted when null.
     * linkType: 0=FS, 1=SS, 2=SF, 3=FF. Omitted when null (no change).
     */
    updateDependencyLagViaPss(tokenName: string, projectId: string, dependencyId: string, lagDuration: number, lagType: number | null, linkType?: number | null): Promise<void>;
    /**
     * Create a task dependency (link) via the PSS direct /links API.
     *
     * Unlike the OperationSet path (msdyn_PssCreateV1 → msdyn_projecttaskdependencies),
     * the PSS /links endpoint natively accepts linkType and lag in a single call.
     * This avoids the need for a separate msdyn_PssUpdateV1 pass to set lag/lead after creation.
     *
     * POST https://project.microsoft.com/pss/api/v1.0/projects({identifier})/links
     * Payload: { predecessorId, successorId, type, lag }
     *   type: 0=FinishToStart, 1=StartToStart, 2=StartToFinish, 3=FinishToFinish
     *   lag:  ISO 8601 duration — positive = lag ("PT480M"), negative = lead ("-PT60M"), "PT0S" = none
     *
     * lagDurationMinutes follows Dataverse convention (minutes): positive = lag, negative = lead.
     */
    createPssDirectLink(tokenName: string, projectId: string, predecessorTaskId: string, successorTaskId: string, linkType: number, lagDurationMinutes: number, lagType?: number | null): Promise<any>;
    /**
     * PATCH /pss/api/v1.0/projects({identifier})/links({linkId}) — frontend-equivalent call.
     *
     * The Project for the Web frontend issues this PATCH after creating a link to set the
     * lead/lag delay and dependency type. POST /links alone defaults type to "Important" and
     * may not persist the lag value, leaving target tasks with the wrong dependency display
     * even though the link itself exists.
     *
     * Body: { delay: <seconds>, type: <linkType>, lagType?: <0|1> }
     *   delay:   signed seconds — negative = lead, positive = lag, 0 = immediate. PSS uses
     *            seconds; -28800 = 1 work-day lead (8h), 28800 = 1 work-day lag.
     *   type:    0=FS, 1=SS, 2=SF, 3=FF (matches msdyn_projecttaskdependencylinktype).
     *   lagType: 0=Duration (hours/days), 1=Percentage. Mirrors the UI "Lag type" selector.
     *            Only included when the caller supplies a non-null value so that omitting it
     *            leaves the PSS default in place (avoids unintended overwrite).
     *
     * Caller may pass an already-resolved (nodeUrl, identifier) to avoid an extra session
     * lookup right after a successful create.
     */
    patchPssLinkDelay(tokenName: string, projectId: string, linkId: string, lagDurationMinutes: number, linkType?: number | null, preResolvedNodeUrl?: string, preResolvedIdentifier?: string, lagType?: number | null): Promise<any>;
    /**
     * PATCH lead/lag + dependency type for an already-created PSS link.
     *
     * Previously a stub inside OperationSetBatch that only logged; now correctly placed in
     * DataverseApiService and delegates to patchPssLinkDelay, which uses the session node
     * URL format (avoiding "ProjectSessionNotExist" routing errors through the public gateway)
     * and converts lagDuration (minutes) to the signed-seconds `delay` field PSS expects:
     *   body: { delay: <signed-seconds>, type: <linkType>, lagType?: <0|1> }
     *
     * @param linkId        PSS link id returned by POST /links or GET /links
     * @param lagDuration   Lag in minutes — positive = lag, negative = lead, 0 = immediate
     * @param lagType       0 = Duration (hours/days), 1 = Percentage
     * @param tokenName     PSS-scoped auth token key (migrationTrgtTenant_PlanPremium_PssToken)
     * @param projectId     Dataverse project GUID (required to resolve the PSS session node URL)
     * @param linkType      Dependency type: 0=FS, 1=SS, 2=SF, 3=FF (default 0 if omitted)
     */
    patchDependencyLeadLagPss(linkId: string, lagDuration: number, lagType: number, tokenName: string, projectId?: string, linkType?: number | null): Promise<any>;
    /**
     * GET task dependencies (links) from PSS for the source project.
     *
     * Why this exists: msdyn_lagduration / msdyn_lagtype on Dataverse rows are NOT always
     * populated even when the PSS source view shows a lag/lead value. PSS owns the
     * authoritative scheduling state; reading source dependencies via PSS /links yields the
     * lag, lagType, and linkType actually shown to the end-user in Project for the Web.
     *
     * GET https://{sessionNodeUrl}/projects({identifier})/links
     * Response items: { id, predecessorId, successorId, type, lag, lagType? }
     *   type: 0=FS, 1=SS, 2=SF, 3=FF
     *   lag:  ISO 8601 duration string ("PT480M", "-PT60M", "PT0S")
     *   lagType: optional 0=Duration, 1=Percentage
     *
     * Returns the raw PSS link list (empty array on error) — caller normalises minutes/type.
     */
    getPssProjectLinks(tokenName: string, projectId: string): Promise<any[]>;
    /**
     * Parse a PSS ISO 8601 lag duration ("PT480M", "-PT60M", "PT8H", "PT0S") to minutes.
     * Positive = lag, negative = lead, 0 = none. Returns 0 for unparseable input.
     */
    static parsePssLagToMinutes(isoLag: any): number;
    /**
     * Get ALL checklist items and filter by taskIds client-side.
     * Matches reference: dataverseQueryService.js getChecklists()
     * The FK column name varies across environments, so we scan ALL _*_value
     * lookup fields to find matching task IDs (same as C# FindTaskReference).
     */
    getAllProjectChecklists(tokenName: string, taskIds: string[]): Promise<any[]>;
    /**
     * Get task-label junction records for a project.
     * Matches reference: dataverseQueryService.js getTaskLabels()
     * First tries server-side project filter, then falls back to getting
     * ALL records and filtering by task IDs client-side.
     */
    getTaskLabels(tokenName: string, projectId: string, taskIds?: string[]): Promise<any[]>;
    getTaskChecklistItems(tokenName: string, taskId: string): Promise<any[]>;
    createChecklistItem(tokenName: string, checklistData: any): Promise<any>;
    /**
     * Direct PATCH on a checklist record (bypasses PSS).
     * Used to set msdyn_ischecked after creation because PSS create ignores that field.
     */
    patchChecklistItem(tokenName: string, checklistId: string, fields: any): Promise<any>;
    createTaskLabel(tokenName: string, taskLabelData: any): Promise<any>;
    getEntityLookupFieldsForTarget(tokenName: string, entityLogicalName: string, targetEntityLogicalName: string): Promise<string[]>;
    /**
     * Resolve Dataverse logical attribute names on `msdyn_projecttask` by matching attribute DisplayName.
     *
     * PSS custom field definitions (Section H) often do not expose the Dataverse logical column name,
     * but Dataverse PATCH requires it. This builds a mapping from DisplayName → LogicalName.
     */
    getProjectTaskLogicalNameByDisplayNameMap(tokenName: string): Promise<Map<string, string>>;
    getProjectTaskAttributeMetadataByLogicalNameMap(tokenName: string): Promise<Map<string, any>>;
    /**
     * Evict the per-token Dataverse attribute caches so the next call to
     * getProjectTaskLogicalNameByDisplayNameMap / getProjectTaskAttributeMetadataByLogicalNameMap
     * fetches fresh data. Call this after creating new custom field definitions on the target
     * so that newly-added Dataverse columns are visible during value migration.
     */
    invalidateProjectTaskAttributeCache(tokenName: string): void;
    getProjectTeamMembers(tokenName: string, projectId: string): Promise<any>;
    createTeamMember(tokenName: string, teamMemberData: any): Promise<any>;
    /**
     * Get a bookable resource by ID - resolves to systemuser via _userid_value
     */
    getBookableResourceById(tokenName: string, bookableResourceId: string): Promise<any>;
    /**
     * Get a Dataverse systemuser by ID - resolves azureactivedirectoryobjectid & internalemailaddress
     * Dataverse systemuserid != Azure AD ObjectId in many environments
     */
    getSystemUserById(tokenName: string, systemUserId: string): Promise<any>;
    /**
     * Find systemuser by Azure AD ObjectId - needed because Dataverse systemuserid != AAD ObjectId
     * Returns: { systemuser object with systemuserid } or { null }
     */
    getSystemUserByAADObjectId(tokenName: string, aadObjectId: string): Promise<any>;
    /**
     * Validate if a systemuser exists with explicit true/false return.
     * This is the direct answer to "is systemuser found = true/false"
     *
     * @returns { systemUserFound: boolean, systemUserId: string | null, details: any }
     */
    validateSystemUserExists(tokenName: string, aadObjectId: string, emailFallback?: string): Promise<{
        systemUserFound: boolean;
        systemUserId: string | null;
        method: string;
        details: any;
    }>;
    /**
     * Best-effort provisioning for missing Dataverse system users.
     * Attempts POST /systemusers and then re-validates via AAD/email lookup.
     * Note: in many environments, Dataverse user provisioning is tenant/admin controlled
     * and this create call may be blocked. Caller should handle false result as retryable.
     */
    provisionSystemUserIfMissing(tokenName: string, aadObjectId: string, email?: string, fullName?: string): Promise<{
        systemUserFound: boolean;
        systemUserId: string | null;
        method: string;
        details: any;
    }>;
    /**
     * Find systemuser by email - fallback when AAD ObjectId lookup fails
     */
    getSystemUserByEmail(tokenName: string, email: string): Promise<any>;
    /**
     * Find bookable resource in target org by systemuser ID (UserId lookup)
     */
    getBookableResourceByUserId(tokenName: string, userId: string): Promise<any>;
    /**
     * Create a bookable resource for a systemuser if it doesn't exist.
     * Bookable resources are required for assigning users to project tasks.
     */
    createBookableResource(tokenName: string, userId: string, userName: string): Promise<any>;
    getTaskAssignments(tokenName: string, taskId: string): Promise<any>;
    /**
     * Bulk fetch all resource assignments for an entire project in a single API call.
     * Significantly faster than calling getTaskAssignments per task for plans with many tasks.
     */
    getAllProjectResourceAssignments(tokenName: string, projectId: string): Promise<any[]>;
    createTaskAssignment(tokenName: string, assignmentData: {
        'msdyn_taskid@odata.bind': string;
        'msdyn_projectid@odata.bind': string;
        'msdyn_projectteamid@odata.bind'?: string;
        msdyn_name?: string;
        [key: string]: any;
    }): Promise<any>;
    deleteTaskAssignment(tokenName: string, assignmentId: string): Promise<any>;
    /**
     * PSS direct assignment API (fallback when Dataverse OperationSet path fails).
     * POST https://project.microsoft.com/pss/api/v1.0/projects({identifier})/assignments
     */
    createPssDirectAssignment(tokenName: string, projectId: string, taskId: string, resourceId: string, resourceName: string, bookableResourceId?: string): Promise<any>;
    private getEntityODataType;
    addOperationToSet(tokenName: string, operationSetId: string, operation: BatchOperation): Promise<any>;
    updateOperationInSet(tokenName: string, operationSetId: string, entityType: string, entityId: string, updateFields: any): Promise<any>;
    executeOperationSet(tokenName: string, operationSetId: string): Promise<any>;
    /**
     * PSS returns 0x80040224 "OperationSet is empty" if Execute is called with zero queued
     * operations (for example every PssUpdateV1 was skipped because the fields were read-only).
     * Abandon the unused set instead of executing it.
     */
    executeOrAbandonOperationSet(tokenName: string, operationSetId: string, addedCount: number): Promise<any>;
    abandonOperationSet(tokenName: string, operationSetId: string): Promise<any>;
    /**
     * OperationSet status option-set values (msdyn_operationsets.msdyn_status / statuscode).
     * Reference: Dataverse OperationSet schema. Only Open is safely abandonable; Completed
     * cannot be abandoned, Failed should be discarded (caller creates a fresh set), Abandoned
     * is already terminal. We treat unknown values conservatively as "do not abandon".
     */
    static readonly OperationSetStatus: {
        readonly Open: "Open";
        readonly Completed: "Completed";
        readonly Failed: "Failed";
        readonly Abandoned: "Abandoned";
        readonly Unknown: "Unknown";
    };
    /**
     * GET msdyn_operationsets(<id>) and return a normalized status string.
     * Returns 'Unknown' if the entity cannot be fetched (treat as non-abandonable).
     */
    getOperationSetStatus(tokenName: string, operationSetId: string): Promise<string>;
    /**
     * Map raw Dataverse OperationSet record fields to a normalized status string.
     * Tries msdyn_status (string label) first, then statecode/statuscode option-set values.
     * Unknown / unrecognized values fall back to 'Unknown' so callers do not abandon them.
     */
    private normalizeOperationSetStatus;
    /**
     * Safe abandon: checks msdyn_operationsets(id) status first and only POSTs
     * AbandonOperationSetV1 when the OperationSet is in Open state.
     *  - Open       → abandon
     *  - Completed  → no-op (cannot be abandoned)
     *  - Failed     → no-op (caller should create a fresh OperationSet)
     *  - Abandoned  → no-op (already terminal)
     *  - Unknown    → no-op (do not blindly abandon)
     */
    abandonOperationSetSafe(tokenName: string, operationSetId: string | undefined | null): Promise<void>;
    abandonStaleOperationSets(tokenName: string, projectId: string): Promise<number>;
    /**
     * Execute OperationSet and parse detailed operation results for partial failure handling.
     * Returns an object with overall success and per-operation results.
     */
    executeOperationSetWithDetails(tokenName: string, operationSetId: string, operationKeys: string[]): Promise<{
        overallSuccess: boolean;
        operationResults: {
            [operationKey: string]: {
                success: boolean;
                error?: any;
                targetId?: string;
                isTransient?: boolean;
                errorCategory?: string;
            };
        };
    }>;
    /**
     * Categorize an error as transient (retryable) or permanent (fatal).
     * Transient: throttling, temporary server errors, network issues.
     * Permanent: schema errors, permission issues, invalid data.
     */
    private categorizeError;
    private getPssBaseUrl;
    private getEnvironmentUrl;
    private getPssProjectIdentifier;
    /**
     * Resolve PSS project identifier for /batch from the existing session cache when available,
     * otherwise derive from Dataverse URL + project GUID (backward compatible with old cursors).
     */
    resolvePssProjectIdentifier(tokenName: string, projectId: string): string;
    private getPssSessionCacheKey;
    isPssSessionError(error: any): boolean;
    ensurePssProjectSession(tokenName: string, projectId: string, forceRefresh?: boolean): Promise<boolean>;
    /**
     * Open a PSS project session. PSS requires an active session before any read/write operations.
     * API: POST https://project.microsoft.com/pss/api/v1.0/xrm/openproject
     * Body: { XrmUrl: "<dataverse-org-url>", XrmProjectId: "<project-guid>" }
     */
    openPssProject(tokenName: string, projectId: string): Promise<any>;
    /**
     * Open (or reuse) a PSS project session using the same node-URL pattern as the
     * calendar migration flow. The openproject response's Location header points to the
     * specific backend node that owns the session; calling subsequent PSS APIs directly
     * against that node URL avoids "ProjectSessionNotExist" 404s caused by load-balancer
     * routing through the public gateway (https://project.microsoft.com/pss/api/v1.0).
     *
     * Returns: { nodeUrl, identifier } where:
     *   nodeUrl    → e.g. https://oneproject-prod-xxxx.project.microsoft.com:44301/api/v1.0
     *   identifier → the exact project key returned by openproject, e.g. msxrm_<org>_<guid>
     *
     * Cached per (tokenName, projectId) for 20 minutes to minimise round-trips, and can
     * be force-refreshed on ProjectSessionNotExist.
     */
    private getPssNodeSession;
    /**
     * GET PSS project details including the `hasCustomCalendar` flag.
     * API: GET https://project.microsoft.com/pss/api/v1.0/projects({identifier})
     * Uses session-based retry: opens the PSS project session before each attempt
     * and retries on ProjectSessionNotExist (same pattern as getCustomFieldDefinitions).
     * Returns the raw PSS project object, or null on all failures.
     */
    getPssProjectDetails(tokenName: string, projectId: string): Promise<any | null>;
    private isConditionalColoringBatchEnvelope;
    private isUsableConditionalColoringRule;
    private unwrapConditionalColoringPayload;
    private normalizeConditionalColoringRulesResponse;
    /** Normalize one rule: parse JSON strings and hoist common alternate property names. */
    private normalizeConditionalColoringRuleItem;
    private isPssUnsupportedOperationError;
    private extractConditionalColoringRulesFromProject;
    private parseBatchConditionalColoringResponse;
    private getProjectConditionalColoringRulesViaBatch;
    getProjectConditionalColoringRules(tokenName: string, projectId: string): Promise<any[]>;
    /**
     * Count / classify per-item results in a PSS /batch response for conditional colouring.
     * Returns successCount=-1 when the body has no usable per-item status (caller must not assume success).
     */
    private analyzeConditionalColoringBatchResult;
    applyProjectConditionalColoringRules(tokenName: string, projectId: string, sourceRules: any[]): Promise<number>;
    /**
     * Publish using the SAME cached PSS node session that owns the colouring draft.
     * DISABLED: Microsoft torus nodes reject /Draft/Publish; do not guess alternate publish URLs.
     * Colouring/calendar persistence does not rely on publish.
     */
    publishPssNodeSession(tokenName: string, projectId: string): Promise<boolean>;
    /**
     * Conditional Coloring persistence is the PSS /batch POST (project/conditionalColoringRules).
     * Do NOT call /publish or /Draft/Publish — those paths are unsupported for this feature and
     * are not used by the Project UI. Confirm persistence by reading rules back on the same session.
     */
    commitConditionalColoringRules(tokenName: string, projectId: string, rules: any[]): Promise<{
        committed: boolean;
        method: string;
        verifiedCount: number;
    }>;
    getCustomFieldDefinitions(tokenName: string, projectId: string): Promise<any[]>;
    /**
     * GET custom field values for all tasks in a project
     * API: GET https://project.microsoft.com/pss/api/v1.0/projects({identifier})/tasks
     * Returns tasks with GUID-keyed custom field values
     */
    getTaskCustomFieldValues(tokenName: string, projectId: string): Promise<any[]>;
    /**
     * Read assignee identity hints from PSS tasks payload.
     * This is used as a fallback when Dataverse systemuser resolution fails.
     *
     * API: GET https://project.microsoft.com/pss/api/v1.0/projects({identifier})/tasks
     */
    getPssTaskAssigneeHints(tokenName: string, projectId: string): Promise<Array<{
        taskName: string;
        assigneeName: string;
        assigneeEmail: string;
        assigneeAadObjectId: string;
    }>>;
    /**
     * CREATE a custom field definition on the target project
     * API: POST https://project.microsoft.com/pss/api/v1.0/projects({identifier})/tasks/fields
     */
    createCustomFieldDefinition(tokenName: string, projectId: string, fieldDef: {
        name: string;
        type: string;
        rollup?: any;
        numberType?: any;
        dataType?: any;
        [key: string]: any;
    }): Promise<any>;
    /**
     * PATCH custom fields by PSS field GUID on /tasks — legacy path.
     * Prefer {@link updateTaskCustomFieldsDataverse} with logical column names for migrated Project tasks.
     * API: PATCH .../projects({identifier})/tasks({taskId}), body { "{fieldGuid}": value }
     */
    setTaskCustomFieldValue(tokenName: string, projectId: string, taskId: string, fieldValues: {
        [fieldGuid: string]: any;
    }): Promise<any>;
    /**
     * Update task fields through Dataverse PATCH /msdyn_projecttasks(<taskId>)
     * using logical field names (not PSS field GUIDs).
     */
    updateTaskCustomFieldsDataverse(tokenName: string, taskId: string, fieldValues: {
        [logicalName: string]: any;
    }): Promise<any>;
    /**
     * Set task percent complete via PSS API (scheduling engine path).
     * Uses PSS node-session endpoint: PATCH /projects({identifier})/tasks/{taskId}
     */
    setTaskPercentCompleteViaPss(tokenName: string, projectId: string, taskId: string, percentComplete: number): Promise<any>;
    getAllProjectData(tokenName: string, projectId: string): Promise<{
        project: any;
        buckets: any[];
        tasks: any[];
    }>;
    createProjectWithFullData(tokenName: string, projectData: {
        project: {
            msdyn_subject: string;
            msdyn_description?: string;
            msdyn_scheduledstart?: string;
            msdyn_scheduledend?: string;
            [key: string]: any;
        };
        buckets: Array<{
            msdyn_name: string;
            [key: string]: any;
        }>;
        tasks: Array<{
            msdyn_subject: string;
            msdyn_description?: string;
            bucket_index?: number;
            assignees?: Array<{
                userId: string;
                effort?: number;
                startDate?: string;
                endDate?: string;
            }>;
            msdyn_effort?: number;
            msdyn_scheduledstart?: string;
            msdyn_scheduledend?: string;
            [key: string]: any;
        }>;
    }, groupId: string, personalOwnership?: {
        ownerSystemUserId?: string;
        projectManagerSystemUserId?: string;
    }): Promise<{
        projectId: any;
        operationSetId: any;
        bucketMapping: {
            [k: string]: string;
        };
        taskMapping: {
            [k: string]: string;
        };
        operationResults: {
            [k: string]: any;
        };
        status: string;
    }>;
    getTaskComments(tokenName: string, taskId: string): Promise<any[]>;
    getTaskAttachments(tokenName: string, taskId: string): Promise<any[]>;
    addTaskComment(tokenName: string, taskId: string, commentText: string, author: string): Promise<any>;
    /**
     * Attach a file to a task using Dataverse annotations entity.
     * Two modes:
     *   - File attachment: pass documentBody (base64) + fileName + mimeType → creates annotation with isdocument=true
     *   - URL/link attachment: pass fileUrl in notetext → creates annotation with isdocument=false
     */
    addTaskAttachment(tokenName: string, taskId: string, fileName: string, fileContentOrUrl: string, mimeType?: string, isFileBase64?: boolean): Promise<any>;
    /**
     * Get all attachments for a project task using the msdyn_projecttaskattachments entity.
     * API: GET /msdyn_projecttaskattachments?$filter=_msdyn_task_value eq '{taskId}'
     */
    getProjectTaskAttachments(tokenName: string, taskId: string): Promise<any[]>;
}
