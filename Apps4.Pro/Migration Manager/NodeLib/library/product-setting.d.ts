import { AppState } from './appstate';
export declare class ProductSetting {
    private appState;
    constructor(appState: AppState);
    ValidateLicense(userAccount: string, componentName: any): Promise<any>;
    getManageLicLink(userAccount: any): Promise<string>;
    getMigratedData(SubscriptionToken: any): Promise<{
        MigratedTeamsData: {
            Count: number;
            Ids: any[];
        };
        MigratedUsersData: {
            Count: number;
            Ids: any[];
        };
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
        MigratedChatUsersData: {
            Count: number;
            UsersInfo: any[];
        };
        MigratedYammerNetworksData: {
            Count: number;
            Ids: any[];
        };
        MigratedYammerGroupsData: {
            Count: number;
            Ids: any[];
        };
        MigratedSharePointData: {
            Count: number;
            Ids: any[];
        };
    }>;
    getMigratedTeamsId(SubscriptionToken: any): Promise<any[]>;
    getMigratedPlanData(SubscriptionToken: any): Promise<{
        TotalCount: number;
    }>;
    RegisterLicense(data: any): Promise<any>;
    saveSubscriptionData(data: any, token: any): Promise<any>;
    getSubscriptionData(token: any): Promise<any>;
    GetApps4ProUserCode(mailId: any): Promise<any>;
}
