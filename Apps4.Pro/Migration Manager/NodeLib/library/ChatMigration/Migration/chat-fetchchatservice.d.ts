import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatFecthService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    SyncUserChatAction(): Promise<void>;
    getUserChats(userID: any, requestId: any, actionMsg?: string): Promise<any>;
    getResolveChatDetails(chats: any, userID: any): Promise<{
        ChatIds: any[];
        chatsArray: any[];
    }>;
    ResolveandUpdate(chats: any, userID: any): Promise<any[]>;
}
