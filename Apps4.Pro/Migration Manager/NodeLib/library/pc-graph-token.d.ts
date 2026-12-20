import { TokenInfo, AdalConfig } from "./models/model";
import { AppState } from "./appstate";
export declare class PCMigrationToken {
    private appState;
    sourceTntTokenInfo: TokenInfo;
    targetTntTokenInfo: TokenInfo;
    constructor(appState: AppState);
    getTokenInfoFromDB(userUpn: any, tokenName: any): Promise<void>;
    setTokenInfo(tokenInfo: TokenInfo, tokenName: any): Promise<void>;
    GetTokenFromRefreshCode(adalConfig: AdalConfig, refreshToken: string): Promise<any>;
    saveTokenInfoToDB(tokenInfo: any, type: any): Promise<void>;
}
