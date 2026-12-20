/**
 * Planner Premium (PSS) Calendar Migration Service
 *
 * Supported production flow (no /Draft/Publish):
 * 1) openSession (openproject) → Location header (session node)
 * 2) read source project calendar metadata from PSS
 * 3) if mapped target calendar exists → REUSE (idempotent; do not CreateProjectCalendar again)
 * 4) if target already matches source fingerprint → APPLIED (still sync propertyBag/hours)
 * 5) else POST CreateProjectCalendar on target session node with weekly rules
 * 6) schedule settings are a separate PSS project PATCH (hours/day, timezone, propertyBag)
 */
export interface PssSessionContext {
    sessionNodeUrl: string;
    projectXrmId: string;
    targetProjectXrmId: string;
    xrmUrl: string;
    projectIdentifier?: string;
    tokenExpiry?: number;
}
export interface ProjectCalendarMetadata {
    calendarId: string;
    hoursPerDay: number;
    hoursPerWeek: number;
    daysPerMonth: number;
    timezone: string;
    defaultStartTime?: string;
    defaultFinishTime?: string;
    propertyBag?: Record<string, any>;
}
export interface CalendarRule {
    [key: string]: any;
}
export interface ClonedCalendarResult {
    sourceCalendarId: string;
    targetCalendarId: string;
    rulesCreatedCount?: number;
}
export interface PssCalendarUpdateResult {
    success: boolean;
    message: string;
    calendarId?: string;
}
export declare function openSession(xrmUrl: string, xrmProjectId: string, token: string): Promise<PssSessionContext>;
export declare function openProjectSession(xrmUrl: string, xrmProjectId: string, token: string): Promise<PssSessionContext>;
export declare function validateOrReopenSession(session: PssSessionContext, xrmUrl: string, token: string): Promise<PssSessionContext>;
export declare function parsePropertyBag(propertyBag?: any): Record<string, any>;
export declare function serializePropertyBag(propertyBag?: Record<string, any>): string;
export declare function getSourceProjectCalendar(session: PssSessionContext, sourceProjectId: string, token: string): Promise<ProjectCalendarMetadata>;
export declare function getSourceCalendarRules(calendarId: string, xrmUrl: string, token: string): Promise<CalendarRule[]>;
export declare function createTargetCalendar(sourceCalendar: ProjectCalendarMetadata, xrmUrl: string, token: string, sourceCalendarEntity?: any): Promise<string>;
export declare function cloneCalendarRules(rules: CalendarRule[], targetCalendarId: string, xrmUrl: string, token: string): Promise<number>;
export declare function cloneCalendarDataverse(sourceCalendar: ProjectCalendarMetadata, sourceRules: CalendarRule[], xrmUrl: string, token: string, sourceCalendarEntity?: any): Promise<ClonedCalendarResult>;
export declare function attachCalendar(targetProjectId: string, targetCalendarId: string, xrmUrl: string, token: string): Promise<void>;
export declare function recalcProject(projectId: string, xrmUrl: string, token: string): Promise<void>;
export declare function attachCalendarToTargetProject(targetProjectId: string, targetCalendarId: string, xrmUrl: string, token: string): Promise<void>;
export declare function updatePssProject(session: PssSessionContext, targetProjectId: string, calendarMetadata: ProjectCalendarMetadata, newCalendarId: string, token: string): Promise<{
    session: PssSessionContext;
    result: PssCalendarUpdateResult;
}>;
export declare function updatePssProjectCalendarSettings(session: PssSessionContext, targetProjectId: string, calendarMetadata: ProjectCalendarMetadata, newCalendarId: string, token: string): Promise<PssCalendarUpdateResult>;
export declare function publishProject(session: PssSessionContext, targetProjectId: string, token: string): Promise<{
    session: PssSessionContext;
    published: boolean;
}>;
export declare function publishPssProjectChanges(session: PssSessionContext, targetProjectId: string, token: string): Promise<boolean>;
export declare function validatePropertyBagFormat(propertyBag: any): {
    valid: boolean;
    error?: string;
};
export declare function isTokenOrSessionExpired(error: any): boolean;
export declare function migrateProjectCalendar(params: {
    sourceXrmUrl: string;
    sourceProjectId: string;
    targetXrmUrl: string;
    targetProjectId: string;
    pssToken: string;
    dataverseToken: string;
    publishChanges?: boolean;
    sourcePssToken?: string;
    sourceDvToken?: string;
    /** When set (idempotent retry), skip creating another calendar and treat as REUSED. */
    existingTargetCalendarId?: string;
    onProgress?: (stage: string, message: string) => void | Promise<void>;
}): Promise<{
    success: boolean;
    message: string;
    calendarId?: string;
    sourceCalendarId?: string;
    calendarAction?: 'REUSED' | 'CREATED' | 'APPLIED' | 'FAILED';
    apiEntity?: string;
    errorStatus?: number;
    errorBody?: string;
}>;
/**
 * Copy project-level schedule settings (hours/day, timezone, work week) without creating
 * a custom calendar. Only PATCHes fields that exist on source AND differ on target, so
 * plans that already match tenant defaults are left unchanged.
 */
export declare function applyPssProjectScheduleSettings(params: {
    sourceXrmUrl: string;
    sourceProjectId: string;
    targetXrmUrl: string;
    targetProjectId: string;
    pssToken: string;
    sourcePssToken?: string;
    publishChanges?: boolean;
    onProgress?: (stage: string, message: string) => void | Promise<void>;
}): Promise<{
    success: boolean;
    message: string;
    scheduleSettingsAction?: 'SKIPPED_ALREADY_MATCHED' | 'UPDATED' | 'FAILED';
    propertyBagApplied?: boolean;
}>;
declare const _default: {
    openSession: typeof openSession;
    openProjectSession: typeof openProjectSession;
    validateOrReopenSession: typeof validateOrReopenSession;
    getSourceProjectCalendar: typeof getSourceProjectCalendar;
    getSourceCalendarRules: typeof getSourceCalendarRules;
    createTargetCalendar: typeof createTargetCalendar;
    cloneCalendarRules: typeof cloneCalendarRules;
    cloneCalendarDataverse: typeof cloneCalendarDataverse;
    attachCalendar: typeof attachCalendar;
    attachCalendarToTargetProject: typeof attachCalendarToTargetProject;
    updatePssProject: typeof updatePssProject;
    updatePssProjectCalendarSettings: typeof updatePssProjectCalendarSettings;
    publishProject: typeof publishProject;
    publishPssProjectChanges: typeof publishPssProjectChanges;
    migrateProjectCalendar: typeof migrateProjectCalendar;
    applyPssProjectScheduleSettings: typeof applyPssProjectScheduleSettings;
    serializePropertyBag: typeof serializePropertyBag;
    parsePropertyBag: typeof parsePropertyBag;
    validatePropertyBagFormat: typeof validatePropertyBagFormat;
    isTokenOrSessionExpired: typeof isTokenOrSessionExpired;
};
export default _default;
