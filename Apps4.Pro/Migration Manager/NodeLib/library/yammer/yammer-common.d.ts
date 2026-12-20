import { SQLDBManager } from "../database-manager";
import { TMSettings } from "../tm.settings";
import { AppState } from "..";
import { YammerApi } from './yammer-api';
import { GraphApi } from "../graph-api";
import { NetworkInfo } from "./yammer-util";
import { VivaGRaphApi } from "./viva-graphApi";
export declare class YammerCommon {
    private appState;
    graphApi: GraphApi;
    tmSettings: TMSettings;
    yammerApiService: YammerApi;
    sqlDBManager: SQLDBManager;
    SourceTokenName: string;
    TargetTokenName: string;
    TargetVivaTokenName: string;
    vivaApiService: VivaGRaphApi;
    constructor(appState: AppState, graphApi: GraphApi);
    GetUserIdFromMapping(userId: any, migrationResult: any, userMail: any, networkInfo: any, isGroupMember?: any): Promise<any>;
    GetMapping(jobId: any, sourceId: any, type: any): Promise<any>;
    Mapping(jobId: any, sourceId: any, value: any, type: any): Promise<void>;
    writeData(path: any, json: any): Promise<void>;
    readData(path: any): Promise<unknown>;
    fetchConversationIdsWithAttachments(sourceGroupId: string, SourceNetWorkId: string, jobId: string): Promise<any>;
    yammerResultFailed(jobId: any): Promise<void>;
    updateDatainDB(tableName: any, values: any, isInsert: boolean, indexStr?: any): Promise<void>;
    ExportedDetailsJSON(path: any, dateTime: any, type?: string): Promise<void>;
    ReadExportedDetailsJSON(path: any): Promise<any>;
    DateForExport(networkInfo: NetworkInfo, Type?: string): Promise<{
        startDate: any;
        exportTime: any;
        currentTime: any;
        editDate: boolean;
    }>;
    getFileExistInTrgt(reference: any, srcGroupId: any, trgtGroupId: any, groupSettings: any, trgtTokenkey: any): Promise<{
        targetFileURL: any;
        targetFileId: any;
    }>;
    getFileByName(trgtGroupId: any, searchKey: any, tokenKey: any): Promise<any>;
    private getFilePathFromUrl;
    UpdateStatus(message: string, results: any): Promise<void>;
    getTargetSenderInfo(message: any, migrationResult: any, isMessage?: any): Promise<any>;
    postMessageBasedOnTypeNew(trgt_grpId: any, message: any, mentionuserInfo: any, migrationResult: any, reply_to_mapping?: any, postAlertConversation?: boolean): Promise<{
        postedMsgResult: any;
        senderInfo: any;
        bestReply: boolean;
    }>;
    postReplyAndBestReply(postMsgResult: any, reply_to_id: any, migrationResult: any, message: any, isRetry?: boolean): Promise<void>;
    getUserMappingfromYammerUser(yammeruserId: any, yammerUserMail: any, migrationType: any, IfNotServiceAcc?: any): Promise<any>;
    getSourceUserInfo(userMapping: any): Promise<any>;
    attachLinks(index: any, url: any, ResolvedAttachments: any, target_senderId: any, type?: string): Promise<void>;
}
