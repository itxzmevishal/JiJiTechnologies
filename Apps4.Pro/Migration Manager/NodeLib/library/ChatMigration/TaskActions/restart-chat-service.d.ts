import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class RestartChatService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    RestartChat(taskSetting: any): Promise<void>;
}
