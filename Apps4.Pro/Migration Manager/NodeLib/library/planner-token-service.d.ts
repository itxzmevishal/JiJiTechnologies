import { AppState } from "./appstate";
export declare class PlannerTokenService {
    private appState;
    private signInIntervalRef;
    token: string;
    hostUrl: string;
    headers: any;
    teamsHeaders: any;
    UserAccount: any;
    userId: string;
    appName: string;
    constructor(appState: AppState);
    signIn(): Promise<void>;
    signInHandling(page: any, browser: any): void;
    getTokenFromPlannerAppCookie(page: any, browser: any): Promise<void>;
    getRequestVerificationTokenThroughPlannerDomain(): Promise<string>;
    GetCurrentUserDetails(): Promise<any>;
    getUser(userId: any): Promise<any>;
    private setPlannerDefaultHeaders;
    private setPlannerTeamsAppHeaders;
    getCurrentUserUPNFromCookies(cookies: chrome.cookies.Cookie[]): Promise<string>;
    getCurrentUserUPNFromApi(): Promise<string>;
    signOut(): void;
    private parseJwt;
    refreshSignIn(port: chrome.runtime.Port): Promise<void>;
    private handleError;
}
