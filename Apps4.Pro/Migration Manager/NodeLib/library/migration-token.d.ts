import { TokenInfo, AdalConfig } from "./models/model";
import { AppState } from "./appstate";
export declare class MigrationToken {
    private appState;
    sourceTntTokenInfo: TokenInfo;
    targetTntTokenInfo: TokenInfo;
    constructor(appState: AppState);
    getTokenInfoFromDB(userUpn: any, tokenName: any): Promise<void>;
    DecryptTokenInfo(tokenInfo: any, tokenName: any): Promise<void>;
    setTokenInfo(tokenInfo: TokenInfo, tokenName: any): Promise<void>;
    getDeviceCodeOnWindows(adalConfig: any): Promise<any>;
    getDeviceCode(adalConfig: any, windowRef?: any): Promise<any>;
    GetTokenFromAuthCode(device_code: string, adalConfig: any, type?: string): Promise<any>;
    GetTokenFromRefreshCode(refreshToken: string, adalConfig: any, type: any): Promise<any>;
    GetTokenFromPassword(adalConfig: AdalConfig, userName: any, password: any): Promise<any>;
    GetSkypeToken(tokenInfo: any, type: any): Promise<any>;
    GetSiteToken(domainName: any, tokenInfo: TokenInfo, adalConfig: any, type: any): Promise<any>;
    GetTeamToken(tokenInfo: TokenInfo, adalConfig: any): Promise<any>;
    saveTokenInfoToDB(tokenInfo: any, type: any, tokenName: any): Promise<void>;
    getVerifiedAzureADUserInfoPrivateChat(tokenName: any): Promise<any>;
}
