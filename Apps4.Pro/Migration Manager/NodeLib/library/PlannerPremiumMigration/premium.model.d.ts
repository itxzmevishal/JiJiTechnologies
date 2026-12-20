export interface MigrationItem {
    id: string;
    payload: any;
}
export type ResourceType = "Bucket" | "Task" | "Assignment";
export type AttachmentMigrationOption = 'None' | 'CopyUrls' | 'CopyUrlsAndSharePoint';
export interface OperationResult {
    operationId: string;
    taskId: string;
    taskName: string;
    status: 'Success' | 'Failed' | 'Skipped';
    targetEntityId?: string;
    error?: string;
}
export interface BatchMigrationResult {
    totalItems: number;
    successCount: number;
    failedCount: number;
    skippedCount: number;
    operations: OperationResult[];
}
