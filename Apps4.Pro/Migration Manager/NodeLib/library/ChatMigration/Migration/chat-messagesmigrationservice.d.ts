import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatMessagesMigration {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    migrateChatMessages(ps: any, sourceChat: any, targetChat: any, privateChatSettings: any, actionMsg: any, action: any): Promise<void>;
    reRunMigrateChatMessage(ps: any, sourceChat: any, targetChat: any, privateChatSettings: any, actionMsg: any, action: any, isStatus81?: any, ReRunFetchTime?: any): Promise<void>;
    reRunChatMessages(ps: any, sourceChat: any, targetChat: any, privateChatSettings: any, actionMsg: any, action: any, filterDateStr?: any): Promise<void>;
}
