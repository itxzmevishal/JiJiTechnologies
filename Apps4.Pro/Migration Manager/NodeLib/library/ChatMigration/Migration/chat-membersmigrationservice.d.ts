import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatMembersMigrationService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    addChatMembers(ps: any, srcChat: any, trgtChat: any, actionMsg: any, action: any): Promise<void>;
    addChatMember(ps: any, srcChat: any, trgtChat: any, memberInfo: any, actionMsg: any, action: any, shareHistoryTime?: number): Promise<void>;
    addChatMemberRestAPI(trgtChatId: any, TargetUserId: any, shareHistoryTime?: number): Promise<void>;
    retryAddMemAndShareHistoryTime(ps: any, sourceChat: any, targetChat: any, filterMember: any, actionMsg: any, action: any): Promise<void>;
    addChatMemberswithShareHistoryTime(ps: any, sourceChat: any, targetChat: any, memberInfo: any, actionMsg: any, shareHistoryTime: string, action: any): Promise<void>;
}
