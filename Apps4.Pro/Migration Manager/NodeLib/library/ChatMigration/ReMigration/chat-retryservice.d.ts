import { MigrateMessageObj } from "../../models/model";
import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { StorageSettingsC } from "../../storage-settings";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
type UrlMap = {
    [msgId: string]: {
        SourceUrl: string;
        targetUrl: string;
        SourceFileUserId?: string;
        SourceMessageId?: string;
        TargetFileUserId?: string;
    }[];
};
export declare class ChatRetryService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    StorageSettingC: StorageSettingsC;
    chatCommonService: ChatCommonService;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    reTryPrivateChat(reMigrationResult: any, ReRunFetchTime?: any): Promise<void>;
    retryFetchingUserChats(ps: any, userRslt: any): Promise<void>;
    retryFetchingUserMessages(ps: any, userRslt: any, actionResult: any): Promise<void>;
    reTryAddChatMembers(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    RestartStoppedChatThread(privateChatSettings: any, ps: any, actionResult: any, sourceChat: any, targetChat: any, action: any, actionMsg: any): Promise<void>;
    StarttheChatThreadFromStoppedMessage(ps: any, sourceChat: any, targetChat: any, actionResult: any, stoppedMsgs: any, actionMsg: any): Promise<void>;
    reTryChatMessages(privateChatSettings: any, ps: any, actionResult: any, actionMsg: any): Promise<void>;
    RetryFailedMessage(ps: any, sourceChat: any, members: any, msgResult: any, mergeMessageObj: any, actionMsg: any): Promise<void>;
    retryAddMemAndShareHistoryTime(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    retryMigrateChatFilePermissions(ps: any, actionResult: any, actionMsg: any): Promise<void>;
    retryFailedAddFilePermission(ps: any, actionResult: any, fileRslt: any, actionMsg: any): Promise<void>;
    removeMigratedChatsInfo(migratedChat: any): Promise<void>;
    retryRemoveMemeber(ps: any, actionRst: any, actionMsg: any): Promise<void>;
    retryAttachments(ps: any, sourceChat: any, targetChat: any, sourceChatMembers: any, PrivateChatSettings: any, actionResult: any, action: any, Obj: MigrateMessageObj): Promise<void>;
    retryFailedMessage(ps: any, sourceChat: any, targetChat: any, msgRst: any, sourceChatMembers: any, PrivateChatSettings: any, actionResult: any, action: any, Obj: MigrateMessageObj): Promise<void>;
    ResolveTargetMessageContent(message: any, targetMessage: any, htmlContent: any, isUpdate: any): Promise<{
        targetMessage: any;
        isUpdate: any;
    }>;
    EditDummyMessages(ps: any, sourceChat: any, targetChat: any, sourceChatMembers: any, message: any, PrivateChatSettings: any, result: any, action: any, Obj: MigrateMessageObj): Promise<void>;
    deleteChatInfoFromStorageSetting(sourceChatId: any, targetChatId: any): Promise<void>;
    updateChatTopic(migratedChat: any): Promise<void>;
    removeChatMember(chatId: any, userId: any): Promise<void>;
    retryAttchmentURLEdit(actionResult: any, taskTargetcutover: any): Promise<any>;
    updateAttachmentUrlsInChatByTargetChatId(targetChatId: string, taskId: string, taskTargetcutover: any, actionResult: any): Promise<any>;
    private getTargetMessageDataMap;
    isDomainDifferenceFoundBetweenDBs(dbPath1: string, table1: string, latestRows2: any[]): Promise<boolean>;
    processMessagesAndUpdateContent(targetChatId: string, messageData: UrlMap | string[], useSourceDomain: boolean, domainMappings: any, actionResult: any): Promise<void>;
    replaceTargetUrlWithSourceSuffixInMessage(messageHtml: string, urlMap: UrlMap, targetChatId: string, messageId: string): Promise<string>;
    private safeReplaceSharePointUrls;
    private updateFailedUrlsInDb;
    private removeFailedUrlsFromDb;
}
export {};
