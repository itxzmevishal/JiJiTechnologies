import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { RetrySettings } from "../../models/model";
import { StorageSettingsC } from "../../storage-settings";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatRetryService } from "./chat-retryservice";
export declare class ChatRetryBySettingsService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    StorageSettingC: StorageSettingsC;
    chatCommonService: ChatCommonService;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    reTryPCTaskBySettings(reMigrationResult: any, retrySettings: RetrySettings): Promise<void>;
    RetryCreateChatThreadAction(ps: any, TaskId: string, actionResult?: any): Promise<void>;
    RetryAddChatMembersAction(ps: any, TaskId: string, actionResult?: any): Promise<void>;
    RetryMigrateMessagesAction(ps: any, TaskId: string, actionResult?: any): Promise<void>;
    RetrySpecificTaskResults(dataTaskRslts: any, requestId: any, reportName: any): Promise<{
        Status: string;
        Results: any[];
    }>;
    UpdateTaskResultInTaskSumarryDB(taskResult: any, summaryTableName: string, dbPath: string, successRecordIds?: any[]): Promise<void>;
    RetryFailedFetchChatMessages(pcSetting: any, taskResult: any, chatRetry: ChatRetryService): Promise<void>;
    RetryFailedChatMessageByResult(pcSetting: any, taskResult: any, chatRetry: ChatRetryService): Promise<void>;
    RetryFailedAddChatMembers(pcSetting: any, taskResult: any): Promise<void>;
}
