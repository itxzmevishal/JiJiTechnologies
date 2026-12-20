import { KeyedCollection } from "../utils/KeyedCollection";
export declare class TeamUtil {
    static allChannelsInfo: KeyedCollection<any[]>;
    static primaryChannelInfo: KeyedCollection<any>;
    static channelFilesFolder: KeyedCollection<any>;
    static groupDrives: KeyedCollection<any[]>;
    static groupDrive: KeyedCollection<any>;
    static getChannels(graphApi: any, teamId: any, tokenName: any): Promise<any[]>;
    static getChannelFilesFolder(teamId: any, channelId: any, tokenName: any, graphApi: any, chName?: any, membershiptype?: any): Promise<any>;
    static channelProvisioning(teamId: any, channelId: any, tokenName: any, graphApi: any, channelName: any, membershipType: any): Promise<void>;
    static getGroupDrives(teamId: any, tokenName: any, graphApi: any): Promise<any[]>;
    static getTeamSites(teamId: any, tokenName: any, graphApi: any, includeDrive?: boolean): Promise<any>;
}
