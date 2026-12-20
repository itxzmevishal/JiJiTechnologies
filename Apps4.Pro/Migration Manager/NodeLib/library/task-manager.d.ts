import { SQdatabase } from "./sqlite.service";
import { GraphApi } from "./graph-api";
import { SQLDBManager } from "./database-manager";
import { AppState } from "./appstate";
import { MigratorService } from "./migrator-service";
export declare class TaskManager {
    sqlDb: SQdatabase;
    dbmanager: SQLDBManager;
    migratorService: MigratorService;
    appState: AppState;
    graphApi: GraphApi;
    constructor(graphAPI: GraphApi);
    saveTaskInDB(result: any, appstate: any, migratorService: any): Promise<unknown>;
    resolveTeamJob(MigrationResult: any, isJobExist?: any, actionMsg?: any): Promise<void>;
    resolveSharePointJob(MigrationResult: any, isJobExist?: any, actionMsg?: any): Promise<void>;
    saveTeamLicense(taskId: any, taskType: any, targetUserAccount: any, SubscriptionToken: any): Promise<void>;
    resolvePrivateChatTask(result: any): Promise<any>;
    updateTaskProgress(message: any): Promise<void>;
    getAllTasksFromDB(taskType: any): Promise<any[]>;
    getAllTasksByPriority(taskType: any): Promise<any[]>;
    getMigratedTasksDetails(tasksIds: any, appstate?: any, isExporttoExcel?: any, exportSettings?: any): Promise<any[]>;
    getMigratedTaskDetails(taskId: any, appstate?: any, isExporttoExcel?: any, exportSettings?: any, includeTasksSettings?: any, tasksIds?: any): Promise<any[]>;
    getPrivateChatTaskResults(taskId: any, jobResult: any, isExporttoExcel: any, exportSettings: any, type: any): Promise<any>;
    _getPrivateChatTaskResults(taskId: any, type: any): Promise<{
        ActionResults: any[];
        ChatMessageResult: any[];
        ChatUserResult: any[];
        ChatFilePermissionResult: any[];
        FilesTabViewResult: any[];
        TotalNoofErrors: any[];
        TotalNoofWarnings: any[];
    }>;
    includeNewColumn(result: any, newkeys: any, oldkeys: any, merge?: any): Promise<void>;
    resolveTaskDetails(jobResult: any, jobSetting: any): Promise<any>;
    getErrorActionResultCount(migrationResult: any): Promise<{
        ErrorActionRsltCount: number;
        WarningActionRsltCount: number;
    }>;
    getRecordsWithQuery(tableName: any, query: any, dbName?: any): Promise<number>;
    getErrorCount(tableName: any, query: any, dbName?: any): Promise<number>;
    getMigratedTaskStatus(tasks: any, taskType: any, resourceType: any): Promise<any[]>;
    saveEditedTaskDetails(result: any, requestId: any): Promise<string>;
    editSubtasks(taskId: any, taskType: any): Promise<void>;
    addColumnsIfNotExist(tableName: any, columnNames: any, dbName?: any): Promise<void>;
    updatePCDetailsinDB(_actionResults: any, TaskId: any, tableName: any, columns: any, keys: any): Promise<void>;
    saveBulkEditedTasksDetails(data: any): Promise<string>;
    getTaskSettings(data: any): Promise<{
        taskSettings: any[];
        UsersMapping: any[];
        ActionResults: any[];
        OneDriveNotProvisionedUsers: any[];
        LicenseNotFoundUsers: any[];
        pcSettings: any[];
        ChatAlreadyReadResults: any;
    } | {
        taskSettings: any[];
        teamSettings: any[];
        channelSettings: any[];
        tabSettings: any[];
        siteSettings?: undefined;
        listSettings?: undefined;
        librarySettings?: undefined;
    } | {
        taskSettings: any[];
        siteSettings: any[];
        listSettings: any[];
        librarySettings: any[];
        teamSettings?: undefined;
        channelSettings?: undefined;
        tabSettings?: undefined;
    }>;
    GetAllTasksAlreadyMigratedChats(): Promise<any[]>;
    GetAllTasksReadChats(): Promise<any[]>;
    getPCTaskDetails(data: any): Promise<{
        taskSettings: any[];
        UsersMapping: any[];
        ActionResults: any[];
        OneDriveNotProvisionedUsers: any[];
        LicenseNotFoundUsers: any[];
        pcSettings: any[];
        ChatAlreadyReadResults: any;
    }>;
    getAllTasksIdFromDB(taskType: any): Promise<any[]>;
    updateTaskDetails(data: any): Promise<void>;
    RetryTeamSubTask(data: any): Promise<void>;
    getTaskSettingsByTaskId(task: any): Promise<any[]>;
    addNewTaskSettingToDB(data: any, srcTenant?: any, trgtTenant?: any): Promise<void>;
    addNewActionSettingsToDB(data: any): Promise<void>;
    getTeamTaskResults(taskId: any, errorType: any): Promise<{}>;
    getSubTasks(parentTaskId: any): Promise<{
        SubTasks: any[];
    }>;
    getSharePointTaskResults(taskId: any, errorType: any): Promise<{
        ActionResults: any[];
    }>;
    saveBulkEditedTasks(data: any): Promise<string>;
    resolvePrivateChatBulkEditSettings(privateChatSettings: any, bulkEditSettings: any, taskId: any): Promise<void>;
}
