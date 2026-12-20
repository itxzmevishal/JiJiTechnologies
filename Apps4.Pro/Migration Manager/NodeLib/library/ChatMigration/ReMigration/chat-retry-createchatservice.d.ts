import { AppState, ChatRetryService } from "../..";
import { GraphApi } from "../../graph-api";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class RetryChatCreationSVC {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    action: string;
    chatCommonService: ChatCommonService;
    chatRetryService: ChatRetryService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    retryCreateChatThreadAction(reMigrationResult: any): Promise<void>;
    retrySelectedChats(reMigrationResult: any, sourceChatIds: any): Promise<void>;
}
