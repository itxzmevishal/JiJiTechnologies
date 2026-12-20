import { AppState } from '../appstate';
import { SQLDBManager } from '../database-manager';
import { GraphApi } from '../graph-api';
import { TMSettings } from '../tm.settings';
/**
 * Handles all retry/remigration logic for PremiumPlans jobs.
 * Called from remigration.ts — keeps ReMigration class clean.
 */
export declare class RemigrationPlannerPremium {
    private readonly appState;
    private readonly migrationGraphApi;
    private readonly sqlDBManager;
    private readonly tmSettings;
    private static readonly ActionResumeOrder;
    /**
     * Maps each action name to known status codes that commonly require retries.
     * Retry eligibility is intentionally broader in shouldRetry() to handle
     * previously unseen/non-standard failure codes from initial migrations.
     */
    private static readonly FailureCodesByAction;
    /**
     * Tracks which retry scopes have already been triggered in this run so we
     * do not double-run the same logical retry for one plan.
     */
    private readonly retriedScopes;
    constructor(appState: AppState, migrationGraphApi: GraphApi, sqlDBManager: SQLDBManager, tmSettings: TMSettings);
    /**
     * Returns true when this actionResult record should trigger a retry.
     * Criteria:
     *  - Action and StatusCode must be non-empty
     *  - StatusCode must not be '0' (success) or '25' (in-progress)
     *  - Warning ('03') retries are opt-in (only when details indicate retryable/incomplete state)
     *  - StatusCode must appear in the per-action failure table, OR be '16' (generic failure)
     *  - Check if error is transient (contains specific markers in Details)
     */
    shouldRetry(actionResult: any): boolean;
    private isRetryableWarning;
    shouldResume(actionResult: any): boolean;
    private getRetryScope;
    private getActionOrder;
    private loadPlanForAction;
    private dispatchAction;
    /**
     * Main entry point called from remigration.ts for each failed action record.
     *
     * Dispatch table by action name:
     *  - CreatePremiumPlan            → full createPremiumPlan() (plan was never created)
     *  - MigrateBuckets               → retryFromBuckets() (plan exists; redo buckets→tasks→details→attachments)
     *  - All other downstream actions → retryFromBuckets() (plan + buckets exist; tasks/details need redo)
     *
     * Deduplication: only one retry per (JobId|SourceGroupId|SourcePlanId) per run.
     */
    retryAction(actionResult: any, groupSetting: any): Promise<void>;
    resumeAction(actionResult: any, groupSetting: any): Promise<void>;
    /**
     * Stop the migration process gracefully.
     * Sets the stop flag and waits for current operations to complete.
     */
    stopMigration(): Promise<void>;
    /**
     * Restart migration after it was stopped.
     * Resets the stop flag and resumes retries.
     */
    restartMigration(): Promise<void>;
    /**
     * Check if migration is currently stopped.
     */
    isStopRequested(): boolean;
    /**
     * Resume retries from last known state after a stop.
     * Called when restarting migration to continue with failed plans.
     */
    resumeFailedPlans(jobId: string, groupSettings: any): Promise<void>;
    resumeInterruptedPlans(jobId: string, groupSetting: any): Promise<boolean>;
}
