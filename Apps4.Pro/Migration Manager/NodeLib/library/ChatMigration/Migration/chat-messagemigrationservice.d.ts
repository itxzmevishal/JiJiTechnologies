import { AppState } from "../../appstate";
import { MigrateMessageObj } from "../../models/model";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatMessageMigrationService {
    private graphApi;
    private _PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, _PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    migrateChatMessage(ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, message: any, PrivateChatSettings: any, actionMsg: any, action: any, Obj: MigrateMessageObj): Promise<void>;
}
