import { MigratorService } from "../migrator-service";
import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { FilesTabService } from "../migration/migrate-files-service";
import { MigrateCommonUtil } from "../migration/migrate-common";
import { RequestApi } from "../request-api";
import { SQLDBManager } from "../database-manager";
export declare class ReMigrateFiles {
    private migrationGraphApi;
    private appState;
    private requestapi;
    migratefileService: FilesTabService;
    mCommonUtil: MigrateCommonUtil;
    migrationService: MigratorService;
    SQLDBManager: SQLDBManager;
    private SourceTokenName;
    private TargetTokenName;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    constructor(migrationGraphApi: GraphApi, appState: AppState, requestapi: RequestApi);
    reStartFilesTab(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any): Promise<void>;
    reStartClassMaterials(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any): Promise<void>;
    retryFilesTab(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    retryClassMaterials(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    reRunFiles(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, jobSetting: any, isReRun?: boolean): Promise<void>;
    reRunMigrateClassMaterials(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, jobSetting: any, isReRun?: boolean): Promise<void>;
    updateStatus(progressMsg: any, results: any): Promise<void>;
}
