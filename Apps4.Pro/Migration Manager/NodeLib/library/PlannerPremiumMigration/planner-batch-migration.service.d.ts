import { GraphApi } from '../graph-api';
/**
 * Batch migration status enumeration
 */
export declare enum BatchStatus {
    PENDING = "Pending",
    IN_PROGRESS = "InProgress",
    SUCCESS = "Success",
    FAILED = "Failed",
    RETRY_IN_PROGRESS = "RetryInProgress",
    PERMANENT_FAILED = "PermanentFailed"
}
/**
 * Entity types for migration
 */
export declare enum EntityType {
    BUCKET = "Bucket",
    TASK = "Task",
    ASSIGNMENT = "Assignment"
}
/**
 * Operation set execution result
 */
export interface OperationSetResult {
    operationSetId: string;
    success: boolean;
    errorMessage?: string;
    executionTimeMs: number;
}
/**
 * Batch execution result
 */
export interface BatchExecutionResult {
    batchId: string;
    entityType: EntityType;
    totalEntities: number;
    operationSetResult: OperationSetResult | null;
    verifiedCount: number;
    failedCount: number;
    status: BatchStatus;
}
/**
 * Migration entity with tracking info
 */
export interface MigrationEntity {
    id: string;
    sourceId: string;
    projectId: string;
    data: any;
    bucketId?: string;
    taskId?: string;
}
/**
 * Migration batch tracking
 */
export interface MigrationBatch {
    batchId: string;
    entityType: EntityType;
    batchNumber: number;
    operationSetId?: string;
    entities: MigrationEntity[];
    status: BatchStatus;
    retryCount: number;
    createdAt: Date;
    executedAt?: Date;
    completedAt?: Date;
    errorMessage?: string;
}
/**
 * PlannerBatchMigrationService
 *
 * Handles batch migration of Planner entities (Buckets, Tasks, Assignments)
 * using Dataverse OperationSets with automatic retry and verification.
 *
 * Key Features:
 * - Splits entities into batches of max 20 operations
 * - Creates and executes OperationSets atomically
 * - Verifies created entities by querying Dataverse
 * - Automatic retry logic (max 3 retries)
 * - Tracks migration status and mappings in database
 * - Handles entity dependencies (Tasks→Buckets, Assignments→Tasks)
 */
export declare class PlannerBatchMigrationService {
    private graphApi;
    private tokenName;
    private readonly MAX_OPERATIONS_PER_SET;
    private readonly MAX_RETRIES;
    private readonly BATCH_ID_PREFIX;
    private readonly VERIFICATION_DELAY_MS;
    constructor(graphApi: GraphApi, tokenName: string);
    /**
     * Main migration orchestrator
     * Processes buckets → tasks → assignments in dependency order
     */
    migratePlannerProject(projectId: string, buckets: any[], tasks: any[], assignments: any[]): Promise<{
        success: boolean;
        summary: any;
    }>;
    /**
     * Process a batch of entities with retry logic
     * @returns Successful count and idMap for dependency tracking
     */
    private processBatch;
    /**
     * Execute batch with automatic retry logic
     */
    private executeBatchWithRetry;
    /**
     * Execute a single batch by creating and executing OperationSet
     */
    private executeSingleBatch;
    /**
     * Build operation for specific entity type
     */
    private buildOperation;
    /**
     * Verify batch execution by querying Dataverse for created entities
     * Since OperationSet returns overall success/failure, we verify by checking if entities exist
     */
    private verifyBatchExecution;
    /**
     * Query Dataverse to find a created entity
     * Uses unique properties to identify the entity
     */
    private findCreatedEntity;
    /**
     * Create new batch for retry with only failed entities
     */
    private createRetryBatch;
    /**
     * Split entities into batches of MAX_OPERATIONS_PER_SET
     */
    private splitIntoBatches;
    /**
     * Dataverse API: Create OperationSet
     */
    private createOperationSet;
    /**
     * Dataverse API: Add operation to OperationSet
     */
    private addOperationToSet;
    /**
     * Dataverse API: Execute OperationSet
     */
    private executeOperationSet;
    /**
     * Save batch metadata to database
     */
    private saveBatchToDatabase;
    /**
     * Update entity status in database
     */
    private updateEntityInDatabase;
    /**
     * Utility: Delay execution
     */
    private delay;
}
