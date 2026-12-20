import { AppMappingSettings } from "./models/model";
import { GraphApi } from "./graph-api";
export declare class ApplicationMapping {
    constructor();
    static GetUserMapping(userId?: any, userMail?: any, isReturnObj?: boolean): Promise<any>;
    static GetUserMappingWithProxy(userId?: any, userMail?: any, isReturnObj?: boolean): Promise<any>;
    static GetNotRequiredUserMapping(userId?: any, userMail?: any, displayName?: any, isReturnObj?: boolean): Promise<any>;
    static getAllUsersMapping(): Promise<any[]>;
    static getAllNotRequiredUsersMapping(): Promise<any[]>;
    static getAllRequiredGroupsMapping(): Promise<any[]>;
    static getAllApplicationGroupsMapping(): Promise<any[]>;
    static saveAppMappedInfo(datas: any, tableName: any): Promise<any>;
    static getAppMappedInfo(tableName: any): Promise<any[]>;
    static importApplicationUsersMappingCSV(actionData: any, appMappingSettings: AppMappingSettings, graphApi: GraphApi): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Failure: number;
        };
        mappedUsers: any;
    }>;
    static updateApplicationUsersMappingCSV(actionData: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Failure: number;
        };
        mappedUsers: any;
    }>;
    static getUserInfoFromDB(appMappingSettings: AppMappingSettings, userId: any, tableName: any, columns: any, dbName?: any): Promise<any>;
    static clearAppMapping(tableName: any): Promise<{
        Status: string;
        Result: unknown;
    }>;
    static getUserDetailsFromAPI(user: any, tokenName: any, appMappingSettings: AppMappingSettings, graphApi: GraphApi, i: any, actionData: any, response: any): Promise<{
        UserId: any;
        UserName: any;
        UserPrincipalName: any;
        UserType: any;
        ProxyAddresses: string;
        Mail: any;
    }>;
    static searchUsersbyProxyAddressOrMail(keyword: any, tokenName: any, graphApi: GraphApi): Promise<any>;
}
