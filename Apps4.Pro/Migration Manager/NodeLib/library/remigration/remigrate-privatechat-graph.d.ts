import { RequestApi } from "../request-api";
import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { DBManager } from "../db-manager";
import { MigratePrivateChat } from "../migrate-privatechat";
import { SQLDBManager } from "../database-manager";
import { MigratePrivateChatCommonService } from "../migration/migrate-privatechatcommon-service";
import { ChatGraphApiService } from "../ChatMigration/Common/chat-graphapiservice";
export declare class ReMigratePrivateChatGraph {
    private apiReq;
    private graphApi;
    PrivateChatGraphApi: ChatGraphApiService;
    appState: AppState;
    dbManager: DBManager;
    migrationPCService: MigratePrivateChat;
    private actionMsg;
    privateChatSettings: any;
    action: string;
    sqldbManager: SQLDBManager;
    privatechatCommonService: MigratePrivateChatCommonService;
    constructor(apiReq: RequestApi, graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    TargetTokenName: string;
    TargetTeamsTokenName: string;
    newMode: boolean;
    removeChatMember(chatId: any, userId: any): Promise<void>;
    updateStatus(message: any, status?: string, result?: any): Promise<void>;
}
