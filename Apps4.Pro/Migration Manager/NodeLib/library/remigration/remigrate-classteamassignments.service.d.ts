import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { MigrateClassTeamAssignments } from "../migration/migrate-classteamassignments.service";
import { MigrateCommonUtil } from "../migration/migrate-common";
import { RequestApi } from "../request-api";
import { TMSettings } from '../tm.settings';
export declare class ReMigrateClassTeamAssignments {
    private graphApi;
    private appState;
    private requestapi;
    SourceAssignTokenName: string;
    TargetAssignTokenName: string;
    SourceGraphToken: string;
    TargetGraphToken: string;
    private SQLDBManager;
    mCommonUtil: MigrateCommonUtil;
    actionMsg: string;
    migClassTeam: MigrateClassTeamAssignments;
    tmSettings: TMSettings;
    constructor(graphApi: GraphApi, appState: AppState, requestapi: RequestApi);
    reStartClassTeam(teamSetting: any, actionMsg: any): Promise<void>;
    RetryClassTeamAssignments(teamSetting: any, actionResult: any, actionMsg: any, reMigrationResult: any): Promise<void>;
    specialRetry(actionResult: any, value: any): Promise<void>;
    rerunClassAssignment(teamSetting: any, actionMsg: any): Promise<void>;
    private _sleep;
}
