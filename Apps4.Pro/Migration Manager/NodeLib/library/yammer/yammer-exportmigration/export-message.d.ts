import { AppState } from '../../';
import { YammerApi } from '../yammer-api';
import { NetworkInfo, YammerGroupSetting } from '../../yammer/yammer-util';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { SQLDBManager } from '../../database-manager';
import { YammerCommon } from '../yammer-common';
import { GraphApi } from '../../graph-api';
export declare class ExportYammerMessage {
    private yammerApiService;
    private graphTokenService;
    private appState;
    SourceTokenName: string;
    TargetTokenName: string;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    GraphApi: GraphApi;
    yammerCommon: YammerCommon;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    exportSaveUserInfo(networkId: any, userId: any, result?: any): Promise<void>;
    exportmessageVersion(networkInfo: NetworkInfo, groupSetting: YammerGroupSetting, messageVersion: any, TopicsForThreads: any, migrationResult: any, lastMigratedTime?: any): Promise<void>;
    resolvePollOptions(message: any, group_id: any, networkInfo: any): Promise<any>;
    resolvePraise(message: any, reply_to_id: any, group_id: any, networkInfo: NetworkInfo): Promise<any>;
    exportMessageLikes(networkInfo: any, groupSetting: any, filteredMsg: any, migrationResult: any, msg: any, msgRslt?: any): Promise<void>;
    bestReplyMessagesData(networkInfo: NetworkInfo, groupSettings: YammerGroupSetting[], migrationResult: any, actionMsg: any, failedGrps: any): Promise<any[]>;
    getAllBestRepliesData(networkId: string, group: YammerGroupSetting, migrationResult: any, actionMsg: any): Promise<{
        bestReplies: any[];
        threads: any[];
    }>;
}
