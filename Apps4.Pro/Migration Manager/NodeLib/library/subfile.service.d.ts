export declare class SubService {
    constructor();
    runQuery(q: any): Promise<void>;
    sleep(ms: any): Promise<unknown>;
    getHeaders(): {};
    add(a: any, b: any): any;
    creatThread(data: any): Promise<any>;
    getConversations(): Promise<unknown>;
    getConversations1(id: any): Promise<unknown>;
    postMessage(convId: any, data: any): any;
    getDeviceCode(adalConfig: any): any;
    GetTokenFromAuthCode(deviceCode: any, adalConfig: any): Promise<any>;
    GetSkypeToken(token: any): Promise<any>;
}
