import { AppState } from "../..";
import { GraphApi } from "../../graph-api";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatRetryService } from "./chat-retryservice";
export declare class ChatRetryMembersSVC {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    action: string;
    chatCommonService: ChatCommonService;
    chatRetryService: ChatRetryService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    reTryPrivateChatMembers(reMigrationResult: any): Promise<void>;
}
