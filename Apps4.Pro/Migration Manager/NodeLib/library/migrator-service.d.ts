import { RequestApi } from './request-api';
import { AppState } from '.';
import { DBManager } from './db-manager';
import { TMSettings } from './tm.settings';
import { TeamSettingsDM } from './models/model';
import { GraphApi } from './graph-api';
import { PlanApiService } from './planner-api.service';
import { MigrateStream } from './migration/migrate-stream.service';
import { MailBoxService } from './migration/migrate-mailbox.service';
import { YammerApi } from './yammer/yammer-api';
import { SQLDBManager } from './database-manager';
import { ChatGraphApiService } from './ChatMigration/Common/chat-graphapiservice';
export declare class MigratorService {
    private Graphapi;
    private appState;
    private requestApi;
    private privateChatGraphAPI?;
    actionMsg: string;
    tmSettings: TMSettings;
    private SourceTokenName;
    private TargetTokenName;
    private SourceTeamsTokenName;
    private TargetTeamsTokenName;
    private srcPlanInfo;
    private channels;
    private allMembersInfo;
    private allOwnersInfo;
    userStatus: any[];
    requestId: any;
    private allTabsInfo;
    private ChatMembers;
    private allChannelsInfo;
    private primaryChannelInfo;
    private allPlansInfo;
    private userInfo;
    planApiService: PlanApiService;
    SQLDBManager: SQLDBManager;
    jobId: number;
    MailBoxService: MailBoxService;
    dbManager: DBManager;
    isSubJobCreated: boolean;
    private channelMembersInfo;
    private teamMembers;
    private teamOwners;
    private TargetConnectorTenantId;
    constructor(Graphapi: GraphApi, appState: AppState, requestApi: RequestApi, privateChatGraphAPI?: ChatGraphApiService);
    /** Normalize AAD object id for comparison (trim, strip braces, lower-case). */
    private normalizeGraphId;
    private escapeSqlStringLiteral;
    /** SQLite WHERE: exact GroupId match (case-insensitive, ignores braces in column). */
    private sqlPlanPremiumGroupIdEquals;
    private planPremiumRowMatchesGroup;
    getAllgroups(data: any): Promise<any[]>;
    getAllTeams(tokenkey: any, teamOption?: any): Promise<any[]>;
    resolveJoinedTeams(allTeams: any, tokenKey: any): Promise<any[]>;
    resolveMyTeams(MyGroups: any, tokenKey: any): Promise<any>;
    getGroupsAsBatch(groupIds: any, tokenName: any): Promise<any[]>;
    getOwnersOfGroup(data: any): Promise<{
        Status: string;
        Result: {};
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    getMembersOfGroup(data: any): Promise<{
        Status: string;
        Result: {};
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    getAllGroupsPlans(batchLimit: number, data: any, requestId: any): Promise<{
        Status: string;
        Message: string;
        Result: {
            allPlans: any[];
            allGroups: any[];
        };
    }>;
    private resolveGroupsToPlansByGraphApiBatch;
    migrateGroups(data: any): Promise<any>;
    createGrouporEnableTeam(gs: any, migrationResult: any): Promise<void>;
    createNewGroup(teamSetting: any, jobSettings: any, actionType?: any): Promise<void>;
    createNewSiteWithGroup(teamSetting: any, jobSettings: any, actionType?: any): Promise<void>;
    createNewSite(newSiteSettings: any): Promise<unknown>;
    replaceGroupSettings(gs: any, migResult: any): Promise<void>;
    createNewTeam(ts: any, jobSetting: any, sourceTeamDetail?: any): Promise<any>;
    createTeamByTemplate(ts: any, jobSetting: any, actionType: any, sourceTeamDetail?: any): Promise<any>;
    checkTeamEnable(groupId: any, tokenName: any): Promise<any>;
    AddNewGroupUsers(teamSetting: any, mapperUsers: any, jobSetting: any, migResult?: any): Promise<void>;
    migrateGroupPlans(gs: any, migrationResult: any): Promise<void>;
    checkGroupMembers(groupIds: any, tokenName: any, reportType?: any): Promise<{
        Status: string;
        Groups: any[];
    }>;
    AddNewGroupMembers(teamSetting: any, UsersMapping: any, newgrpOwner: any, jobSetting: any, SourceTeamMembers: any, action: any, tokenName: any): Promise<void>;
    AddNewGroupOwners(teamSetting: any, UsersMapping: any, newgrpOwner: any, jobSetting: any, SourceTeamOwners: any, action: any, tokenName: any): Promise<void>;
    getSharedFileUsers(data: any, folderId?: any): Promise<{
        Status: string;
        Result: any[];
    }>;
    getDriveAccessPermissionforUser(data: any): Promise<{
        Status: string;
        Result: {
            PermOneDriveSrcUsersList: any[];
            PermOneDriveTrgtUsersList: any[];
            NotPermOneDriveSrcUsersList: any[];
            NotPermOneDriveTrgtUsersList: any[];
            SourceTntDomain: string;
            TargetTntDomain: string;
        };
    }>;
    get_notaccessWbusers(data: any): Promise<{
        srcNtAccessUsers: any[];
        trgtNtAccessUsers: any[];
        SourceTntDomain: string;
        TargetTntDomain: string;
    }>;
    getWhiteBoard_UserInfo(whiteboard: any): Promise<void>;
    uploadJobSettings(jobResult: any, storageInfo?: any): Promise<void>;
    UploadOneDriveFile(data: any): Promise<{
        Status: string;
        Result: any;
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    UploadGroupSiteFile(data: any): Promise<{
        Status: string;
        Result: any;
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    getTeamMembersandOwners(data: any): Promise<any>;
    AddBulkUsers(actionData: any): Promise<any>;
    AddorRemoveTeamMembers(actionData: any): Promise<any>;
    addMember(oldMembers: any, group: any, user: any, tokenKey: any, response: any, key?: any): Promise<void>;
    addOwner(oldOwners: any, group: any, user: any, tokenKey: any, response: any): Promise<void>;
    removeMember(oldMembers: any, group: any, user: any, tokenKey: any, response: any): Promise<void>;
    removeOwner(oldOwners: any, group: any, user: any, tokenKey: any, response: any): Promise<void>;
    addPrivateChatMember(group: any, user: any, tokenKey: any, response: any, key?: any): Promise<void>;
    addPrivateChatMemberByGraph(group: any, user: any, tokenKey: any, response: any, key?: any): Promise<void>;
    removePrivateChats(chats: any, requestId: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Success: number;
            Failure: number;
        };
        ResultsToExport: any[];
    }>;
    removePrivateChatAllExternalMember(group: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    removePrivateChatMember(group: any, user: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    removePrivateChatExternalMember(group: any, user: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    removePrivateChatAllExternalMemberByGraph(group: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    removePrivateChatMemberByGraph(Chat: any, user: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    removePrivateChatExternalMemberByGraph(group: any, user: any, tokenKey: any, response: any, resultsToExport: any): Promise<void>;
    AddorRemoveChannelUsers(actionData: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Success: number;
            Failure: number;
        };
    }>;
    addChlMember(oldMembers: any, channel: any, user: any, tokenKey: any, response: any, oldOwners: any): Promise<void>;
    addChlOwner(oldOwners: any, channel: any, user: any, tokenKey: any, response: any, oldMembers: any): Promise<void>;
    removeChlMember(oldMembers: any, channel: any, user: any, tokenKey: any, response: any): Promise<void>;
    removeChlOwner(oldOwners: any, channel: any, user: any, tokenKey: any, response: any): Promise<void>;
    getChannelsMembersAsBatch(reqData: any, tokenName: any): Promise<any[]>;
    getChnlTabs(data: any): Promise<{
        Status: string;
        Message: string;
        ChnlTabs: any[];
    }>;
    getTargetChannelAndTabs(data: any): Promise<{
        Status: string;
        TargetChannels: any[];
        TargetChannelDetails: any[];
        MigratedChannelData: any[];
        Message?: undefined;
    } | {
        Status: string;
        Message: string;
        TargetChannels?: undefined;
        TargetChannelDetails?: undefined;
        MigratedChannelData?: undefined;
    }>;
    getAllTabsAsBatch(teamId: any, channelInfo: any, tokenName: any, actionMsg?: any, requestId?: any, isThrowError?: boolean): Promise<void>;
    getMyGroupsPlan(data: any): Promise<{
        Status: string;
        Result: any[];
        Message?: undefined;
    } | {
        Status: string;
        Message: string;
        Result: any[];
    }>;
    getAllGrpsTeamsInfo(data: any): Promise<{
        Status: string;
        Result: {
            allGroups: any[];
            allTeams: any[];
            allGrpsWOTeams: any[];
            allGroupsMemorNot: any[];
        };
    }>;
    resolveGroupsAndTeams(groups: any, item?: any): Promise<any[]>;
    getChannelsAndTabs(data: any): Promise<any[]>;
    resolveChannels(channels: any): Promise<any[]>;
    getChannelsAndPlans(data: any): Promise<{
        Status: string;
        TargetChannelDetails: any[];
        TargetPlanDetails: any[];
        Message?: undefined;
    } | {
        Status: string;
        Message: string;
        TargetChannelDetails?: undefined;
        TargetPlanDetails?: undefined;
    }>;
    getChannelsAsBatch(teamIds: any, tokenName: any, requestId?: any, isThrowError?: boolean): Promise<void>;
    getPrimaryChannelAsBatch(teamIds: any, tokenName: any, requestId?: any, isThrowError?: boolean): Promise<void>;
    getTargetChannelsAndPlans(data: any): Promise<{
        Status: string;
        Result: {
            plans: any[];
            channels: any[];
        };
        Message?: undefined;
    } | {
        Status: string;
        Message: string;
        Result?: undefined;
    }>;
    getPlansAsBatch(groupIds: any, tokenName: any): Promise<void>;
    migrateTeams(data: any): Promise<any>;
    sendCompletedMessage(ts: any): Promise<any>;
    getSubJobsDetails(JobId: any, Ts_Count: any): Promise<{
        JobsCount: number;
        SPJob_Count: number;
        SPJob_Detail: string;
        GroupJob_Count: number;
        GroupJob_Detail: string;
    }>;
    updateSubJobIntoJobSettings(JobId: any, Ts_Count: any, IncludeSPjob: any, IncludeGroupJob: any, action?: any): Promise<"Jobs Not Found" | "Exported Successfully" | "Failed to Export">;
    replaceExistingTeamSettings(ts: any, action: any): Promise<void>;
    creatOrEnableTeam(ts: any, jobSetting: any, usersMapping: any, actionType?: any): Promise<void>;
    createGroupMailBoxJob(ts: any, jobInfo: any, actionMsg: any, action?: any): Promise<void>;
    updateGroupSettings(jobSetting: any, ts: any, actionMsg: any): Promise<void>;
    updatePlanSettings(groupSetting: any, jobSetting: any, actionMsg: any): Promise<void>;
    createSharepointJob(teamSetting: any, jobInfo: any, actionMsg: any, includeOneNote: any, action?: any): Promise<void>;
    updateSiteSettings(site: any, jobSetting: any, ts: any, includeOneNote: any, action?: any): Promise<void>;
    createSharepointJobForOneNote(ts: any, jobInfo: any, actionMsg: any): Promise<void>;
    updateSiteSettingsForOneNote(site: any, jobSetting: any, SiteInfo: any, ts: any): Promise<void>;
    updateSPLibrarySettings(site: any, jobSetting: any, SiteInfo: any): Promise<any[]>;
    validateTeamTask(taskId: any, teamSetting: any, includeOneNote: any, siteSettings: any, actionRst?: any): Promise<void>;
    updateSubTask(classMaterialMigrated: any, oneNoteMigrated: any, siteUrl: any, oldTaskInfo: any, newTaskInfo: any): Promise<void>;
    migrateChannelsAndTabs(ts: any, jobSetting: any, usersMapping: any, actionMsg: any, migrationResult?: any): Promise<void>;
    AddChannels(teamSetting: any, channel: any, editedCName: any, action: any, targetChannels: any, migrationType?: any): Promise<any>;
    addPrivateChannelMembers(teamSetting: any, srcChannel: any, new_channel: any, migrationType?: any): Promise<void>;
    addSharedChannelMembers(teamSetting: any, srcChannel: any, new_channel: any, migrationType?: any): Promise<void>;
    addNewChannelMembers(teamSetting: any, srcChannel: any, newChannel: any, migrationType?: any): Promise<void>;
    addNewSharedChannelMembers(teamSetting: any, srcChannel: any, newChannel: any, migrationType?: any, isRetry?: any): Promise<void>;
    addPrivateChannelUser(srcMembers: any, targetMembers: any, teamSetting: any, srcChannel: any, newChannel: any, trgtUser: any, migrationType?: any): Promise<void>;
    addSharedChannelUser(srcMembers: any, targetMembers: any, teamSetting: any, srcChannel: any, newChannel: any, trgtUser: any, migrationType?: any, isRetry?: any): Promise<void>;
    private retryAddPrivateChanMem;
    private GetNewlyCreatedChannel;
    migrateChannelTabs(ts: TeamSettingsDM, jobSetting: any, srcChannel: any, newChannel: any, migrationResult: any, actionMsg: any, migrationAction?: string): Promise<void>;
    migrateOnedrive(data: any, action?: any): Promise<any>;
    saveSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    savePMSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    saveOMSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    saveTMSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    saveStreamMigSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    savePCSubscriptionData(result: any, targetUser: any): Promise<void>;
    saveSPSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    saveYammerSubscriptionData(migResult: any, targetUser: any): Promise<void>;
    _sleep(ms: number): Promise<unknown>;
    private UpdateStatus;
    updateTeamDataInDB(tableName: any, values: any, action?: string, dbPath?: any): Promise<void>;
    MigrateStream(data: any, migStreamObj: MigrateStream): Promise<any>;
    getPrivateChannelMembers(data: any, port?: any): Promise<{
        srcUserInfo: any;
        trgtUserInfo: any;
        membersInfo: {
            source: any[];
            target: any[];
        };
    }>;
    preMigrationCheck(data: any): Promise<void>;
    getTeamOwnersAsBatch(teamIds: any, tokenKey: any): Promise<void>;
    addUsersToGroups(Users: any, reqId: any, srcUsers?: any): Promise<{
        Status: string;
        Message: string;
        Data: any[];
        Count: {
            Success: number;
            Failure: number;
        };
    }>;
    MigrateYammer(data: any, migYammerService: any): Promise<any>;
    deleteStreamVideosFolder(folderPath?: any): Promise<void>;
    AddorRemoveYammerGrpMembers(actionData: any, yammerapi: YammerApi): Promise<any>;
    addYammerGrpMember(group: any, user: any, data: any, tokenKey: any, response: any, yammerapi: YammerApi, key?: any): Promise<void>;
    addYammerGrpOwner(group: any, user: any, data: any, tokenKey: any, response: any, yammerapi: YammerApi): Promise<void>;
    removeYammerGrpMember(group: any, user: any, data: any, tokenKey: any, response: any, yammerapi: YammerApi): Promise<void>;
    removeYammerGrpOwner(group: any, user: any, data: any, tokenKey: any, response: any, yammerapi: YammerApi): Promise<void>;
    resolveTeamOwnerAndMembers(groupId: any, tokenName: any): Promise<{
        teamOwners: any[];
        teamMembers: any[];
    }>;
    resolveTeamChannels(ts: any, jobSetting: any, channels: any, targetChannels: any, action?: string): Promise<any[]>;
    resolveTeamSettings(ts: any, jobSetting: any): Promise<any>;
    resolveChannelSettingsBulkEdit(ts: any, jobSetting: any, channelSetting: any, action?: string): Promise<any>;
    resolveChannelSettings(ts: any, jobSetting: any, channelSetting: any, action?: string): Promise<any>;
    resolveChannelTabs(teamSetting: any, channelSetting: any, jobSetting: any, tabs: any, action?: string): Promise<any[]>;
    mailNickNameValidation(teamName: any, mail: any, tokenName: any): Promise<void>;
    siteAliasValidation(siteAlias: any, tenantUrl: any, tokenName: any): Promise<boolean>;
    addSourePriateChannelUser(teamId: any, channelId: any, userId: any, role: any, tokenName: any): Promise<any>;
    addTeamGrptoAppDataDB(id: any, tokenName: any, type: any, mail?: any): Promise<any>;
    archiveTeams(actionData: any): Promise<any>;
    RemoveArchivedTeamMembers(team: any, actionData: any, response: any): Promise<void>;
    updateTeamsSiteData(teamSetting: any, jobSetting: any, c_setting: any, srcChannel?: any, trgtChannel?: any): Promise<{
        TaskId: any;
        SourceTeamName: any;
        TargetTeamName: any;
        SourceTeamId: any;
        TargetTeamId: any;
        SourceChannelId: any;
        TargetChannelId: any;
        SourceChannelName: any;
        TargetChannelName: any;
        SourceChannelUrl: any;
        TargetChannelUrl: any;
        SourceChannelMembershipType: any;
        TargetChannelMembershipType: any;
        Type: string;
        Status: string;
    }>;
    getErrorCount(tableName: any, query: any, dbName?: any): Promise<number>;
    updatePrivateChannelOwner(teamId: any, channelId: any, userId: any, tokenName: any): Promise<void>;
    updateMigratedChannelData(jobSetting: any, ts: any, channelSetting: any, srcChannel: any, trgtChannel: any): Promise<void>;
    updateChannelMappings(taskId: any, ts: any, srcChannel: any, trgtChannel: any, tChannelName: any, action?: string): Promise<void>;
    getMigratedChannelData(sourceTeamId: any, targetTeamId: any): Promise<any[]>;
    addConnectorUserToTeam(teamSetting: any): Promise<void>;
    getOwnersAndMembers(teamId: any, tokenName: any): Promise<{}>;
    checkSrcConnectorValidation(teamSetting: any, srcChannel: any, channelSetting: any): Promise<void>;
    addUserToChannel(teamId: any, channelId: any, membershipType: any, members: any, user: any, actionResult: any, tokenName: any): Promise<void>;
    migrateGroupPremiumPlan(data: any): Promise<any>;
}
