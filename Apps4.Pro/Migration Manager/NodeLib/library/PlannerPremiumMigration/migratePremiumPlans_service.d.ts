import { AppState } from "..";
import { SQLDBManager } from "../database-manager";
import { DataverseApiService } from "./dataverse-api-service";
import { GraphApi } from "../graph-api";
import { TMSettings } from "../tm.settings";
import { MigrationItem, ResourceType, AttachmentMigrationOption, BatchMigrationResult } from "./premium.model";
export declare class MigratePremiumPlansService {
    private static readonly PremiumFailureCodes;
    tmSettings: TMSettings;
    SQLDBManager: SQLDBManager;
    appState: AppState;
    GraphApi: GraphApi;
    sourcePlannerPremiumToken: string;
    targetPlannerPremiumToken: string;
    sourcePssPlannerToken: string;
    targetPssPlannerToken: string;
    actionMsg: any;
    progressPrefix: string;
    dataverseApi: DataverseApiService;
    private premiumPlannerResultsCreateTaskColumnsEnsured;
    private _pendingSourceBuckets;
    /** Target plan IDs that already completed finalizeTaskMigrationState in this service instance (blocks re-writes on multi-pass related-items). */
    private _finalizedTaskStatePlanIds;
    /** Cache: sourceGroupId → group site webUrl (for same-group attachment checks). */
    private _sourceGroupSiteWebUrlCache;
    /** Remigrate/retry entry points clear this so date/effort reconcile can run again on a new attempt. */
    private resetTaskStateFinalizationGuard;
    constructor(appState: any, Graphapi: any, SQLDBManager: any, tmSettings: any);
    /**
     * FLOW NAVIGATION INDEX (use Ctrl+F with FLOW_STEP_* tags)
     * FLOW_STEP_01_CREATE_PLAN      -> createPremiumPlan
     * FLOW_STEP_02_CALENDAR         -> migrateCalendarSettings
     * FLOW_STEP_03_BUCKETS          -> migrateBuckets
     * FLOW_STEP_04_LABELS           -> migrateLabels
     * FLOW_STEP_05_GOALS_SPRINTS    -> migrateGoalsAndSprints
     * FLOW_STEP_06_TASKS            -> migrateTasks
     * FLOW_STEP_07_FINALIZE         -> finalizePlanPostMigration
     */
    private getPremiumFailureStatusCode;
    private getWarningStatusCode;
    private executeWithRetry;
    private parseGuidFromODataBind;
    /** Normalize CRM/Dataverse ids for Map / JSON lookups (brace-insensitive, lower-case). */
    private normalizeDataverseId;
    /**
     * Resolve source→target task id from a plain mapping object that may use braced/cased keys.
     * Parent/subtask hierarchy failed when readSourceTasks used normalized ids but CreateTask mapping kept raw GUIDs.
     */
    private resolveTargetIdFromMappingObj;
    /** Index the same target under raw + normalized source keys so hierarchy lookups never miss. */
    private indexTaskMappingObj;
    /** Resolve source→target id from a Map that may use braced/cased keys. */
    private resolveTargetIdFromMappingMap;
    private getSourceTaskId;
    private getSourceTaskLookupParent;
    private getSourceTaskOutlineLevel;
    private getSourceTaskSortSeq;
    /**
     * Immediate parent for every child using WBS outline (display order + outline level).
     * Dataverse `_msdyn_parenttask_value` is often the grandparent for Task1→Task2→Task3,
     * so lookup-only binding migrates only the first indent.
     */
    private buildImmediateParentByChild;
    /**
     * Overlay PSS outlineLevel / parentId onto Dataverse tasks so nested WBS is visible
     * even when Dataverse parent lookup is empty or points at the grandparent.
     */
    private enrichSourceTasksWithPssOutline;
    private getTaskBucketId;
    /** Match key for duplicate task names in different buckets (name + bucket, not name alone). */
    private getTaskNameAndBucketMatchKey;
    private getTaskBucketGroupKey;
    private sortTasksByDisplaySequence;
    private resolveTargetBucketIdForTask;
    private ensurePremiumPlannerResultsCreateTaskColumns;
    private toDbText;
    /** msdyn_resourceassignment.msdyn_name max length is 100 (ScheduleAPI-AV-0007). */
    private truncateResourceAssignmentName;
    private buildCreateTaskRowSourceProps;
    private translateLabelBitmask;
    private getEnabledLabelBits;
    private buildCreateTaskResultDetails;
    private validateTaskCreateMappings;
    private delay;
    private ensurePssProjectSession;
    private validateCustomFieldMapping;
    private buildCustomFieldPayload;
    private verifyCustomFieldApplied;
    /**
     * Update a specific action-status column on per-task CreateTask rows in PremiumPlannerResults.
     * columnName: e.g. 'AttachmentStatus', 'ChecklistStatus', etc.
     * taskStatusMap: Map<sourceTaskId, statusValue> where statusValue is 'Success'|'Failed'|'Warning'|'NA'
     */
    private updatePerTaskActionStatus;
    /**
     * Update a specific free-text column on per-task CreateTask rows in PremiumPlannerResults.
     * taskValueMap: Map<sourceTaskId, value>
     */
    private updatePerTaskCreateTaskColumn;
    /**
     * Insert a granular action-detail row into PremiumTaskActionDetails table.
     * Used for hard-to-trace items like individual attachment files, dependency links, etc.
     */
    private insertTaskActionDetail;
    private insertTaskAssignmentHistory;
    /**
     * Upsert a plan-level action row in PremiumPlannerResults.
     * Plan-level actions (MigrateTaskAttachments, MigrateTaskAssignments, etc.) store
     * SourceTaskId as empty string, but addRecordWithColumns skips it → NULL in SQLite.
     * On retry, getRecordsWithColumns1 generates WHERE SourceTaskId='' which doesn't match
     * NULL → duplicate row. This method uses direct SQL with IS NULL handling to prevent duplicates.
     */
    private upsertPlanActionResult;
    private persistMigrateTaskAttachmentsAction;
    private loadProjectTeamMemberMapWithRetry;
    private isDuplicateAssignmentError;
    private isDuplicateDependencyError;
    private getExistingAssignmentMembersByTask;
    /**
     * Attempt to create a task assignment directly via the PSS API.
     * Used as a fallback when the Dataverse OperationSet path fails.
     * API: POST {pssBaseUrl}/projects({identifier})/assignments
     */
    private tryPssDirectAssignment;
    private retryAssignmentsIndividually;
    migrateGroupPremiumPlans(groupSetting: any): Promise<void>;
    /**
     * Dedicated rerun path for Premium plans.
        * Rerun is delta-oriented: existing plans run task sync for newly added tasks only,
     * while brand-new plans still go through full create flow.
     */
    rerunGroupPremiumPlans(groupSetting: any): Promise<void>;
    createPremiumPlan(plan: any, gs: any): Promise<void>;
    private runCorePremiumMigrationPhases;
    private migrateProjectConditionalColouring;
    private isAssigneeConditionalColumnId;
    private extractIncludeItFromConditionalExpression;
    private hoistAssigneeConditionalColoringMetadata;
    private resolveTargetBookableResourceForConditionalColouring;
    private loadAssigneeMappingsForConditionalColouring;
    private mapConditionalColoringRulesToTarget;
    private loadAssignmentResultIntoResponse;
    private runBatchPostCreationFixes;
    /**
     * Retry entry point when CreatePremiumPlan previously succeeded but MigrateBuckets
     * (or any other downstream action) failed. Loads the existing TargetPlanId from DB,
     * then runs all post-plan-creation steps in order:
     *   migrateBuckets → migrateLabels → migrateGoalsAndSprints → migrateTasks → migrateTaskRelatedItems
     *   → migrateTaskAttachments
     */
    retryFromBuckets(plan: any, gs: any): Promise<void>;
    /**
     * Bucket retry used to stop before MigrateTaskAttachments because that action is not
     * part of migrateTaskRelatedItems. Run it after buckets/tasks when it has not already
     * succeeded. Returns true when retryTaskAttachments was invoked (it finalizes itself).
     */
    private continueRetryTaskAttachments;
    /**
     * Retry entry point when CreateTask (403) failed.
     * Plan and buckets already exist on target.
     * DEPENDENCY: migrateTasks reads BucketMapping, SprintMapping, GoalMapping from DB
     * (written by migrateBuckets and migrateGoalsAndSprints). These must exist before tasks are created.
     * So this re-runs migrateGoalsAndSprints (idempotent — skips already-existing sprints/goals)
     * then migrateTasks (idempotent — skips already-mapped tasks) then migrateTaskRelatedItems.
     */
    retryTasks(plan: any, gs: any): Promise<void>;
    private getCreateTaskRetryState;
    private getMissingBucketMappingIdsForPlan;
    private recoverCreateTaskMappingsOnly;
    private recoverTaskMappingsForRelatedItems;
    /**
     * Retry entry point when a task detail action failed:
     * MigrateTaskAssignments (407), MigrateTaskDependency (408), MigrateTaskChecklist (409),
     * MigrateTaskLabels (410), MigrateTaskGoals (411), MigrateTaskSubtasks (412), MigrateCustomFields (413).
     * Plan, buckets, and tasks already exist. Re-runs only task-level detail migration.
     * migrateTaskRelatedItems has internal resume logic — already-succeeded sub-actions are skipped.
     */
    /**
     * Check if UpdatePlanCalendarSettings is in a blocking state for this plan.
     * Only real failure (405) and stopped state (25) should block dependent retry ordering.
     * Warning/skip (03) must NOT be treated as hard failure.
     */
    private getCalendarSettingsStatusCode;
    private isCalendarSettingsFailed;
    /**
     * Check if a plan-level action (one with empty/null SourceTaskId) has already
     * been recorded as success ('0') for this plan. Used by retry entry points to
     * skip whole stages (buckets/labels/goals+sprints) that already completed in a
     * previous run, preventing duplicate side effects (e.g. re-creating goals).
     */
    private isPlanLevelActionSucceeded;
    /**
     * After a successful retry, re-evaluate MigratePlan StatusCode in MigratePlannerAndTab.
     * If all task-related action rows for this plan are now StatusCode='0' (success),
     * promote MigratePlan from '03' (warning) to '0'. Hard-failure codes are left as-is.
     */
    private reconcileMigratePlanStatus;
    retryTaskRelatedItems(plan: any, gs: any): Promise<void>;
    /**
     * Retry only the requested downstream task-detail actions.
     * Used by remigration dispatch so a failed action does not fan out into unrelated task-detail work.
     */
    retrySpecificTaskActions(plan: any, gs: any, actions: string[], skipMappingRefresh?: boolean): Promise<void>;
    /**
     * Retry task-goal associations after rebuilding goal/sprint mappings if needed.
     * Goal associations depend on GoalMapping produced by migrateGoalsAndSprints.
     */
    retryTaskGoals(plan: any, gs: any): Promise<void>;
    /**
     * Retry only sprint assignment to existing tasks after rebuilding sprint mapping if needed.
     * Task sprint updates depend on SprintMapping produced by migrateGoalsAndSprints.
     */
    retryTaskSprint(plan: any, gs: any): Promise<void>;
    /**
     * Retry entry point when MigrateTaskAttachments (404) failed.
    * Plan, buckets, and tasks already exist. Re-runs only attachment migration
     * using the existing task mapping from PremiumPlannerResults DB.
     */
    retryTaskAttachments(plan: any, gs: any): Promise<void>;
    /**
     * Retry entry point when UpdatePlanCalendarSettings (405) failed.
     * Re-runs calendar migration first, then continues with migrateTaskRelatedItems
     * so any task-related errors that were blocked by the calendar failure are also cleared.
     */
    retryCalendarSettings(plan: any, gs: any): Promise<void>;
    retryProjectConditionalColouring(plan: any, gs: any): Promise<void>;
    /** Public entry for remigration when MigratePlan/'03' remains after child actions completed. */
    reconcileMigratePlanStatusAfterRetry(plan: any, gs: any): Promise<void>;
    retryTaskBuckets(plan: any, gs: any): Promise<void>;
    /**
     * Shared helper: loads TargetPlanId from MigratePlannerAndTab DB record when it is missing from plan object.
     * Returns the TargetPlanId string on success, or null/empty if not found.
     */
    private loadTargetPlanId;
    /**
     * Resolve a bearer token using DataverseApiService refresh-aware token handling.
     * This supports both new token model (pssToken on main PlanPremium key)
     * and legacy separate PSS token keys.
     */
    private resolveBearerToken;
    /**
     * Common PSS bootstrap for Planner Premium flows.
     * Uses refresh-aware token resolution and ensures an openproject session exists.
     */
    private preparePssAccess;
    /**
     * Copy PSS project-level schedule conversion settings (hours/day, work week, timezone)
     * without creating a custom calendar. Safe to re-run (PATCH + publish).
     */
    private applyProjectScheduleSettingsOnly;
    /**
     * Migrates plan schedule settings for ALL plans, then applies custom calendar when needed.
     *
     * Flow (uniform for default + custom calendars):
     *   1) Detect source hasCustomCalendar
     *   2) Migrate normal project schedule settings (hours/day, timezone, …) via PSS PATCH — never Draft/Publish
     *   3) If custom calendar → CreateProjectCalendar (supported) with sourceCalendarId→targetCalendarId mapping
     *   4) If default calendar → calendarAction=SKIPPED_DEFAULT
     */
    private migrateCalendarSettings;
    /**
     * Reads source tasks by merging Dataverse identity/hierarchy with PSS ordering.
     * Dataverse remains source-of-truth for task identity and hierarchy, while PSS provides
     * stable order metadata (outlineLevel + outlinePosition semantics).
     */
    private readSourceTasks;
    /**
     * Creates all tasks in target project (without hierarchy)
     */
    private createTargetTasks;
    /**
     * Updates task hierarchy (parent-child relationships)
     * Must be done AFTER all tasks are created
     */
    private updateTaskHierarchy;
    /**
     * Updates task display sequence in target to preserve source/PSS order.
     * Must be done AFTER hierarchy is set.
     */
    private updateTaskOrder;
    /**
     * Finalization phase used by create and retry flows.
     * Non-blocking: publish/validation errors are logged and migration continues.
     * @param options.skipConditionalColouring - when true, colouring was already applied by the caller (avoid double-apply on remigrate).
     */
    private finalizePlanPostMigration;
    /**
     * Optional end-of-plan PSS publish. Draft/Publish is unsupported on torus nodes —
     * publishProject is a no-op that never calls publish URLs.
     */
    private publishPssProject;
    /**
     * Post-migration validation: verifies task count, bucket count, order, hierarchy,
     * assignments, and dependencies match the source project.
     */
    private validateMigration;
    /**
     * Determines whether to use batch migration for a plan
     * Checks per-plan override first, then group-level setting
     * Default: false (sequential) for backward compatibility
     */
    private isPersonalPremiumPlan;
    /**
     * Resolve real M365 group IDs for attachment download/upload.
     * Personal plans: empty (no group drive). Group plans (incl. ExistingGroup / NewGroup):
     * prefer plan.TargetGroupId then gs.TargetGroupId — same as create/associate.
     * NewGroup also falls back to NewGroupSetting.NewGroupId when TargetGroupId was not copied yet.
     */
    private resolvePremiumAttachmentGroupIds;
    /**
     * ExistingGroup/Team: files may already be in the target library after SPO/group migration — reuse.
     * NewGroup/NewTeam: still check target first (retry/prior upload), then find/download/upload.
     */
    private shouldReuseExistingTargetAttachmentFiles;
    private getLookupLogicalName;
    /** Prefer systemuser lookups only (personal owner/PM). Ignore team owners. */
    private extractSourceSystemUserIdFromLookup;
    private resolveMappedTargetSystemUserId;
    /**
     * Resolve personal-plan owner + project manager from source via ApplicationMapping.
     * Does NOT write DB rows — caller upserts a single SetPersonalPlanOwnerAndManager result.
     */
    private resolvePersonalPlanOwnership;
    /**
     * Single personal-plan ownership entry point (create / resume / rerun / retry).
     * Creates project without owner/PM; this function applies both and upserts ONE result row.
     */
    setPersonalPlanOwnerAndManager(gs: any, plan: any, srcPremiumPlanInfo?: any, preResolvedOwnership?: {
        ownerSystemUserId?: string;
        projectManagerSystemUserId?: string;
        mappingWarnings?: string[];
    }): Promise<void>;
    /**
     * Retry entry for SetPersonalPlanOwnerAndManager (and legacy Owner/PM action names).
     * Re-resolves mapping and upserts the same single action row (no duplicates).
     */
    retryPersonalPlanOwnership(plan: any, gs: any): Promise<void>;
    /**
     * Apply mapped owner + PM on target personal plan via one Dataverse PATCH,
     * then upsert a single SetPersonalPlanOwnerAndManager result row.
     */
    private applyPersonalPlanOwnershipToTarget;
    /** Update-only for old SetPersonalPlanOwner / SetPersonalPlanProjectManager rows (no insert). */
    private clearLegacyPersonalOwnershipActionRows;
    private shouldUseBatchMigration;
    private UpdateStatus;
    private getAdaptivePollingSeconds;
    /**
     * Recover source->target task mapping after batch execution by matching task name and order.
     * This is used when OperationSet execution succeeds but task IDs are not returned per operation.
     */
    private recoverBatchTaskMappingFromTarget;
    private recoverExistingUnmappedTaskMappings;
    chunkArray<T>(items: T[], size: number): T[][];
    private getGroupAndPlanDbPath;
    private getLargestMappingData;
    private loadPlannerPremiumMappingAsMap;
    private loadLabelBitmaskMap;
    private loadExistingSuccessfulTaskMapping;
    private waitForTargetBucketsWithStableNames;
    private buildBucketMappingWithFallback;
    private syncBucketDisplayOrder;
    private persistBucketMappingSnapshot;
    private recoverMissingBucketMappingsForTasks;
    private ensureExpectedBucketsExist;
    migrateBuckets(plan: any, gs: any, tokenName: any): Promise<void>;
    migrateLabels(plan: any, gs: any, tokenName: any): Promise<void>;
    migrateGoalsAndSprints(plan: any, gs: any, tokenName: any): Promise<void>;
    migrateTasks(plan: any, gs: any, tokenName: any, options?: {
        rerunDeltaOnly?: boolean;
        skipAlreadyMigratedCheck?: boolean;
        overrideSourceTasks?: any[];
    }): Promise<number>;
    /**
     * RERUN SUPPORT: Detect tasks that exist in target but have been modified in source.
     * Compares key fields between source and target task versions.
     *
     * Returns:
     *   modifiedTasks: Array of {sourceTask, targetTask, targetTaskId, modifiedFields: string[]}
     *   onlySourceTasks: Array of source tasks with no target mapping (new tasks to create)
     */
    private detectModifiedTasksForRerun;
    /**
     * Update modified tasks with new field values from source.
     * Stores tracking records for each modification.
     */
    private updateModifiedTasks;
    /**
     * Best-effort project timezone for schedule date normalize.
     * Prefers SOURCE PSS project details, then target. Never throws.
     */
    private resolveScheduleTimeZone;
    private sameNumericField;
    /**
     * Single post-dependency owner for final task Start/End, effort, and percentComplete.
     * Flow: set dates once -> verify calendar dates -> optional one repair -> effort once -> verify.
     * Does not write dates again after successful verification.
     * Same-run guard: subsequent calls for the same target plan skip (migrateTasks multi-pass).
     */
    private finalizeTaskMigrationState;
    /**
     * Sets task StartDate and EndDate from source AFTER dependencies / PSS scheduling.
     *
     * Three cases for same Grid/Timeline view:
     *   1. Dated tasks: write Start/Finish as timezone calendar-day instants (not UTC date prefix).
     *   2. Duration is never copied when Finish exists — PSS derives it from those two dates.
     *      Duration is written only when source has Start and no Finish.
     *   3. No source scheduled dates: clear start/finish AND duration so PSS cannot refill
     *      project-start + 1 day.
     */
    private setTaskDatesFromSource;
    /**
     * Post-creation update: Sets effort fields on target tasks using msdyn_PssUpdateV1 via OperationSet.
     *
     * msdyn_progress / msdyn_percentcomplete are read-only in PSS (derived from effort fields).
     *
     * Primary strategy: copy source msdyn_effort / msdyn_effortcompleted / msdyn_effortremaining
     * exactly so target Effort matches source. Progress-based derivation runs only when source
     * has no effort values to copy.
     */
    private parseTaskNumericField;
    private normalizeSourceProgressPercent;
    /**
     * Build target effort PATCH fields from source task row (exact copy when present).
     */
    private buildTargetEffortFieldsFromSource;
    /**
     * Map Dataverse msdyn_projecttask ids to PSS /tasks({id}) scheduling ids when the API exposes both.
     */
    private buildDataverseToPssTaskIdMap;
    private updateTaskFieldsPostCreation;
    /**
     * Post-creation PATCH for notes and description fields.
     * PSS OperationSet may silently ignore msdyn_notes during PssCreateV1 in some environments.
     * This method verifies notes on target tasks and patches them via direct PATCH if missing.
     */
    private patchTaskDisplaySequencePostCreation;
    private patchTaskNotesPostCreation;
    /**
     * Post-creation bucket fix: PSS PssCreateV1 silently ignores msdyn_projectbucket@odata.bind
     * on task creation, leaving all tasks in the default bucket even though bucket binding is set
     * in the OperationSet payload.
     *
     * Phase 1: PssUpdateV1 via OperationSet — tries multiple field-name formats for the bucket
     *          lookup since different PSS/Dataverse versions may recognise different property names.
     *          After each format attempt, verifies which tasks were fixed and moves on to the next
     *          format only for tasks that still have the wrong bucket.
     * Phase 2: Direct PATCH fallback — for environments that still allow direct PATCH on
     *          msdyn_projecttask. Bails out early if Dataverse returns 0x80040265.
     * Phase 3: Final verification — reads all target tasks and reports mismatches.
     */
    private patchTaskBucketsPostCreation;
    /**
     * Post-creation sprint fix: tasks created with SOURCE sprint IDs (invalid on target).
     * By the time this runs, migrateGoalsAndSprints has stored SprintMapping in DB.
     * Reads that mapping and updates the correct target sprint on each task via PSS OperationSet.
     *
     * IMPORTANT: Direct PATCH to msdyn_projecttasks is silently ignored by Dataverse for
     * navigation/lookup fields (same restriction as effort fields). Must use msdyn_PssUpdateV1
     * inside an OperationSet — same pattern as updateTaskFieldsPostCreation.
     */
    private updateTaskSprintPostBatch;
    /**
     * Consolidated method: Updates all task-related details in a SINGLE loop through source tasks.
     * Handles: Assignments, Dependencies, Checklists
     * Uses PlannerResults as task mapping (SourceTaskId → TargetTaskId).
     * Results stored in PlannerResults table with Action='UpdateTaskDetails'.
     */
    migrateTaskRelatedItems(plan: any, gs: any, tokenName: any, requestedActions?: string[], sourceTaskIds?: string[]): Promise<void>;
    /**
     * Create buckets and tasks in the SAME OperationSet so PSS correctly resolves
     * msdyn_projectbucket@odata.bind on PssCreateV1 (within-transaction reference).
     *
     * Flow:
     *   1. Query existing target buckets (may include renamed default bucket)
     *   2. Create OperationSet
     *   3. Add PssCreateV1 for each SOURCE bucket not yet on target
     *   4. Capture returned GUIDs from PssCreateV1
     *   5. Build complete mapping: sourceBucketId → targetBucketId
     *   6. Update each task's _targetBucketId
     *   7. Add PssCreateV1 for each task with correct bucket binding
     *   8. Execute OperationSet
     */
    private migrateBucketsAndTasksInSameOpSet;
    migrateInBatches<T extends MigrationItem>(projectId: string, resourceType: ResourceType, items: T[], sourceBucketsForSameOpSet?: any[], sourceProjectId?: string): Promise<BatchMigrationResult>;
    /**
     * Dedup helper: Given a list of source items, return only those NOT yet present on the target.
     * For Tasks: matches by msdyn_subject + msdyn_displaysequence (both must match to be "existing").
     * For Buckets: matches by msdyn_name.
     * Handles duplicate names by tracking consumed counts.
     */
    private filterPendingItems;
    migrateTaskCommentsAndAttachments(sourceTasks: any[], targetTaskMapping: Map<string, string>, sourceProjectId: string, sourceGroupId: string, targetGroupId: string, targetProjectId: string, projectName?: string, attachmentOption?: AttachmentMigrationOption, preferReuseExistingTargetFiles?: boolean): Promise<{
        attachmentsCreated: number;
        attachmentFileFailureCount: number;
        attachmentUrlFallbackCount: number;
        tasksWithAttachments: number;
    }>;
    private migrateTaskAttachments;
    /**
     * Check if a file already exists in the target group drive (e.g. after prior SPO/group site migration).
     * Returns the file's webUrl if found, or null if not.
     */
    private getFileExistInTarget;
    /**
     * Find a source group drive item when msdyn_linkuri is missing or URL download failed.
     * Tries: path from URL → Graph getTargetFileDetails/getItemByName → drive search.
     */
    private findSourceGroupFileDetails;
    private describeAttachmentError;
    /** OneDrive / personal library URLs — never download/upload; attach source URL only. */
    private isOneDriveAttachmentUrl;
    /** Normalize host + /sites|teams/{name} for comparing attachment URL vs group site. */
    private extractSharePointSiteKey;
    private getSourceGroupSiteWebUrl;
    /**
     * True only when attachment URL belongs to the SAME source Microsoft 365 group site.
     * Other-group / cross-site / OneDrive → false (caller attaches source URL only).
     */
    private isSameSourceGroupAttachmentUrl;
    private safeDecodeURIComponent;
    private getEncodedFileName;
    private extractAttachmentUniqueId;
    private getAttachmentFilePathFromUrl;
    /**
     * Move a Planner Premium plan from roster container to a group container.
     * Resolves the Planner plan ID by matching project name via /me/planner/plans.
     */
    private associatePlanWithGroup;
    /**
     * Handle graceful stop of migration process.
     * Allows currently running operations to complete before stopping.
     */
    handleMigrationStop(): Promise<void>;
    /**
     * Handle restart of migration after being stopped.
     * Resets internal state and allows migration to resume.
     */
    handleMigrationRestart(groupSetting: any): Promise<void>;
    /**
     * Pause current long-running operation.
     * Used for bulk operations like attachment uploads and batch assignments.
     */
    pauseCurrentOperation(): Promise<void>;
    /**
     * Resume paused operation.
     * Used to continue long-running operations after pause.
     */
    resumeOperation(): Promise<void>;
    /**
     * Check current migration status.
     * Returns true if migration is running, false if stopped.
     */
    isMigrationRunning(): boolean;
    /**
     * Force stop migration immediately without waiting for completion.
     * Used for emergency shutdown or user cancellation.
     */
    forceMigrationStop(): Promise<void>;
}
