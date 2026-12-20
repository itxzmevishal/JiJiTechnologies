import { TokenInfo } from "../../models/model";
export declare class ChatRestAPIService {
    static sourceTntTokenInfo: TokenInfo;
    static targetTntTokenInfo: TokenInfo;
    static setAuthenticationToken(type: any, isAuthentication?: boolean): Promise<{}>;
    static getChatServiceUrl(tokenName: any): string;
    static getAllChatsandMembers(tokenName: any, requestId?: any): Promise<any[]>;
    static getChatMembers(conversationId: any, tokenName: any): Promise<any[]>;
    static getConvInfo(convId: any, tokenName: any): Promise<any>;
    static createChatByTeamsAPI(data: any, tokenName: any): Promise<any>;
    static addChatMember(conversationId: any, data: any, tokenName: any): Promise<any>;
    static removeChatMember(conversationId: any, userId: any, tokenName: any, is429?: boolean): Promise<any>;
    static setDocSharingInfo(fileUrl: any, fileName: any, data: any, tokenName: any): Promise<void>;
    static getSiteUrl(tokenName: any): string;
    static getTokenInfoFromDB(userUpn: any, tokenName: any, isThrowError?: boolean): Promise<void>;
    static DecryptTokenInfo(tokenInfo: any, tokenName: any): Promise<void>;
    static setTokenInfo(tokenInfo: TokenInfo, tokenName: any): Promise<void>;
    static saveTokenInfoToDB(tokenInfo: any, type: any, tokenName: any): Promise<void>;
    static GetTokenFromRefreshCode(refreshToken: string, adalConfig: any, type: any): Promise<any>;
    static GetSkypeToken(tokenInfo: any, type: any): Promise<any>;
    static GetSiteToken(domainName: any, tokenInfo: TokenInfo, adalConfig: any, type: any): Promise<any>;
    static GetTeamToken(tokenInfo: TokenInfo, adalConfig: any): Promise<any>;
}
