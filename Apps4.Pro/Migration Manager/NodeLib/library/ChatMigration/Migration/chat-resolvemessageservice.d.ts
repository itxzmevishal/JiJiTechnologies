import { AppState } from "../../appstate";
import { MigrateMessageObj } from "../../models/model";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatResolveMessageService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    resolveMessages(ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, msg: any, actionMsg: any, PrivateChatSettings: any, result: any, Obj: MigrateMessageObj): Promise<string>;
    getInlineImage(content: any, message: any, actionMsg: any, PrivateChatSettings: any, ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, result: any, senderInfo: any, Obj: MigrateMessageObj): Promise<any>;
    getAudioVideoContents(content: any, message: any, actionMsg: any, PrivateChatSettings: any, ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, result: any, senderInfo: any, Obj: MigrateMessageObj): Promise<any>;
    postDummyMessage(ps: any, sourceChat: any, targetChat: any, message: any, DummymessageTxt: any, result: any, Obj: any, statusCode: any, OwnerUPN?: any, sourceFileUserUPN?: any, isOneDriveNotProvisioned?: any): Promise<void>;
}
