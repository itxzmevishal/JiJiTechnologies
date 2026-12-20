import { GraphApi } from "../graph-api";
export declare class AllTasksResultSummary {
    private grpahAPI;
    constructor(grpahAPI: GraphApi);
    GetAllTasksResultsByType(taskType: any, type: any, isSync: any, isExport: any, settings: any): Promise<{
        LastSyncTime: string;
        Data: any[];
        Count: unknown;
    }>;
    GetAllTasksResultsSummary(taskType: any, type: any, isSync: any, isExport: any, settings: any): Promise<{
        LastSyncTime: string;
        Data: any[];
        Count: unknown;
    }>;
    getPrivateChatSummaryReportFromDB(tableName: any, dbpath: any): Promise<any[]>;
    exportMigrationSummary(tableName: any): Promise<void>;
    getDetailedStatus(object: any, keys: any, taskType: any): string;
    GetLastSyncDateTime(tableName: any, dbPath: any): Promise<string>;
    resolveSummaryColumnData(tableName: any, results: any, get: boolean): Promise<void>;
    apiGridoperations(data: any, taskType: any, reportNmae: any): Promise<{
        Data: any[];
        Count: any;
    }>;
    dataLimt(tableName: any, db_Name: any, data: any): Promise<any[]>;
    getValidColumns(reportName: string, taskType: string): string[];
    getFilterQuerySettings(filtersettings: any, reportNmae: any, taskType: any): {
        filtersett: string;
        filterTerms: any[];
    };
    gettableName(reportName: any, taskType: any): string;
    generateSearchQuery(searchSettings: any, reportNmae: any, taskType: any): any;
    mapOperator(operator: any): string;
    searchTasks(searchSettings: any, reportNmae: any, taskType: any): any[];
    private getTaskStatus;
}
