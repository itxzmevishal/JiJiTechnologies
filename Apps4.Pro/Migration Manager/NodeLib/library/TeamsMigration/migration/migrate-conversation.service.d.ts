import { SQLDBManager } from '../../database-manager';
import { GraphApi } from '../../graph-api';
import { TMSettings } from '../../tm.settings';
import { ConversationUtil } from './conversationUtil';
import { KeyedCollection } from "../../utils/KeyedCollection";
import { AppState } from '../../appstate';
export declare class MigrateConversation {
    private migrationGraphApi;
    private appState;
    data: any;
    folderId: any;
    htmlContent: string;
    inlineImageName: number;
    codeSnippetName: number;
    isExport: boolean;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    private TargetPCTokenName;
    private SourceTokenName;
    private TargetTokenName;
    private o365Users;
    tmSettings: TMSettings;
    static actionMsg: string;
    statuscode: any[];
    targetChannelFiles: any[];
    DateFormat: any;
    TimeFormat: any;
    tenant: string;
    tabInfo: KeyedCollection<any[]>;
    hostedContents: any[];
    attachments: any[];
    isLargeMsg: boolean;
    targetFolderPath: string;
    srcFileNotFound: any[];
    deletedMessage: number;
    colors: {
        periwinkleBlue: {
            bg: string;
            color: string;
        };
        lavender: {
            bg: string;
            color: string;
        };
        rose: {
            bg: string;
            color: string;
        };
        orangeSherbet: {
            bg: string;
            color: string;
        };
        flaxYellow: {
            bg: string;
            color: string;
        };
        teal: {
            bg: string;
            color: string;
        };
        navyBlue: {
            bg: string;
            color: string;
        };
        indigo: {
            bg: string;
            color: string;
        };
        mulberryRed: {
            bg: string;
            color: string;
        };
        fireOrange: {
            bg: string;
            color: string;
        };
        rawUmber: {
            bg: string;
            color: string;
        };
        oceanGreen: {
            bg: string;
            color: string;
        };
    };
    SQLDBManager: SQLDBManager;
    ConversationUtil: ConversationUtil;
    constructor(migrationGraphApi: GraphApi, appState: AppState);
    migrateChannelConversation(teamDetail: any, actionType?: any): Promise<boolean>;
    migrateConversationAsHtml(cs: any, actionType?: any): Promise<boolean>;
    msgReactions(msg: any): Promise<{}>;
    resolveMessages(msg: any, actionMsg: any, replies: any, result: any): Promise<string>;
    getReplies(replies: any, content: any, actionMsg: any, result: any): Promise<string>;
    resolveReplyMessages(reply: any, actionReply: any): Promise<any>;
    resolveAttachments(attachments: any, content: any, actionMsg: any, result: any, webUrl: any): Promise<any>;
    getTargetChannelFiles(): Promise<void>;
    getInlineImages(content: any, actionMsg: any): Promise<any>;
    getBase64FromBlob(response: any): Promise<any>;
    uploadHtmlFile(content: any): Promise<any>;
    sendMessage(Obj: any): Promise<any>;
    private _sleep;
    migrateConversationAsMessage(cs: any, actionType?: any): Promise<boolean>;
    migrateMessage(msg: any, actionMsg: any, _lastModifiedDateTime: any, action?: string, oldResult?: any, logcondition?: boolean): Promise<void>;
    uploadAsHtmlFile(): Promise<any>;
    resolveMessage(msg: any, actionMsg: any, replies: any, result: any): Promise<string>;
    resolveMessageContent(msg: any, actionMsg: any, result: any): Promise<string>;
    resolveReplyMessage(reply: any, actionReply: any): Promise<any>;
    resolveAttachmentItems(attachments: any, content: any, actionMsg: any, result: any, webUrl: any, msgId: any): Promise<any>;
    setupNodeAdaptiveCards(): void;
    getInlineImage(content: any, actionMsg: any): Promise<any>;
    uploadContents(response: any, fileName: any, filePath?: any): Promise<any>;
    private parseAsReadableDate;
    private parseRecurrenceAsReadableDate;
    GetUserName(userId: any): Promise<any>;
    updateStatus(message: any, result: any): Promise<void>;
    updateDataInDB(tableName: any, values: any, action?: string): Promise<void>;
    updateMessageDataInDB(tableName: any, values: any, action?: string): Promise<void>;
    formHTML(bodyContent: any, action: any): Promise<string>;
    formHTMLforMessage(bodyContent: any): any;
    downloadAndUploadImage(filePath: any, fileName: any, id: any, actionMsg: any, UseThisSrcDriveId?: any, UserThisTargetDriveId?: any): Promise<any>;
    getTenant(html?: any): any;
    resolveAnnouncements(attachments: any, content: any, actionMsg: any, result: any): Promise<any>;
    resolveAnnouncement(attach: any, content: any, actionMsg: any, result: any): Promise<any>;
    getDeepLink(content: any, actionMsg: any): Promise<any>;
    getAttachmentFile(membershipType: any, teamId: any, filesFolder: any, filePath: any, tokenName: any): Promise<any>;
}
