import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatRetryService } from "../ReMigration/chat-retryservice";
export declare class RetryChatService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    action: string;
    chatCommonService: ChatCommonService;
    chatRetryService: ChatRetryService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    RetryChat(taskSetting: any): Promise<void>;
}
