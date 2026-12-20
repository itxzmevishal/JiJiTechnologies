import { AppState } from '../../appstate';
import { GraphApi } from "../../graph-api";
import { TMSettings } from "../../tm.settings";
export declare class MigrateWhiteBoardTab {
    private migrationGraphApi;
    private appState;
    actionMsg: string;
    jobCreateTime: any;
    dbPath: string;
    SourceOneDriveToken: string;
    TargetOneDriveToken: string;
    tmSettings: TMSettings;
    constructor(migrationGraphApi: GraphApi, appState: AppState);
    migrateWhiteBoardandAddTab(allTabs: any, ts: any, srcChannel: any, newChannel: any, actionMsg: any): Promise<void>;
    migrateWhiteBoard(whiteboard: any, ts: any, srcChannel: any, newChannel: any, actionMsg: any): Promise<void>;
    migrateWhiteBoardWithTab(whiteboard: any, response: any, newChannel: any, actionMsg: any): Promise<void>;
    remigrateWhiteBoardTab(ts: any, actionResult: any, actionMsg: any): Promise<void>;
    getSourceAndTargetUser(): Promise<{
        SourceUserId: string;
        SourceUserMail: string;
        TargetUserId: string;
        TargetUserMail: string;
    }>;
    addWhiteBoardTabInChannel(whiteboard: any, td: any, newChannel: any, obj: any, actionMsg: any): Promise<any>;
    addTabPermission(response: any, newChannel: any, obj: any, actionMsg: any): Promise<void>;
    private isFileModified;
    updateDataInDB(tableName: any, values: any, action?: any): Promise<void>;
    sendMessage(Obj: any, team: any, channel: any): Promise<any>;
    reStarteWhiteBoardTab(teamSetting: any, channelActionRst: any, srcChannel: any, trgtChannel: any, actionMsg?: string): Promise<void>;
    rerunWhiteboardTab(teamSetting: any, srcChannel: any, newChannel: any, allTabs: any, actionMsg?: string): Promise<void>;
}
