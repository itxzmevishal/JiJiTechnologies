import { SQLDBManager } from '../../database-manager';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { YammerApi } from '../yammer-api';
import { NetworkInfo, YammerGroupSetting, YammerJobSettings } from '../yammer-util';
import { AppState } from '../../appstate';
import { YammerCommon } from '../yammer-common';
import { GraphApi } from '../../graph-api';
export declare class ImportYammer {
    private yammerApiService;
    private graphTokenService;
    private appState;
    SourceTokenName: string;
    TargetTokenName: string;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    graphApi: GraphApi;
    yammerCommon: YammerCommon;
    endDate: string;
    startDate: string;
    retryCount: number;
    ymrJobPath: any;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    private getMessageVersionSortTime;
    private getCanonicalMessageId;
    private getMessageSignatureKey;
    private dedupeMessageVersionsById;
    migrateYammerNetworks(data: any): Promise<void>;
    migrateNetworkUsers(migrationResult: any, networkInfo: any, actionMsg: any): Promise<void>;
    migrateNetworkUser(networkInfo: NetworkInfo, user: any, migrationResult: any): Promise<void>;
    migrateNetworkData(networkInfo: NetworkInfo, groupSetting: any, migrationResult: YammerJobSettings, actionMsg: any, action?: any, stDate?: any, rerunDate?: any): Promise<void>;
    exportBasedonUnit(startDate: any, exportTime: any, migrationResult: any, networkInfo: NetworkInfo, actionMsg: any, Type?: string): Promise<{
        extractedPath: any;
        enddate: any;
    }>;
    migrateFiles(networkInfo: NetworkInfo, groupSettings: any, migrationResult: any, actionMsg?: any): Promise<void>;
    migrateMessageversions(networkInfo: NetworkInfo, migrationResult: YammerJobSettings, groupSettings: YammerGroupSetting[], lastMigratedTime?: any, actionMsg?: any): Promise<void>;
    convertToHtml(body: string, isArticle?: boolean, headingTexts?: Set<string>, isImport?: boolean): {
        html: string;
        inlineImageContentIds: string[];
    };
    private convertParsedBodyToHtml;
    private linkifyUrls;
    removeUrlsAndExtractLinks(input: string): {
        text: string;
        links: string[];
    };
    exportUserData(networkInfo: NetworkInfo, migrationResult: any, userMapping: any, jobid: any, actionMsg: any): Promise<any>;
}
