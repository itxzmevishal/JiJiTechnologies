import { MigratorService } from "../../migrator-service";
import { YammerApi } from '../yammer-api';
import { GraphTokenService } from '../../graph-token';
import { AppState } from '../../';
import { MigrateCommonUtil } from "../../migration/migrate-common";
import { SQLDBManager } from "../../database-manager";
import { GraphApi } from "../../graph-api";
import { MigrateYammer } from "./migrate-yammer";
import { TMSettings } from "../../tm.settings";
export declare class ReMigrateYammer {
    private yammerApiService;
    private graphTokenService;
    private appState;
    private SourceTokenName;
    private TargetTokenName;
    reMigrationResult: any;
    migrationService: MigratorService;
    mCommonUtil: MigrateCommonUtil;
    migrateYammer: MigrateYammer;
    sqlDBManager: SQLDBManager;
    GraphApi: GraphApi;
    yammerCommon: any;
    tmSettings: TMSettings;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    retryYammer(reMigrationResult: any): Promise<void>;
    reStartYammer(reMigrationResult: any): Promise<void>;
    reRunYammer(reMigrationResult: any): Promise<void>;
    retryNetworkUsers(actionResult: any, networkSetting: any, actionMsg: any): Promise<void>;
    retryGroupUsers(actionResult: any, groupSetting: any, networkSetting: any, actionMsg: any): Promise<void>;
    restartNetworkUsers(remigrationResult: any, networkInfo: any, actionRst: any, actionMsg?: any): Promise<void>;
    restartNetworkGroups(networkInfo: any, GroupSetting: any, migrationResult: any, actionMsg: any, actionRst: any): Promise<void>;
    reMigrateGroup(networkInfo: any, group: any, migrationResult: any, prgMsg: any): Promise<void>;
    restartCompanyGroupUsers(actionRst: any, sourceGrp: any, TragetGrp: any, networkInfo: any, remigrationResult: any, prgMsg: any): Promise<void>;
    restartGroupUsers(actionRst: any, sourceGrp: any, TragetGrp: any, networkInfo: any, remigrationResult: any, prgMsg: any): Promise<void>;
    retryBasedOnUnit(networkInfo: any, startDate: any, exportTime: any, actionMsg: any, IsUsersMappingEdit?: any, action?: any, EndDate?: any): Promise<void>;
    retryCCMessageResult(errorResult: any, networkInfo: any, remigrationResult: any): Promise<void>;
    retryExportData(networkInfo: any, startDate: any, result: any, actionMsg: any, path?: any, enddate?: any, migrationResult?: any, retry?: any): Promise<{
        extractedPath: any;
        enddate: any;
        Status: string;
        result: any;
    } | {
        extractedPath: any;
        enddate: any;
        Status: string;
        result?: undefined;
    }>;
    retryMessageMigration(res: any, networkInfo: any, groupSetting: any, migrationResult: any, actionMsg: any): Promise<void>;
}
