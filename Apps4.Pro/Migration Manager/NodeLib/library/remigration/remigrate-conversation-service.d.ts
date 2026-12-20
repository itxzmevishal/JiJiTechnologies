import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { MigrateCommonUtil } from "../migration/migrate-common";
import { RequestApi } from "../request-api";
export declare class ReMigrateConversation {
    private migrationGraphApi;
    private appState;
    private requestapi;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    private SourceTokenName;
    private TargetTokenName;
    private SourceOneNoteTokenName;
    private TargetOneNoteTokenName;
    private SQLDBManager;
    mCommonUtil: MigrateCommonUtil;
    actionMsg: string;
    constructor(migrationGraphApi: GraphApi, appState: AppState, requestapi: RequestApi);
    retryConversations(teamSetting: any, actionResult: any, actionMsg: any): Promise<void>;
    reStartConversations(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg?: string, isReRun?: boolean): Promise<void>;
    reRunConversations(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg: string, jobSetting: any, isReRun?: boolean): Promise<void>;
    updateStatus(message: any, status?: string, result?: any): Promise<void>;
}
