import { AppState } from '../..';
import { YammerApi } from '../yammer-api';
import { NetworkInfo, YammerGroupSetting, YammerJobSettings } from '../yammer-util';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { SQLDBManager } from '../../database-manager';
import { GraphApi } from '../../graph-api';
import { YammerCommon } from '../yammer-common';
import { VivaGRaphApi } from '../viva-graphApi';
export declare class MigrateYammerMessageV2Live {
    private yammerApiService;
    private graphTokenService;
    private appState;
    SourceTokenName: string;
    TargetTokenName: string;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    GraphApi: GraphApi;
    yammerCommon: YammerCommon;
    vivaApiService: VivaGRaphApi;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    migrateYammerGroupMessages(group: any, networkInfo: any, prgMsg: any, lastMessage?: any, isRerun?: any, migrationResult?: any): Promise<void>;
    missingConvMigration(group: any, networkInfo: any, migrationResult: any, counter: any, actionResult: any, prgMsg: any): Promise<void>;
    migrateConversations(group: any, networkInfo: any, migrationResult: any, counter: any, actionResult: any, prgMsg: any, lastMsg?: any, isRerun?: any): Promise<void>;
    migrateConversationsretry(group: any, networkInfo: any, migrationResult: any, counter: any, actionResult: any, prgMsg: any, lastMsg?: any, isRerun?: boolean): Promise<void>;
    private dedupeMessages;
    /** Newest-first page: lastMsg = 20th (oldest). fallbackIds = 19th, 18th, 17th. */
    private getOlderPagingCursors;
    private getNextUnusedCursor;
    processReplyThread(parentMsgId: any, group: any, networkInfo: any, migrationResult: any, prgMsg: any, counter?: any): Promise<void>;
    replyActionResult(networkInfo: any, group: any): Promise<void>;
    replyAction(group: any, networkInfo: any): Promise<any>;
    migrateConversationAndReplies(messages: any, networkInfo: any, group: any, migrationResult: any, prgMsg: any, counter?: {
        processed: number;
        fetched: number;
        replyprocessed: number;
        replyfetched: number;
    }): Promise<void>;
    checkSourcePostedMessage(group: any, messageId: any, networkInfo: any): Promise<any>;
    msgaddedInDB(networkInfo: any, group: any, msg: any): Promise<void>;
    getMigrateGroupMessageData(networkInfo: any, groupSetting: any): Promise<any[]>;
    migrateMessageVersions(networkInfo: NetworkInfo, groupSetting: any, migrationResult: any, prgMsg: any, lastMsgCreated?: any): Promise<void>;
    /**
     * Extracts heading/bold text from Yammer's `body.rich` HTML.
     * Used to detect which lines in `body.parsed` were formatted as headings
     * in the source Yammer message (since body.parsed is plain text and
     * loses all rich formatting).
     *
     * Detects:
     *   • <h1>–<h6> tags (article headings)
     *   • Full-paragraph bold: <p><b>text</b></p> or <p><strong>text</strong></p>
     *   • Bold between <br> boundaries (Yammer articles often use <b>text</b>
     *     separated by <br> tags without <p> wrappers)
     *   • <div><b>text</b></div> wrappers
     */
    private extractHeadingsFromRich;
    convertToHtml(body: string, isArticle?: boolean, headingTexts?: Set<string>): {
        html: string;
        inlineImageContentIds: string[];
    };
    /**
     * Parses Yammer `body.parsed` into Graph-API-compatible HTML.
     * Handles: line breaks, horizontal rules, bullet/numbered lists,
     * section headings (article only), URL linkification,
     * and inline images → placeholders (resolved later via attachment pipeline).
     */
    private convertParsedBodyToHtml;
    /**
     * Converts URLs in text to `<a href="">` tags.
     * Handles Yammer double-URL pattern `displayUrl<hrefUrl>` and bare URLs.
     */
    private linkifyUrls;
    removeUrlsAndExtractLinks(input: string): {
        text: string;
        links: string[];
    };
    migrateMessage(networkInfo: any, filteredMsg: any, SourceTokenName: any, groupSetting: any, migrationResult: any, msg: any, warningMessage?: boolean, retryHandled?: boolean): Promise<void>;
    migratemessageVersion(networkInfo: NetworkInfo, groupSetting: YammerGroupSetting, messageVersion: any, TopicsForThreads?: any, migrationResult?: any, lastMigratedTime?: any, warningMessage?: boolean): Promise<any>;
    updateBookMark(result: any, networkInfo: any, usertoken: any): Promise<any>;
    /**
     * Resolves attachments specifically for article-type conversations.
     *
     * Article messages require inline images to use the Graph upload session flow:
     *   createUploadSession → PUT file → completeUploadSession
     * The `id` returned by completeUploadSession is used as `contentId` with
     * contentType "imageFile", which positions images inline in the article body
     * via <attachment id="N"> tags.
     *
     * Non-image file attachments in articles still use the existing attachLinks flow
     * (contentType "file") so they appear as file links at the end of the article.
     *
     * This function is called ONLY for article-type messages. All other message types
     * continue to use resolveMessageAttachments (unchanged).
     *
     * API reference:
     *   POST /communities/{id}/createUploadSession  → { id (sessionId), uploadUrl }
     *   PUT  uploadUrl                              → { id (fileId) }
     *   POST /communities/{id}/completeUploadSession → { id (contentId for attachment) }
     */
    resolveArticleAttachments(attachments: any[], NetworkInfo: NetworkInfo, migrationResult: any, target_senderId: string, SourceGroupId: string, targetCommunityId: string): Promise<{
        og_urls: any[];
        uploadedFiles: any[];
        attachments: any[];
        messageValueGotFromApi: any;
        filesFailed: any[];
        filesSourceUrl: any[];
        imageIdMap: {
            [sourceAttId: string]: string;
        };
    }>;
    resolveMessageAttachments(attachments: any, NetworkInfo: NetworkInfo, migrationResult: any, target_senderId: any, SourceGroupId?: any, sourceFileDetails?: any): Promise<{
        og_urls: any[];
        uploadedFiles: any[];
        attachments: any[];
        messageValueGotFromApi: any;
        filesFailed: any[];
        filesSourceUrl: any[];
    }>;
    resolveTags(messageBody: any, network_Id: any, migrationResult: any): Promise<string[]>;
    atMentionUserIDs(message: any, messageValueGotFromApi: any, networkInfo: NetworkInfo, migrationResult: YammerJobSettings, mentionUserId?: string[]): Promise<Record<string, {
        id: string;
        name: string;
    }>>;
    removeAtMentionedUserIDsFromBody(userIds: Record<string, {
        name: string;
    }>, body: any, message: any): Promise<string>;
    private escapeRegExp;
    postMessageAsQuestion(group_id: any, message: any, created_at: any, created_by: any, TopicsForThisThread: any, uploadedFiles: any, replied_to_id: any, mentionedUserIds: any, og_gif_urls: any, networkInfo: any, usertoken: any): Promise<any>;
    postMessageAsPoll(group_id: any, body: any, created_at: any, created_by: any, TopicsForThisThread: any, options: any, mentionedUserIds: any, networkInfo: any, usertoken: any): Promise<any>;
    postMessageAsPraise(group_id: any, body: any, created_at: any, created_by: any, TopicsForThisThread: any, praised_user_ids: any, icon: any, uploadedFiles: any, replied_to_id: any, og_gif_urls: any, networkInfo: any, usertoken: any): Promise<any>;
    postMessageAsAnnouncement(group_id: any, body: any, created_at: any, created_by: any, TopicsForThisThread: any, title: any, uploadedFiles: any, replied_to_id: any, mentionedUserIds: any, og_gif_urls: any, networkInfo: any, usertoken: any): Promise<any>;
    resolvePollOptions(message: any, body: any, TopicsForThisThread: any, resolvedAttachments: any, group_id: any, isExternalUser: any, networkInfo: any, migrationResult: any, usertoken: any, mentionedUserId?: any): Promise<any>;
    resolvePraise(message: any, reply_to_id: any, body: any, TopicsForThisThread: any, resolvedAttachments: any, group_id: any, isExternalUser: any, networkInfo: NetworkInfo, migrationResult: YammerJobSettings, usertoken: any, messageMapping?: any): Promise<any>;
    postMessage(group_id: any, body: any, created_at: any, created_by: any, TopicsForThisThread: any, uploadedFiles: any, replied_to_id: any, mentionedUserIds: any, og_gif_urls: any, networkInfo: any, userToken: any): Promise<any>;
    getSourceFileDetails(SourceTokenName: any, networkInfo: any, attachmentId: any, SourceGroupId: any, migrationResult: any): Promise<void>;
    GetExternalUserByUserId(userId: any, networkInfo: NetworkInfo): Promise<any>;
    getTargetNwUser(userId: any, networkInfo: NetworkInfo, migrationResult: any, userMail: any): Promise<any>;
    resolveFilesSelectedFromSharepoint(attachment: any): Promise<any>;
    getSiteRootUrl(): Promise<void>;
    commonServerRelativeUrl(spUrl: any, type?: string): Promise<any>;
    migrateMessageLikes(networkInfo: any, groupSetting: any, filteredMsg: any, migrationResult: any, msg: any, msgRslt?: any): Promise<void>;
    fetchYammerReplyMessage(group: any, networkInfo: any, response: any, prgMsg: any, migrationResult?: any, isRetry?: any, lastMessageId?: any): Promise<void>;
    updateClosedConversations(groupSetting: any, migrationResult: any, prgMsg: any, parentMessage: any, lastMsgCreated?: any): Promise<void>;
}
