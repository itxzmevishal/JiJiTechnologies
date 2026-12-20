import { AppState } from "../../appstate";
import { MigrateMessageObj } from "../../models/model";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatResolveAttachmentsService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    resolveAttachments1(ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, msg: any, content: any, actionMsg: any, PrivateChatSettings: any, result: any, mappInfo: any, Obj: MigrateMessageObj): Promise<any>;
    resolveReferencetype(ps: any, sourceChat: any, targetChat: any, msg: any, attach: any, sourceChatMemberInfo: any, content: any, PrivateChatSettings: any, result: any, Obj: any): Promise<any>;
    resolvecodeSnippet(ps: any, sourceChat: any, targetChat: any, message: any, attach: any, sourceChatMemberInfo: any, PrivateChatSettings: any, maxNameLength: any, codeSnippet: any, result: any, senderInfo: any, Obj: any): Promise<any>;
    resolveVoiceRecordingCard(ps: any, sourceChat: any, targetChat: any, message: any, attach: any, sourceChatMemberInfo: any, PrivateChatSettings: any, maxNameLength: any, audioCnt: any, result: any, senderInfo: any, Obj: any): Promise<any>;
    resolveCallRecordings(ps: any, sourceChat: any, targetChat: any, msg: any, content: any, sourceChatMemberInfo: any, PrivateChatSettings: any, result: any, Obj: any): Promise<any>;
    uploadContents(userUPN: any, response: any, fileName: any, filePath: any): Promise<any>;
    GetUserByUserId(userId: any, tokenName: any, isThrowError?: boolean): Promise<any>;
}
