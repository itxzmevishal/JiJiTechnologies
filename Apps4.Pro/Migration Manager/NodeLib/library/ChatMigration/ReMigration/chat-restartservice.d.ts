import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { StorageSettingsC } from "../../storage-settings";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatRestartService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    StorageSettingC: StorageSettingsC;
    chatCommonService: ChatCommonService;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    reStartPrivateChat(reMigrationResult: any): Promise<void>;
    reStartAddChatMembers(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any): Promise<void>;
    reStartMigrateChatMessages(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any, isThreadStop?: boolean): Promise<void>;
    restartChatMessages(ps: any, sourceChat: any, targetChat: any, actionMsg: any, mappedChatMembers: any): Promise<void>;
}
