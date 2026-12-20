export interface DeviceLogin {
    user_code: string;
    device_code: string;
    verification_url: string;
    expires_in: number;
    interval: number;
    message: string;
}
export declare class AzureLoginError extends Error {
    _reason: any;
    constructor(message: string, _reason: any);
}
export interface TokenResponse {
    token_type: string;
    expires_in: number;
    expires_on: number;
    resource: string;
    access_token: string;
    refresh_token: string;
    id_token: string;
    not_before: string;
    isUserIdDisplayable: boolean;
    familyName: string;
    givenName: string;
}
export interface AdalConfig {
    tenantId: string;
    clientId: string;
    redirectUri: string;
    authorityHostUrl: string;
    resource: string;
    tokenName: string;
    scope: string;
    appName: string;
}
export declare class CommonAdalConfig implements AdalConfig {
    tenantId: string;
    clientId: string;
    redirectUri: string;
    authorityHostUrl: string;
    resource: string;
    tokenName: string;
    scope: string;
    appName: string;
}
