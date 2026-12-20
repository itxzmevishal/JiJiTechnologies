import { AppState } from "../../appstate";
import { MigrateMessageObj } from "../../models/model";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatMergeMessageService {
    private graphApi;
    private _PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    constructor(graphApi: GraphApi, _PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    migrateChatMergeMessage(ps: any, sourceChat: any, targetChat: any, sourceChatMemberInfo: any, message: any, PrivateChatSettings: any, actionMsg: any, action: any, Obj: MigrateMessageObj): Promise<boolean>;
    PostMergeMessage(ps: any, sourceChat: any, targetChat: any, _data: any, action: any, result: any, Obj: MigrateMessageObj): Promise<void>;
    RetryPostMsgIfTooManyRequestError(ps: any, sourceChat: any, targetChat: any, _data: any, result: any, Obj: MigrateMessageObj, isRetry: any): Promise<void>;
    ResolveAttachmentObjfromContent(_data: any): any;
    SplitAndPostMergeMessage(ps: any, sourceChat: any, targetChat: any, result: any, Obj: MigrateMessageObj, isRetry: any, splitCount?: number): Promise<void>;
    PostSplitedMsgContent(ps: any, sourceChat: any, targetChat: any, _data: any, Obj: MigrateMessageObj, result: any, splitCount: any, msgContent: any): Promise<void>;
    PostPlaceHolderMessageToChat(ps: any, sourceChat: any, targetChat: any, result: any, Obj: MigrateMessageObj, isRetry: any): Promise<void>;
}
