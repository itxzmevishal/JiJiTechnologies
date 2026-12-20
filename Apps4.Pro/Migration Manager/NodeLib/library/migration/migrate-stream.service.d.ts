import { GraphApi } from '../graph-api';
import { AppState, DBManager } from '..';
import { migratedVideosObj, StorageSettings } from '../models/model';
import { TMSettings } from '../tm.settings';
import { SQLDBManager } from '../database-manager';
export declare class MigrateStream {
    private graphApi;
    private appState;
    SourceTokenName: string;
    TargetTokenName: string;
    actionMsg: string;
    private videoCount;
    isSameSrcTrgtAccount: boolean;
    dbManager: DBManager;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    constructor(graphApi: GraphApi, appState: AppState);
    getStmCompanyChnls(data: any): Promise<any[]>;
    getAppDataStreamGroups(data: any): Promise<{
        Result: any[];
        Status: string;
    }>;
    getVideosContainGroupsOnly(data: any): Promise<{
        Result: any[];
        Status: string;
    }>;
    getVideosContainGroupsOnly1(data: any, isFullSync?: any): Promise<void>;
    getStreamChannels(data: any): Promise<{
        Result: any[];
        Status: string;
    }>;
    getStreamChannels1(data: any, isFullSync: any): Promise<void>;
    getGroupStreamChannels(data: any): Promise<{
        Result: any[];
        Status: string;
    }>;
    getStreamGroup(settings: any, jobSetting: any): Promise<void>;
    streamChannelsandVideos(settings: any, chnl: any, jobSetting: any, i: any, streamGroup?: any): Promise<void>;
    migrateVideos(settings: any, chnl: any, targetChannel: any, jobSetting: any, videos?: any): Promise<void>;
    private createStreamChannel;
    UpdateChannelThumbnails(targetChannel: any, chnl: any, jobSetting: any): Promise<void>;
    getandUploadVideo(sourceVideo: any, chnlStngs: any, jobSetting: any, targetChannel: any, settings: any, actionMsg: any): Promise<any>;
    getVideoThumbnailsandUpdate(sourceVideo: any, targetVideo: any, chnlStngs: any, jobSetting: any, actionMsg: any): Promise<void>;
    getandSetLinks(sourceVideo: any, targetVideo: any, newChannel: any, gs: any, chnlStngs: any, jobSetting: any, actionMsg: any): Promise<void>;
    getandPostComments(sourceVideo: any, targetVideo: any, chnlStngs: any, jobSetting: any, actionMsg: any): Promise<void>;
    private getandUpdateThumbnails;
    getandUpdateTextTracks(sourceVideo: any, targetVideo: any, chnlStngs: any, jobSetting: any, actionMsg: any): Promise<void>;
    private parseAsReadableDate;
    private updateStatus;
    private resolveRoleAssignments;
    resolveMigratedVideoPermissions(sourceVideo: any, targetVideo: any, targetChannel: any, chnl: any, jobSetting: any, streamSetting: any, actionMsg: any, videoStatus?: any): Promise<void>;
    uploadVideo(sourceVideo: any, targetChannel: any, settings: any, chnl: any, jobSetting: any, migratedVideos: any, actionMsg: any, response?: any): Promise<void>;
    private uploadVideoStreamContent;
    private uploadVideoContent;
    private getVideoStatus;
    getStreamUsageDetails(): Promise<any>;
    CopyUserStreamVideostoGroups(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    createStreamChannelReTry(setting: any, failedChannels: any, jobSetting: any): Promise<void>;
    UpdateChannelThumbnailReTry(setting: any, failedChannelThumbnail: any, jobSetting: any, oldResult: any): Promise<void>;
    retryVideoMigration(setting: any, failedStreamVideos: any, jobSetting: any): Promise<void>;
    isVideoMigrationRunningState(videoObjData: migratedVideosObj): Promise<{
        isVideoAvailableInSettings: boolean;
        availableVideoInSett: any;
    }>;
    isVideoAvblinSettings(sourceVideoId: string, storageInfo: StorageSettings): Promise<{
        video: any;
        retVal: boolean;
    }>;
    updateVideosToStorageSetting(videoInfo: any, storageInfo: any): Promise<void>;
    private updateVideosToLocalnStorageSetting;
    deleteStreamVideosFolder(folderPath?: any): Promise<void>;
    updateDatainDB(tableName: string, values: any, action?: string, dbPath?: any): Promise<void>;
}
