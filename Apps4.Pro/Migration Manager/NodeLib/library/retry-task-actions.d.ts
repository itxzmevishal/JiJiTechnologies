import { AppState, NodeService } from ".";
import { GraphApi } from "./graph-api";
import { MigratorService } from "./migrator-service";
export declare class RetryTaskActions {
    private appstate;
    private graphApi;
    private migratorservice;
    private taskInfo;
    private teamInfo;
    private TargetTeamsTokenName;
    constructor(appstate: AppState, graphApi: GraphApi, migratorservice: MigratorService);
    manageQuickAction(_taskResults: any, requestId: any, reportName: any, nodeService: NodeService): Promise<{
        Status: string;
        Results: any[];
    }>;
    UpdateTaskResultInTaskSummaryDB(taskResult: any, summaryTableName: string, successRecordIds?: any[], dbPath?: any): Promise<void>;
    private getMigrationSettings;
    private UpdateStatus;
}
