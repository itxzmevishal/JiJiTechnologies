import { AppState } from "./appstate";
import { SQLDBManager } from "./database-manager";
import { GraphApi } from "./graph-api";
import { MigratorService } from "./migrator-service";
import { TMSettings } from "./tm.settings";
export declare class TaskService {
    private appstate;
    private graphApi;
    private migratorservice;
    appState: AppState;
    tmSettings: TMSettings;
    graphapi: GraphApi;
    migratorService: MigratorService;
    dbmanager: SQLDBManager;
    constructor(appstate: AppState, graphApi: GraphApi, migratorservice: MigratorService);
    migrateTask(data: any): Promise<any>;
    reMigrateTask(data: any, nodeService: any): Promise<any>;
    setTaskStatusCode(taskSetting: any): any;
    presetValues4MultipleInstance(data: any, isActionTask?: any): Promise<void>;
    _presetValues4MultipleInstance(data: any): Promise<void>;
    private migrationlicenseCheck;
    getLicensesInfo(data: any): Promise<{
        UserAccount: string;
        ManageLicenseLink: string;
        LicenseMessage: string;
        TM_IsTenantTrial: boolean;
        IsLicensed: boolean;
        TM_IsLicensed: boolean;
        TM_IsTrialLicense: boolean;
        MaxNoOfTeams: number;
        MigratedTeamsData: any[];
        TM_SubscriptionToken: string;
        MaxNoOfUsers: number;
        MigratedUsersData: any[];
        PM_IsLicensed: boolean;
        PM_IsTrialLicense: boolean;
        MaxNoOfPlans: number;
        MigratedPlansData: {
            Count: number;
            Ids: any[];
        };
        MigratedStreamData: {
            Size: number;
        };
        MigratedOneDriveData: {
            Size: number;
        };
        PM_SubscriptionToken: string;
        OM_IsLicensed: boolean;
        CM_IsLicensed: boolean;
        SM_IsLicensed: boolean;
        YammerMig_IsLicensed: boolean;
        MaxNoOfChatUsers: number;
        MigratedChatUsersData: any[];
        MaxStreamSize: number;
        MaxNoOfYammerNetworks: number;
        MaxNoOfYammerGroups: number;
        MigratedYammerNetworksData: {
            Count: number;
            Ids: any[];
        };
        MigratedYammerGroupsData: {
            Count: number;
            Ids: any[];
        };
        IsTrial: boolean;
        MigratedSharePointData: {
            Count: number;
            Ids: any[];
        };
        MaxNoOfSites: number;
    }>;
}
