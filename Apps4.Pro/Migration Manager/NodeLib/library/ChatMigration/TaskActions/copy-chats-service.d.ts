import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatCommonService } from "../Common/chat-commonservice";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class CopyChatActionService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    CopyChats(chats: any[]): Promise<void>;
    MigrateORCopyChat(): Promise<void>;
}
