import { RequestApi } from './request-api';
import { AppState } from '.';
import { DBManager } from './db-manager';
import { LibResponse, AppTenantData, AzureTableStorageSettings } from './models/model';
import { GraphApi } from './graph-api';
import { ProductSetting } from './product-setting';
import { TMSettings } from "./tm.settings";
import { MigratorService } from './migrator-service';
import { YammerApi } from './yammer/yammer-api';
import { NetworkInfo } from './yammer/yammer-util';
import { GraphTokenService } from './graph-token';
import { SQLDBManager } from './database-manager';
import { DataverseApiService } from './PlannerPremiumMigration/dataverse-api-service';
import { ChatGraphApiService } from './ChatMigration/Common/chat-graphapiservice';
import { TaskManager } from './task-manager';
export declare class NodeService {
    requestApi: RequestApi;
    appState: AppState;
    DBManager: DBManager;
    SQLDBManager: SQLDBManager;
    taskManager: TaskManager;
    graphapi: GraphApi;
    productSetting: ProductSetting;
    tmSettings: TMSettings;
    migratorService: MigratorService;
    private allChannelsInfo;
    yammerapi: YammerApi;
    PrivateChatGraphApi: ChatGraphApiService;
    grahtoke: GraphTokenService;
    dataverseApiService: DataverseApiService;
    constructor();
    /**
     * Fetch all records from a table in pages using ROWID windowing.
     * @param tableName The table to fetch from
     * @param dbName The database file
     * @param pageSize Number of records per page (default 10000)
     * @returns Array of all records
     */
    getAllRecordsPaged(tableName: any, dbName: any, pageSize?: number): Promise<any[]>;
    testConnection(AppProfileInfo: any): Promise<void>;
    SetApplicationProfile(ProfileInfo: any): Promise<void>;
    streamJobSettings(): Promise<void>;
    checkJobStatus(ProfileInfo: any): Promise<void>;
    checkTaskStatus(ProfileInfo: any): Promise<void>;
    nodeInstanceCheck(): Promise<void>;
    SyncUsersChats(data: any): Promise<void>;
    CreatePrivateChatTask(data: any): Promise<any>;
    saveEditConversationSettingScript(_data: any): Promise<void>;
    addYammerJobSettings(data: any): Promise<void>;
    getAndResolveNetworks(): Promise<void>;
    resolveNewGroupJob(res: any): Promise<{
        JobName: string;
        JobStatus: string;
        JobCreatedTime: string;
        JobId: string;
        JobLastRunTime: string;
        SchemaVersion: string;
        LastRunStartTime: string;
        LastRunEndTime: string;
        LastRetryStartTime: string;
        LastRetryEndTime: string;
        LastReRunStartTime: string;
        LastReRunEndTime: string;
        LastRestartStartTime: string;
        LastRestartEndTime: string;
        JobType: string;
        IsParentJob: boolean;
        ParentJobId: string;
        IsSubJob: boolean;
        SubJobId: string;
        IsYammerGroupMigration: string;
        ActionResults: any[];
        TeamSettings: any[];
        GroupSettings: any[];
        OnedriveSettings: any[];
        PrivateChatSettings: any[];
        YammerNetworkSettings: {
            YammerMigrationFiles: string;
            GroupSettings: {
                NewGroupName: string;
                IsNewGroupCreated: boolean;
                SourceNetworkId: number;
                TargetNetworkId: number;
                SourceGroupName: string;
                SourceGroupId: number;
                SourceGroupEMail: string;
                IsSourceExternal: boolean;
                GroupPicOption: string;
                SourceGroupCreatedAt: string;
                TargetGroupName: string;
                TargetGroupId: string;
                TargetGroupEMail: string;
                IsTargetExternal: boolean;
                SourceNetworkType: string;
                TargetNetworkType: string;
                GroupType: string;
                SourceNetworkName: string;
                IsSourceCompanyGroup: boolean;
                IsTargetCompanyGroup: boolean;
                TargetNetworkName: string;
                MigrateUser: boolean;
                IncludeConversation: boolean;
                TargetGroupPrivacy: string;
                SourceGroupPrivacy: string;
                NewGroupSetting: {
                    NewGroupId: string;
                    NewGroupName: string;
                    NewGroupMail: string;
                    NewGroupDescription: string;
                    NewGroupPrivacy: string;
                    NewGroupMembers: {};
                    SourceNetworkType: string;
                    TargetNetworkType: string;
                    GroupType: string;
                    NetworkId: number;
                };
            }[];
            UsersMapping: any[];
            JobId: string;
            SourceNetworkName: string;
            SourceNetworkId: number;
            SourceNetworkCreated: string;
            IsSourceInternalNetwork: boolean;
            SourceNetworkMail: string;
            IsTargetInternalNetwork: boolean;
            SourceM365NativeMode: boolean;
            NetworkPicOption: string;
            TargetNetworkName: string;
            TargetNetworkId: number;
            TargetNetworkCreated: string;
            TargetM365NativeMode: boolean;
            includeConversation: boolean;
            YammerExportDateStartFrom: any;
            YammerExportDueEndDate: any;
        }[];
        SharePointSiteSettings: any[];
        UsersMapping: any[];
        ConversationResult: any[];
        PlannerResult: any[];
        FilesResult: any[];
        OneNoteResult: any[];
        WikiResult: any[];
        GroupUserResult: any[];
        GroupMailBoxResult: any[];
        PrivateChannelUserResult: any[];
        SharedChannelUserResult: any[];
        StreamSettings: any[];
        StreamVideoResult: any[];
        PermissionResult: any[];
        ChatMessageResult: any[];
        ChatUserResult: any[];
        ChatFilePermissionResult: any[];
        OneNoteFileResult: any[];
        YammerGroupUserResult: any[];
        YammerMessageResult: any[];
        YammerNetworkUserResult: any[];
        YammerExportResult: any[];
        YammerMessageMetadataResult: any[];
        YammerTopicMessageResult: any[];
        YammerExportFilesResult: any[];
        YammerExportMessageResult: any[];
        ExportNetworkGroupActionResult: any[];
        YammerExportTopicMessageResult: any[];
        SPSiteDocumentFilesResult: any[];
        SPSiteListItemsResult: any[];
        SiteSecurityGroupResult: any[];
        SitePermissionResult: any[];
        ListPermissionResult: any[];
        DocumentPermissionResult: any[];
        ContentTypeResult: any[];
        SitePagesResult: any[];
        TermGroupResults: any[];
        TermSet_TermsResults: any[];
        WhiteBoardsFilesResults: any[];
        TeamsOnenoteSharepointJobSettings: any[];
        isFailedExport: boolean;
        MigrationType: string;
        MigrationSettings: any;
    }>;
    resolveYammerJobData(res: any): Promise<{
        JobName: any;
        JobStatus: string;
        JobCreatedTime: string;
        JobId: string;
        JobLastRunTime: string;
        SchemaVersion: string;
        LastRunStartTime: string;
        LastRunEndTime: string;
        LastRetryStartTime: string;
        LastRetryEndTime: string;
        LastReRunStartTime: string;
        LastReRunEndTime: string;
        LastRestartStartTime: string;
        LastRestartEndTime: string;
        JobType: string;
        IsParentJob: boolean;
        ParentJobId: string;
        IsSubJob: boolean;
        SubJobId: string;
        IsYammerGroupMigration: string;
        ActionResults: any[];
        TeamSettings: any[];
        GroupSettings: any[];
        OnedriveSettings: any[];
        PrivateChatSettings: any[];
        YammerNetworkSettings: {
            YammerMigrationFiles: string;
            GroupSettings: {
                NewGroupName: string;
                IsNewGroupCreated: boolean;
                SourceNetworkId: any;
                TargetNetworkId: number;
                SourceGroupName: any;
                SourceGroupId: any;
                SourceGroupEMail: any;
                IsSourceExternal: boolean;
                GroupPicOption: string;
                SourceGroupCreatedAt: any;
                TargetGroupName: string;
                TargetGroupId: number;
                TargetGroupEMail: string;
                IsTargetExternal: boolean;
                SourceNetworkType: string;
                TargetNetworkType: string;
                GroupType: string;
                SourceNetworkName: any;
                IsSourceCompanyGroup: any;
                IsTargetCompanyGroup: boolean;
                TargetNetworkName: string;
                MigrateUser: boolean;
                IncludeConversation: boolean;
                TargetGroupPrivacy: string;
                SourceGroupPrivacy: any;
            }[];
            UsersMapping: any[];
            JobId: string;
            SourceNetworkName: any;
            SourceNetworkId: any;
            SourceNetworkCreated: string;
            IsSourceInternalNetwork: boolean;
            SourceNetworkMail: string;
            IsTargetInternalNetwork: boolean;
            SourceM365NativeMode: boolean;
            NetworkPicOption: string;
            TargetNetworkName: string;
            TargetNetworkId: number;
            TargetNetworkCreated: string;
            TargetM365NativeMode: boolean;
            includeConversation: boolean;
            YammerExportDateStartFrom: any;
            YammerExportDueEndDate: any;
        }[];
        SharePointSiteSettings: any[];
        UsersMapping: any[];
        ConversationResult: any[];
        PlannerResult: any[];
        FilesResult: any[];
        OneNoteResult: any[];
        WikiResult: any[];
        GroupUserResult: any[];
        GroupMailBoxResult: any[];
        PrivateChannelUserResult: any[];
        SharedChannelUserResult: any[];
        StreamSettings: any[];
        StreamVideoResult: any[];
        PermissionResult: any[];
        ChatMessageResult: any[];
        ChatUserResult: any[];
        ChatFilePermissionResult: any[];
        OneNoteFileResult: any[];
        YammerGroupUserResult: any[];
        YammerMessageResult: any[];
        YammerNetworkUserResult: any[];
        YammerExportResult: any[];
        YammerMessageMetadataResult: any[];
        YammerTopicMessageResult: any[];
        YammerExportFilesResult: any[];
        YammerExportMessageResult: any[];
        ExportNetworkGroupActionResult: any[];
        YammerExportTopicMessageResult: any[];
        SPSiteDocumentFilesResult: any[];
        SPSiteListItemsResult: any[];
        SiteSecurityGroupResult: any[];
        SitePermissionResult: any[];
        ListPermissionResult: any[];
        DocumentPermissionResult: any[];
        ContentTypeResult: any[];
        SitePagesResult: any[];
        TermGroupResults: any[];
        TermSet_TermsResults: any[];
        WhiteBoardsFilesResults: any[];
        TeamsOnenoteSharepointJobSettings: any[];
        isFailedExport: boolean;
        MigrationType: string;
        MigrationSettings: any;
    }>;
    SaveAddMembershipChatsAction(data: any): Promise<{
        TaskId: string;
        Status: string;
    }>;
    SaveSyncUsersChatsAction(data: any): Promise<{
        Status: string;
    }>;
    SaveSyncChatMessagesAction(data: any): Promise<{
        Status: string;
    }>;
    SaveMigrateOrCopyChatAction(data: any): Promise<{
        Status: string;
    }>;
    RestartPrivateChatTasks(data: any): Promise<void>;
    UpdateTasksToReMigrate(data: any): Promise<void>;
    migratePremiumPlan(data: any): Promise<any>;
    manageMigrationActions(data: any): Promise<any>;
    startMigrateYammerScript(jobId: any, Action: any): Promise<{
        action: any;
        migrationResult: any;
        SubscriptionToken: string;
        targetUserAccount: any;
        requestId: any;
        IncludeMailBox: boolean;
        isRunParallel: boolean;
        instanceKey: any;
        logLevel: string;
        JobId: any;
        JobName: string;
        JobType: string;
        isCreateInstance: boolean;
        isProgress: boolean;
        ProfileId: any;
    }>;
    SaveAndValidateLOcalDataToAzure(): Promise<{
        totalCount: number;
        addedCount: number;
    }>;
    getAzuredataByPartionKey(partionKey: any): Promise<any[]>;
    getandSetChatMessageSettingsandMigrateChatDetails(tableName: any, dbName: any): Promise<any[]>;
    debugModeUpdate(data: any): Promise<void>;
    updateProirityTask(data: any): Promise<void>;
    getTaskschedulerInfo(input: any): Promise<any>;
    usersAutoMapping(data: any): Promise<any[]>;
    getAppDataSyncSettings(dbName?: any): Promise<AppTenantData>;
    applicationDataload(data: any): Promise<any[] | {
        allGroups: any[];
        allPlans: any[];
    } | {
        id: any;
        displayName: any;
        owner: any;
        groupMail: any;
        mail: any;
        groupName: any;
    } | {
        id: any;
        displayName: any;
        description: any;
        owner: any;
        scheduledStart: any;
        scheduledEnd: any;
        createdDateTime: any;
        createdBy: any;
        stateCode: any;
        statusCode: any;
        isPersonalPlan: boolean;
    }>;
    private DownloadOneDriveFile;
    private DownloadGroupFile;
    getDeviceCode(data: any): Promise<any>;
    getTokenFromAuthCode(data: any): Promise<any>;
    GetTokenFromDeviceCode(data: any): Promise<any>;
    saveTokenInfoToDB(tokenInfo: any, type: any): Promise<void>;
    GetUsersTokenFromPassword(data: any): Promise<any[]>;
    saveTokenInfoToStorageSett(tokenInfo: any, type: any): Promise<void>;
    getChatsandMembers(data: any): Promise<any[]>;
    getLibResponse(requestId: any): LibResponse;
    searchUsers(keyword: any, tokenName: any): Promise<any>;
    searchUsersbyProxyAddress(keyword: any, tokenName: any): Promise<any>;
    searchGroups(keyword: any, tokenName: any): Promise<any>;
    searchGroupsByKeyword(keyword: any, tokenName: any): Promise<any>;
    searchGroupsByKeywords(keyword: any, tokenName: any): Promise<any>;
    getAllUsersInfo(data: any, response?: any, requestId?: any): Promise<any>;
    getMeMemberPlans(data: any, isPlanCountOnly?: any): Promise<{
        Status: string;
        allPlans: any[];
        allGroups: any[];
    } | {
        allPlans: number;
    }>;
    getMyPlans(data: any): Promise<{
        allPlans: number;
    }>;
    getAllPlans(batchLimit: number, data: any, resultGrps?: any): Promise<{
        Status: string;
        allPlans: any[];
        allGroups: any[];
    }>;
    getAllPlansduplicate(batchLimit: number, data: any): Promise<{
        Status: string;
        allPlans: number;
    }>;
    private resolveGroupsToPlansByGraphApiBatch;
    getTeamsChannels(data: any): Promise<any[]>;
    getTeamChannelasBatch(data: any): Promise<void>;
    getMyChannels(data: any): Promise<{
        Status: string;
        Result: any[];
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    DeleteMigratedGroupThreads(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    getWikiTabs(data: any): Promise<{
        Status: string;
        Result: unknown;
        Message?: undefined;
    } | {
        Status: string;
        Message: any;
        Result?: undefined;
    }>;
    getTeamFiles(data: any): Promise<number>;
    getChatdetailsFromDB(): Promise<any[]>;
    getReportData(data: any): Promise<any>;
    getChatMembers(reqData: any, tokenName: any): Promise<any[]>;
    tokenValidationCheck(data: any): Promise<{
        isValid: boolean;
        Message: string;
    }>;
    setGraphApiToken(tokenName: any): Promise<void>;
    copyTeamsDataToOnline(): Promise<void>;
    getAllRecordsFromDB(tableName: any, dbName?: any): Promise<any[]>;
    private migrationlicenseCheck;
    getLicensesInfo(data: any): Promise<{
        UserAccount: string;
        ManageLicenseLink: string;
        LicenseMessage: string;
        TM_IsTenantTrial: boolean;
        IsLicensed: boolean;
        TM_IsLicensed: boolean;
        TM_IsTrialLicense: boolean;
        MaxNoOfTeams: number;
        MigratedTeamsData: any[];
        TM_SubscriptionToken: string;
        MaxNoOfUsers: number;
        MigratedUsersData: any[];
        PM_IsLicensed: boolean;
        PM_IsTrialLicense: boolean;
        MaxNoOfPlans: number;
        MigratedPlansData: {
            Count: number;
            Ids: any[];
        };
        MigratedStreamData: {
            Size: number;
        };
        MigratedOneDriveData: {
            Size: number;
        };
        PM_SubscriptionToken: string;
        OM_IsLicensed: boolean;
        CM_IsLicensed: boolean;
        SM_IsLicensed: boolean;
        YammerMig_IsLicensed: boolean;
        MaxNoOfChatUsers: number;
        MigratedChatUsersData: any[];
        MaxStreamSize: number;
        MaxNoOfYammerNetworks: number;
        MaxNoOfYammerGroups: number;
        MigratedYammerNetworksData: {
            Count: number;
            Ids: any[];
        };
        MigratedYammerGroupsData: {
            Count: number;
            Ids: any[];
        };
        IsTrial: boolean;
        MigratedSharePointData: {
            Count: number;
            Ids: any[];
        };
        MaxNoOfSites: number;
    }>;
    getGraphVerifiedUserInfo(key: any): Promise<any>;
    mailBoxMigration(): Promise<any>;
    StopGetReport(): void;
    addMeAsChannelsMember(datas: any, tokenKey: any): Promise<{
        Status: string;
        Message: string;
        Value: any[];
        Count: {
            Success: number;
            Failure: number;
        };
    }>;
    addChannelsMember(datas: any, tokenKey: any): Promise<{
        Status: string;
        Message: string;
        Value: any[];
        Count: {
            Success: number;
            Failure: number;
        };
    }>;
    getNetworksGroups(data: any): Promise<any[]>;
    getGroupsMembers(data: any): Promise<{
        Members: any[];
        PrivateGroups: any[];
    }>;
    getNetworksMembers(data: any): Promise<any[]>;
    getUserInfoByEmail(data: any): Promise<any>;
    getMembersFromYGrpSetting(groupSettings: any, requestId: any): Promise<{
        GroupSettings: any;
        PrivateGroups: any[];
    }>;
    AddYammerGroupMembers(UsersInfo: any, requestId: any): Promise<any[]>;
    getUserTokenFromKey(email: any, key: any, tokenName: any): Promise<any>;
    getYammerUser(tokenName: any): Promise<any>;
    exportUserDataByModel(networkInfo: NetworkInfo, tokenName: any): Promise<any>;
    getmigrateddataforprivatechat(): Promise<any[]>;
    importChatmigratedData(migratedData: any): Promise<void>;
    AddorRemoveVideoPermission(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    resolveStreamVideoPermission(videoId: any, permDetails: any, input: any, tokenName: any): Promise<{
        roleAssignments: {
            roleId: string;
            principals: any[];
        }[];
        groupLinks: {
            groupId: string;
            channels: any[];
        }[];
    }>;
    deleteStreamVideos(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    deleteStreamGroups(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    deleteTeamAssignments(data: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
    }>;
    presetValues4MultipleInstance(data: any): Promise<void>;
    resetYammerSettings(data: any): Promise<{
        Status: string;
        Result: any;
        dbName: string;
    }>;
    getSettingsCount(tableName: any, query: any, dbName?: any): Promise<number>;
    resolveJobDetails(jobDetails: any): Promise<any[]>;
    getErrorActionResult(migrationResult: any): any[];
    getRecordsWithQuery(tableName: any, query: any, dbName?: any): Promise<number>;
    getErrorActionResultCount(migrationResult: any): Promise<{
        ErrorActionRsltCount: number;
        WarningActionRsltCount: number;
    }>;
    resolveColumns(tableName: any): Promise<unknown>;
    resolveMIgrationJobsTbl(): Promise<void>;
    getMigrationJobsold(): Promise<any[]>;
    updateMIgrationJobsold(MigrationResult: any): Promise<void>;
    getJobSettingstbl(job: any): Promise<any>;
    migratejobSettings(): Promise<void>;
    updateOldJobs(jobIds: any, requestId: any): Promise<void>;
    RenameSPListName(): Promise<void>;
    privateChatTenantSpecifiedDBNameChanges(): Promise<void>;
    privateChatTenantSpecifiedMessageDBNameChanges(): Promise<void>;
    CompatabilityCheckForPrimaryKeysUpdation(): Promise<void>;
    CompatiabilityCheck(): Promise<void>;
    CompatabilityForAppData(): Promise<void>;
    CompatabilityForAppMapping(): Promise<void>;
    changeStreamTokenEncryption(): Promise<void>;
    changeMainconnectorTokenEncryption(): Promise<void>;
    changeTeamTokenEncryption(): Promise<void>;
    changeStorageTokenEncryption(): Promise<void>;
    getSourceandTargetUsersCount(isRefresh: any, type: any, isExport: any, requestId?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceUsersCount: number;
        TargetUsersCount: number;
    }>;
    AddMissingColumnofJobsDB(tableName: any, columns: any): Promise<void>;
    AddReruncoloumn(columns: any, dbPath: any): Promise<void>;
    AddActionIdColumnInAllPrivateChatTasksDB(): Promise<void>;
    AddExtraColumnToPCFilesDB(columns: any): Promise<void>;
    AddMissingColumnofDB(tableName: any, columns: any, dbPath: any): Promise<void>;
    AddMissingColumnsofTeamsOnenoteActionResult(tableName: any, columns: any): Promise<void>;
    AddMissingColumnsofTeamsPlanTabActionResult(tableName: any, columns: any): Promise<void>;
    AddColumnInPlanCommonDB(tableName: any, columns: any, dbName: any): Promise<void>;
    RenameResultsSummaryTable(tableName: any, dbName: any, columnName: any): Promise<void>;
    getRecordsCount(tableName: any, isExport?: any, dbName?: any): Promise<{
        Count: number;
        Details: any[];
    } | {
        Count: any;
        Details: any[];
    }>;
    DeleteAllRecordsFromDB(tableName: any, dbName: any): Promise<void>;
    getUserInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any, isFullSync?: any): Promise<{
        Count: any;
        Details: any;
    }>;
    updateJobSettings(jobSetting: any, dbName?: any, isTask?: any): Promise<void>;
    updateTaskSettings(taskSettings: any, taskIds: any): Promise<void>;
    saveChatLicense(data: any): Promise<void>;
    saveTeamLicense(data: any): Promise<void>;
    getUsersDetails(actionData: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Failure: number;
        };
        SourceUsers: any[];
    }>;
    getUserById(actionData: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Failure: number;
        };
        mappedUsers: any;
    }>;
    importApplicationGroupsMappingCSV(actionData: any): Promise<{
        Status: string;
        Message: string;
        Results: any[];
        Count: {
            Failure: number;
        };
        mappedUsers: any;
    }>;
    getUserInfoFromDB(userId: any, tableName: any, dbName?: any): Promise<any>;
    getUser(member: any, tokenName: any, response: any): Promise<any>;
    AccountValidationError(): Promise<void>;
    ChangeSPJobsResulttonewDB(requestId: any, jb?: any): Promise<void>;
    ChangePCJobsResulttonewDB(requestId: any, jb?: any): Promise<void>;
    ChangeTeamsJobsResulttonewDB(requestId: any, jb?: any): Promise<void>;
    ChangeOneDriveJobsResulttonewDB(requestId: any, job: any): Promise<void>;
    ChangeStreamJobsResulttoNewDB(requestId: any, job: any): Promise<void>;
    ChangeYammerJobsResulttonewDB(requestId: any, jobId: any): Promise<void>;
    updateYammerJobDB(): Promise<void>;
    updateYammerJobInfoToNewDB(): Promise<void>;
    ChangeGroupAndPlanJobsResulttoNewDB(requestId: any, job: any): Promise<void>;
    getSourceandTargetTeamsCount(isRefresh: any, isExport: any, isFullSync: any, type: any, requestId?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceTeamsCount: number;
        TargetTeamsCount: number;
    }>;
    getTeamsInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any): Promise<{
        Count: number;
        Details: any[];
    }>;
    resolveTenantPlans(allPlans: any, tokenkey: any, response: any, requestId: any): Promise<any>;
    resolveTenantTeams1(tokenKey: any, response: any, requestId: any): Promise<any[]>;
    getTeamsDataFromDB(data: any): Promise<any[]>;
    getYammerGroupFromDb(data: any): Promise<any[]>;
    getYammerGroupFromDBCSV(data: any): Promise<any[]>;
    getTeamsDataFromDBWithLimit(data: any): Promise<any[]>;
    getTeamsDataFromDBWithoutLimit(data: any): Promise<any[]>;
    getGroupsDataFromDBWithLimit(data: any): Promise<any[]>;
    getGroupsWOTeamsDataFromDBWithLimit(data: any, action?: any): Promise<any[]>;
    getStreamGroupsDataFromDBWithLimit(data: any): Promise<any[]>;
    getUsersDataFromDBWithoutLimit(data: any): Promise<any[]>;
    getChatsDataFromDBWithoutLimit(data: any): Promise<{
        Data: any[];
        Count: any;
    }>;
    dataLimt(tableName: any, db_Name: any, data: any): Promise<any[]>;
    DiffentialSyncForTeams(tokenName: any, tableName: any, dbName: any, response: any, requestId: any, lastSyncDateTime: any): Promise<void>;
    getSourceandTargetSitesCount(isRefresh: any, type: any, isExport: any, requestId?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceSitesCount: number;
        TargetSitesCount: number;
    }>;
    getSourceandTargetGroupsCount(isRefresh: any, type: any, isExport: any, requestId?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceGroupsCount: number;
        TargetGroupsCount: number;
    }>;
    getGroupsInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, isExport: any, response?: any, requestId?: any, lastSyncDateTime?: any): Promise<{
        Count: number;
        Details: any[];
    } | {
        Count: any;
        Details: any[];
    }>;
    resolveTenantGroups1(tokenKey: any, response: any, requestId: any): Promise<any[]>;
    getGroupsDataFromDB(data: any): Promise<any[]>;
    getStreamGroupsDataFromDB(data: any, stQuery?: any): Promise<any[]>;
    getTeamsInfoFromDB(data: any): Promise<any[] | {
        id: any;
        displayName: any;
        mail: any;
        mailNickname: any;
        visibility: any;
        description: any;
        groupTypes: any;
        resourceProvisioningOptions: any;
        isMemberTeam: any;
    }>;
    getGroupsInfoFromDB(data: any): Promise<{
        id: any;
        displayName: any;
        mail: any;
        mailNickname: any;
        visibility: any;
        description: any;
        groupTypes: any;
        isOwnerGroup: any;
        isMemberGroup: any;
    }>;
    getGroupOwner(data: any, dbgrpData: any): Promise<void>;
    getStreamGroupInfoFromDB(data: any): Promise<{}>;
    getRecords(tableName: any, dbPath: any): Promise<any[]>;
    getSourceandTargetPlansCount(isRefresh: any, type: any, isExport: any, requestId?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourcePlansCount: number;
        TargetPlansCount: number;
    }>;
    getPlansInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any, lastSyncUpdateTime?: any): Promise<void>;
    /**
     * Refreshes PlanPremium_* AppData from Dataverse before group-scoped pickers read the DB.
     * Uses the same save path as full sync: group-associated and personal (no M365 group) projects
     * are persisted; IsPersonalPlan marks personal plans.
     */
    private syncPlannerPremiumProjectsToAppDataBeforeGroupFilteredRead;
    getSourceandTargetPlannerPremiumProjectsCount(isRefresh: any, type: any, isExport: any, requestId?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceProjectsCount: number;
        TargetProjectsCount: number;
    }>;
    getPlannerPremiumProjectsInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any, isFullSync?: any): Promise<{
        Count: number;
        Details: any[];
    }>;
    addPlanPremiumProjectsToDB(tableName: any, columns: any, projects: any, dbName: any): Promise<unknown>;
    getPlanPremiumProjectsDataFromDBWithoutLimit(data: any): Promise<{
        allGroups: any[];
        allPlans: any[];
    }>;
    getPlanPremiumInfoFromDB(data: any): Promise<{
        id: any;
        displayName: any;
        description: any;
        owner: any;
        scheduledStart: any;
        scheduledEnd: any;
        createdDateTime: any;
        createdBy: any;
        stateCode: any;
        statusCode: any;
        isPersonalPlan: boolean;
    }>;
    getPlanPremiumDataFromDB(data: any): Promise<any[]>;
    getSourceandTargetStreamCount(isRefresh: any, type: any, isExport: any, requestId?: any, isDbData?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceStreamCount: number;
        TargetStreamCount: number;
    }>;
    getStreamInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any): Promise<{
        Count: number;
        Details: any[];
    }>;
    getStreamInfoandSaveToDB1(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any, isExport?: any, isFullSync?: any): Promise<{
        Count: number;
        Details: any[];
    } | {
        Count: any;
        Details: any[];
    }>;
    getGroupPlansInfoFromDb(data: any): Promise<{
        Status: string;
        Result: any[];
        Message?: undefined;
    } | {
        Status: string;
        Message: string;
        Result: any[];
    }>;
    getPlansDataFromDB(data: any): Promise<any[]>;
    getPlansInfoFromDB(data: any): Promise<{
        id: any;
        displayName: any;
        owner: any;
        groupMail: any;
        mail: any;
        groupName: any;
    }>;
    getPlansDataFromDBWithLimit(data: any): Promise<{
        allGroups: any[];
        allPlans: any[];
    }>;
    getNewDataObj(columns: any, value: any, AppInstanceName: any): {};
    getAllGrpsTeamsInfoFromDB(data: any): Promise<{
        Status: string;
        Result: {
            allGroups: any[];
            allTeams: any[];
            allGrpsWOTeams: any[];
            allGroupsMemorNot: any[];
        };
    }>;
    getMigratedCount(jobSettings: any, chatInfo: any): Promise<any>;
    accountConfigureSignin(data: any): Promise<any[]>;
    getNetworksGroupsFromDB(data: any): Promise<any[]>;
    addColumnandvaluestotable(tableNames: any, columns: any): Promise<void>;
    addMissingColumnandvaluestotable(dbNames: any, tableNames: any, columns: any): Promise<void>;
    updateStorageSettingsSPListoldtoNew(): Promise<void>;
    getYammerNetworksFromDBWithLimit(data: any): Promise<any[]>;
    isListExist(listName: any, siteUrl: any, tokenName: any): Promise<boolean>;
    resolveTenantTeams(tokenKey: any, response: any, tableName: any, dbName: any, requestId: any): Promise<{
        Count: number;
        Details: any[];
    }>;
    resolveTenantGroups(tokenKey: any, tableName: any, response: any, dbName: any, requestId: any, lastSyncDateTime: any): Promise<{
        Count: number;
        Details: any[];
    }>;
    updateMigratedSharePointInfoToNewDB(): Promise<void>;
    updateApplicationMappingInfoToNewDB(): Promise<void>;
    updateMigratedTeamsInfoToNewDB(): Promise<void>;
    getSitesDataFromDBWithLimit(data: any): Promise<any[]>;
    getSitesDataFromDBWithoutLimit(data: any): Promise<any[]>;
    getSitesDataFromDB(data: any): Promise<any[]>;
    getSitesInfoFromDB(data: any): Promise<{
        siteId: any;
        siteTitle: any;
        siteUrl: any;
        siteAddress: any;
        siteType: any;
        siteStatus: any;
        siteTemplate: any;
        isHubSite: any;
    }>;
    exportReportData(fileName: any, tableName: any, Path?: any): Promise<{
        Status: string;
        Path: string;
    }>;
    AddMissingInSPList(): Promise<void>;
    deleteSiteTableIfColNotExist(): Promise<void>;
    getUserChats(data: any): Promise<any[]>;
    customToTeamSettings(): Promise<void>;
    exportJobResults(JobId: any, JobName: any, JobType: any): Promise<{
        Status: string;
        Path: string;
    } | {
        Status: string;
        Path?: undefined;
    }>;
    exportMultiTaskResults(taskIds: any, taskType: any, requestId: any): Promise<{
        status: string;
        targetFilePath: string;
    }>;
    exportTaskResults(TaskId: any, TaskType: any, TaskFolderPath: any, requestId: any, progressMsg: any): Promise<void>;
    resolveTasks(JobFolderPath: any, JobId: any, JobType: any, tableName: any, dbPath: any): Promise<void>;
    setNullForMissingValues(header: any, availableValues: any): any[];
    exportYammerJobResult(jobDetails: any): Promise<void>;
    exportJobResultsInCSV(allData: any, filePath: any, filename?: string): Promise<void>;
    resolveJobResults(JobFolderPath: any, JobId: any, JobType: any, tableName: any, dbPath: any): Promise<void>;
    getSitesAndTeamInfoFromDB(data: any): Promise<{
        Source: any;
        Target: any;
    }>;
    getSiteAddressFromDB(data: any): Promise<{
        siteAlias: any;
    }>;
    getSourceStreamVideosCount(isRefresh: any, type: any, isExport: any, requestId?: any, isDbData?: any, isFullSync?: any): Promise<{
        Status: string;
        Message: string;
        Type: any;
        Results: any[];
    } | {
        SourceStreamVideosCount: number;
    }>;
    getStreamVideosInfoandSaveToDB(tokenName: any, tableName: any, dbName: any, response?: any, requestId?: any, isExport?: any, isFullSync?: any): Promise<{
        Count: number;
        Details: any[];
    } | {
        Count: any;
        Details: any[];
    }>;
    manageRetryTaskResults(data: any): Promise<any>;
    manageTasks(data: any): Promise<any>;
    SaveActionBasedTasks(data: any): Promise<any[]>;
    SaveChatBasedTasksToDB(data: any): Promise<any[]>;
    CompatabilityCheckForAppData(): Promise<void>;
    reNameFile(oldFilePath: any, newFilePath: any): Promise<any>;
    GetAllTasksUserMappingNotFoundUsers(TaskIds: any): Promise<any[]>;
    GetAllTasksOneDriveNotProvisionedUsers(TaskIds: any): Promise<{
        Result: {
            NotPermOneDriveUsersList: any[];
        };
        Targetdomain: {
            TargetTntDomain: string;
        };
    }>;
    GetResolvedAttachmentsDetails(): Promise<string>;
    GetAllTasksLicenseNotFoundUsers(TaskIds: any): Promise<any[]>;
    GetAllTasksAlreadyMigratedChats(TaskIds: any): Promise<any[]>;
    GetChatInfoById(chatId: any): Promise<any>;
    SaveAndValidateConnectionStr(azureTableStorageSettings: AzureTableStorageSettings): Promise<{
        isValid: boolean;
        Message: string;
    }>;
    ValidateAppInstanceNameinAzure(azureTableStorageSettings: AzureTableStorageSettings): Promise<void>;
}
