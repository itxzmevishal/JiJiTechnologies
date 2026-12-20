import { KeyedCollection } from "../../utils/KeyedCollection";
import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { StorageSettingsC } from "../../storage-settings";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatFetchMessagesService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    chatCommonService: ChatCommonService;
    storageSettingC: StorageSettingsC;
    FetchingMsgsLength: number;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    GetAllUserMessages1(privatechatsettings: any, isReRun?: any, JobCreatedTime?: any, AlreadyReadChats?: any[]): Promise<void>;
    static getUserChatsInfoFromMessagesDB(dbName: any, tableName: any, startDateStr: any, endDateStr: any): Promise<any[]>;
    getMigratedCountFromOnlineChatMessageSettings(sourcechats: any, isRerun: any): Promise<any[]>;
    getUserChats(ps: any, sourceUserChats: KeyedCollection<any>, actionMsg: any): Promise<void>;
    addChatMessageSettingsData(ps: any, sourcechats: KeyedCollection<any>, isRerun: any): Promise<void>;
    postBatchCall(values: any, listName: any, columns: any, indexColumns: any, tokenName: any, requestId?: any): Promise<any[]>;
    updateBatchCall(values: any, listName: any, columns: any, indexColumns: any, tokenName: any, requestId?: any): Promise<any[]>;
    getOnlineChatMessageSettings(sourcechats: KeyedCollection<any>, isRerun: any): Promise<void>;
    getBatchCall(sourceChats: any, listName: any, columns: any, indexColumns: any, tokenName: any, requestId?: any): Promise<any[]>;
    getMigratedChatInfoFromDB_Online(sourceChatId: any): Promise<{
        id: any;
        TaskId: any;
        appInstanceName?: undefined;
        TaskName?: undefined;
    } | {
        id: any;
        appInstanceName: any;
        TaskName: any;
        TaskId?: undefined;
    }>;
    private resolveChatsMessagesByGraphApiBatch;
    getAllChats(upn: any, tokenName: any): Promise<any[]>;
    GetChatsMessages(ps: any, sourceUserChats: any, azureInfo?: any, _isReRun?: boolean, JobCreatedTime?: any, actionMsg?: string): Promise<void>;
    _getOnlineChatMessageSettings(sourcechats: any, isRerun: any): Promise<any[]>;
    GetChatMessagesandSaveToDB(sourceChat: any, lastRerunFtechTime?: any, accessToken?: any): Promise<void>;
}
