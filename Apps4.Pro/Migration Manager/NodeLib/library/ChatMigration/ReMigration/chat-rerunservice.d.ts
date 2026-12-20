import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class ChatReRunService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    StorageSettingC: any;
    chatCommonService: any;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    reRunPrivateChat(reMigrationResult: any, ReRunFetchTime?: any): Promise<void>;
    RerunCommonFunction(ps: any, allMsgs: any, rerunTime: any): Promise<void>;
    reRunChatMessages(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any, startDateStr: any): Promise<void>;
    removeMigratedChatMembers(ps: any, srcChat: any, trgtChat: any, actionMsg: any): Promise<void>;
    EditDuplicateMessages(ps: any, privateChatSettings: any): Promise<void>;
    updateExistMsgs(ExistArray: any, messageResult: any, ps: any, PrivateChatSettings: any): Promise<void>;
    postNotExistMsgs(notExistMsgsObj: any, UserChats: any, ps: any, PrivateChatSettings: any): Promise<void>;
}
