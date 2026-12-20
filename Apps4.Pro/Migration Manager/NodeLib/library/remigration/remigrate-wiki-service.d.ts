import { AppState } from "..";
import { GraphApi } from "../graph-api";
import { TMSettings } from "../tm.settings";
import { SQLDBManager } from "../database-manager";
export declare class RemigrateWiki {
    private graphApi;
    private appState;
    private TargetUserInfo;
    actionMsg: string;
    private SourceTokenName;
    private TargetTokenName;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    reMigrationResult: any;
    private ChannelTabs;
    private ChannelsInfo;
    tmSettings: TMSettings;
    SQLDBManager: SQLDBManager;
    constructor(graphApi: GraphApi, appState: AppState);
    reStartWikiTab(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, reMigrationResult: any): Promise<void>;
    private isModified;
    getAllTabs(teamId: any, channelId: any, tokenName: any): Promise<any[]>;
    retryWikiTab(teamSetting: any, actionResult: any, actionMsg: any, reMigrationResult: any): Promise<void>;
    getChannelInfo(teamId: any, channelId: any, tokenName: any): Promise<any>;
    getTeamsChannels(teamId: any, tokenName: any): Promise<any[]>;
    reRunWikiTab(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: any, reMigrationResult: any, isReRun?: boolean): Promise<void>;
    updateStatus(status: any, message: any, result: any): Promise<void>;
}
