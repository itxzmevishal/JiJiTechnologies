import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { MigratorService } from "../migrator-service";
import { RequestApi } from "../request-api";
import { SQLDBManager } from "../database-manager";
export declare class MigrateCommonUtil {
    private migrationGraphApi;
    private appState;
    private requestapi;
    private SourceTokenName;
    private TargetTokenName;
    private SourceOneNoteTokenName;
    private TargetOneNoteTokenName;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    private ChannelsInfo;
    private ChannelTabs;
    SQLDBManager: SQLDBManager;
    migrationService: MigratorService;
    constructor(migrationGraphApi: GraphApi, appState: AppState, requestapi: RequestApi);
    getChannelInfo(teamId: any, channelId: any, tokenName: any): Promise<any>;
    getAllTabs(teamId: any, channelId: any, tokenName: any): Promise<any[]>;
    retryTeamUsers(teamSetting: any, usersMapping: any, jobSetting: any, actionResult: any, tokenName: any, key?: any): Promise<void>;
    restartTeamUsers(teamSetting: any, actionResult: any, jobSetting: any, usersMapping: any, tokenName: any, key?: any): Promise<void>;
    reRunTeamUsers(teamSetting: any, jobSetting: any, usersMapping: any, tokenName: any, key?: any): Promise<void>;
    reRunChannelUsers(teamSetting: any, srcChannel: any, trgtChannel: any, channelSetting: any, migrationType?: any): Promise<void>;
    retryFailedUser(actionRst: any, teamSetting: any, actionMsg: any): Promise<void>;
    updateStatus(progressMsg: any, results: any): Promise<void>;
}
