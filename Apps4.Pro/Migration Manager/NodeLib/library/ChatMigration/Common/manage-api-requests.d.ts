export declare class ManageAPIRequests {
    static ApiRequestWithThrottleHandling(apiUrl: string, reqType: string, data: any, _headers: any, fun_name: any): Promise<any>;
    static getRequest(apiUrl: string, _headers: any, data: any, fun_name?: any): Promise<any>;
    static postRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<any>;
    static patchRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    static putRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    static deleteRequest(apiUrl: string, _headers: any, fun_name: any): Promise<unknown>;
    static getRetryAfterHeaderValue(error: any): any;
    private static handleError;
}
