import { SQLDBManager } from "../../database-manager";
import { GraphApi } from "../../graph-api";
import { MigratorService } from "../../migrator-service";
import { FilesTabService } from "../migration/migrate-files-service";
import { MigrateCommonUtil } from "../../migration/migrate-common";
import { RequestApi } from "../../request-api";
import { AppState } from "../../appstate";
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
    reStartClassMaterials(teamSetting: any, IncludeFiles: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any): Promise<void>;
    retryFilesTab(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    reMigrateMoveFiles(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    retryClassMaterials(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    reRunFiles(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, jobSetting: any, isReRun?: boolean): Promise<void>;
    reRunMigrateClassMaterials(teamSetting: any, IncludeFiles: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, jobSetting: any, isReRun?: boolean): Promise<void>;
}
