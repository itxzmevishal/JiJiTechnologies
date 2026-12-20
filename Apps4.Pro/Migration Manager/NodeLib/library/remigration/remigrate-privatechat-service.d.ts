import { RequestApi } from "../request-api";
import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { DBManager } from "../db-manager";
import { MigratePrivateChat } from "../migrate-privatechat";
export declare class ReMigratePrivateChat {
    private apiReq;
    private graphApi;
    appState: AppState;
    dbManager: DBManager;
    migrationPCService: MigratePrivateChat;
    private actionMsg;
    private reMigrationResult;
    constructor(apiReq: RequestApi, graphApi: GraphApi, appState: AppState);
    reTryPrivateChat(reMigrationResult: any): Promise<void>;
    reTryAddChatMembers(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    reTryChatMessages(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    retryAddMemAndShareHistoryTime(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    reStartPrivateChat(reMigrationResult: any): Promise<void>;
    reStartAddChatMembers(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any): Promise<void>;
    reStartMigrateChatMessages(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any): Promise<void>;
    restartChatMessages(ps: any, sourceChat: any, targetChat: any, actionMsg: any): Promise<void>;
    reRunPrivateChat(reMigrationResult: any): Promise<void>;
    reRunChatMessages(ps: any, chatActionRslts: any, sourceChat: any, targetChat: any, actionMsg: any): Promise<void>;
    updateStatus(message: any, status?: string, result?: any): Promise<void>;
}
