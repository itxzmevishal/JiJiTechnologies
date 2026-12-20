import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatCreationService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    migrateChat(ps: any, sourceChat: any, targetChatsInfo: any, privateChatSettings: any, actionMsg: any, action: any): Promise<void>;
    addMigratedChatstoCommonDB(ps: any, sourceChat: any, targetChat?: any, _mappedChatMembers?: any): Promise<void>;
    updateMigratedChatstoCommonDB(ps: any, sourceChat: any, targetChat: any, _mappedChatMembers?: any): Promise<void>;
    createChatIfNeeded(ps: any, sourceChat: any, targetChatsInfo: any, privateChatSettings: any, actionMsg: any, action: any): Promise<any>;
    getNewlyCreatedChatandMembersInfo(chatId: any, trgtChatsInfo: any): Promise<void>;
    getNewlyCreatedChatandMembersInfoRestApi(chatId: any, trgtChatsInfo: any): Promise<void>;
}
