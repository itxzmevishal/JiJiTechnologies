import { MigrateMessageObj } from "../../models/model";
import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatReMigrationService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    static getUserActionResults(TaskId: any, userId: any): Promise<any[]>;
    static getUserChatActionResults(TaskId: any, userId: any, sourceChatId: any): Promise<any[]>;
    MigrateChatFilesPermssions(ps: any, sourceChat: any, targetChat: any, PrivateChatSettings: any, actionMsg: any, action: any): Promise<void>;
    MigrateChatFilePermission(ps: any, sourceChat: any, targetChat: any, file: any, targetFileUserId: any, PrivateChatSettings: any, actionMsg: any, action: any): Promise<void>;
    UpdateMergeMessage(ps: any, targetMsg: any, sourceChat: any, targetChat: any, _data: any, action: any, result: any, Obj: MigrateMessageObj): Promise<void>;
}
