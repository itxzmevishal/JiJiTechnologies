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
export interface TokenInfo {
    tenantId: string;
    upn: string;
    userId: string;
    token: string;
    refreshToken: string;
    skypeToken?: string;
    validTo: Date;
    ValidTo?: Date;
    region?: string;
    siteToken?: string;
    siteUrl?: string;
    ams?: string;
    amsV2?: string;
    chatService?: string;
    middleTier?: string;
    teamToken?: string;
}
export interface LibResponse {
    ProgressMsg: string;
    Status: string;
    Results?: any;
    Message?: string;
}
export declare class PCActionResult {
    TaskId: string;
    ActionId: string;
    SourceUserId: string;
    SourceUserUpn: string;
    SourceUser: string;
    TargetUserId: string;
    TargetUserUpn: string;
    TargetUser: string;
    SourceChatId: string;
    ChatTopic: string;
    ChatType: string;
    TargetChatId: string;
    Action: string;
    Status: string;
    StatusCode: string;
}
export declare class SiteURLSettings {
    SourceConnectorSiteURL: string;
    TargetConnectorSiteURL: string;
}
export declare class JobEditedDetails {
    MergeMessages: boolean;
    DeltaMigration: boolean;
    ChatReMigrationType: string;
}
export declare class MigrationResultDM {
    JobName: string;
    JobStatus: string;
    JobCreatedTime: string;
    JobId: string;
    SchemaVersion: string;
    JobType: string;
    MigrationType: any;
    JobDebugMode: String;
    JobLastRunTime: string;
    JobLastReRunTime: string;
    LastRunStartTime: string;
    LastRunEndTime: string;
    LastRetryStartTime: string;
    LastRetryEndTime: string;
    LastAddMembershipStartTime: string;
    LastAddMembershipEndTime: string;
    LastReRunStartTime: string;
    LastReRunEndTime: string;
    LastRestartStartTime: string;
    LastRestartEndTime: string;
    IsYammerGroupMigration: any;
    MigrationSettings: any;
    TotalMigratedFileSize: string;
    IsUsersMappingEdit: boolean;
    IsParentJob: boolean;
    ParentJobId: string;
    IsSubJob: boolean;
    SubJobId: string;
    SourceUPN: string;
    SourceTenantId: string;
    TargetUPN: string;
    TargetTenantId: string;
    ActionResults: any[];
    TeamSettings: TeamSettingsDM[];
    GroupSettings: GroupSettingsDM[];
    OnedriveSettings: OnedriveSettings[];
    PrivateChatSettings: PrivateChatSettings[];
    UsersMapping: any[];
    ConversationResult: any[];
    PlannerResult: any[];
    FilesResult: any[];
    YammerVivaFilesResult: any[];
    ClassMaterialsResult: any[];
    OneNoteResult: any[];
    WikiResult: any[];
    GroupUserResult: any[];
    PrivateChannelUserResult: any[];
    SharedChannelUserResult: any[];
    StreamSettings: GroupStreamSettingsDM[];
    StreamChannelSettings: any[];
    YammerNetworkSettings: NetworkSettingsDM[];
    StreamVideoResult: any[];
    PermissionResult: any[];
    ChatUserResult: any[];
    ChatMessageResult: any[];
    OneNoteFileResult: any[];
    YammerGroupUserResult: any[];
    YammerMessageResult: any[];
    YammerFileResult: any[];
    YammerNetworkUserResult: any[];
    YammerExportResult: any[];
    ExportNetworkGroupActionResult: any[];
    YammerMessageMetadataResult: any[];
    YammerTopicMessageResult: any[];
    YammerExportFilesResult: any[];
    YammerExportMessageResult: any[];
    YammerExportTopicMessageResult: any[];
    GroupMailBoxResult: any[];
    PrivateChats: any[];
    MigratedChats: any[];
    SharePointSiteSettings: SPSiteSettingsDM[];
    SPSiteDocumentFilesResult: any[];
    SPSiteListItemsResult: any[];
    SiteSecurityGroupResult: any[];
    SitePermissionResult: any[];
    ListPermissionResult: any[];
    DocumentPermissionResult: any[];
    ContentTypeResult: any[];
    ChatFilePermissionResult: any[];
    ClassAssignmentsResult: any[];
    ClassAssignmentSubmissionResult: any[];
    ClassSubmissionResourceResult: any[];
    SitePagesResult: any[];
    LastJobEditedTime: string;
    WhiteBoardsFilesResults: any[];
    TermGroupResults: any[];
    TermSet_TermsResults: any[];
    OneNotePermissionResult: any[];
    TeamsOnenoteSharepointJobSettings: any[];
    Teams_SharepointSiteSettings: any[];
    MigrateYammerGroupMessages: any[];
}
export declare class MigrationResultV2 {
    TaskId: string;
    TaskName: string;
    TaskType: string;
    TaskStatus: string;
    TaskDebugMode: string;
    TaskCreatedTime: string;
    TaskLastRunTime: string;
    PrimaryKey: string;
    SchemaVersion: string;
    LastRunStartTime: string;
    LastRunEndTime: string;
    LastRetryStartTime: string;
    LastRetryEndTime: string;
    LastReRunStartTime: string;
    LastReRunEndTime: string;
    LastRestartStartTime: string;
    LastRestartEndTime: string;
    MigrationType: string;
    IsParentTask: boolean;
    ParentTaskId: string;
    IsSubTask: boolean;
    SubTaskId: string;
    SourceUPN: string;
    SourceTenantId: string;
    TargetUPN: string;
    TargetTenantId: string;
    IsUsersMappingEdit: boolean;
    IsBulkEdited: boolean;
    BulkEditSettings: any;
    ProfileId: any;
    MigrationSettings: any;
    ActionResults: any[];
    TeamSettings: TeamSettingsDM[];
    ConversationResult: any[];
    PlannerResult: any[];
    FilesResult: any[];
    ClassMaterialsResult: any[];
    OneNoteResult: any[];
    WikiResult: any[];
    GroupUserResult: any[];
    PrivateChannelUserResult: any[];
    SharedChannelUserResult: any[];
    OneNoteFileResult: any[];
    ClassAssignmentsResult: any[];
    ClassAssignmentSubmissionResult: any[];
    ClassSubmissionResourceResult: any[];
    LastJobEditedTime: string;
    WhiteBoardsFilesResults: any[];
    OneNotePermissionResult: any[];
    TeamsOnenoteSharepointTaskSettings: any[];
    Teams_SharepointSiteSettings: any[];
    ClassModuleActionResults: any[];
    ClassModuleSubActionResult: any[];
    ClassModuleResourcesResults: any[];
    SharePointSiteSettings: SPSiteSettingsDM[];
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
}
export declare class TeamMigrationSettings {
    MigrateAllChannels: boolean;
    IncludePrivateChannels: boolean;
    IncludeSharedChannels: boolean;
    IncludeConversation: boolean;
    IncludeFiles: boolean;
    IncludeWiki: boolean;
    IncludePlanner: boolean;
    IncludeOneNote: boolean;
    IncludeOfficeTabs: boolean;
    IncludeWebSite: boolean;
    IncludeWhiteBoard: boolean;
    IncludeDeltaSync: boolean;
    IncludeAssignments: boolean;
    DeltaMessageFrom: string;
    ConversationFormat: string;
    IncludeAttachments: string;
    IncludeComments: string;
    IncludeClassModule: boolean;
}
export declare class SPSiteSettingsDM {
    TaskId: string;
    SourceSiteName: string;
    SourceSiteUrl: String;
    SourceSiteId: string;
    TargetSiteName: string;
    TargetSiteUrl: string;
    TargetSiteId: String;
    IsSourceHubSite: boolean;
    IsTargetHubSite: boolean;
    ListSettings: ListSettingsDM[];
    LibrarySettings: LibrarySettingsDM[];
    SourceSiteTemplate: string;
    SourceSiteType: string;
    TargetSiteTemplate: string;
    TargetSiteType: string;
    SitePicOption: string;
    IncludeAssociatedSites: boolean;
    IncludeGenericLists: boolean;
    IncludeDocumentLibrary: boolean;
    IncludeHiddenList: boolean;
    NewSiteSetting: any;
    SourceHubSiteId: string;
    TargetHubSiteId: string;
    IsAssociatedSite: boolean;
    Handlers: string[];
    IsNewSiteCreated: boolean;
    IsSubSite: boolean;
    ParentWebUrl: string;
    SourceWebId: String;
    TargetWebId: String;
    OverWriteFiles: boolean;
    TargetHubSiteUrl: string;
    FileVersionsCount: number;
    Status: string;
    IncludeSiteAssets: Boolean;
    OverWriteExistPermissions: Boolean;
    DeleteExistFilePermissions: Boolean;
    OverWriteExistFilePermissions: Boolean;
    MigrateDeletedFiles: Boolean;
}
export declare class NewSiteSettings {
    TenantUrl: string;
    SiteTitle: string;
    SiteAlias: string;
    SiteType: string;
    SiteTemplate: string;
    SiteUrl: string;
    SiteDescription: String;
    TimeZone: string;
    Privacy: string;
    GroupMail: String;
    ProfileId: string;
}
export declare class ListSettingsDM {
    SourceSiteName: string;
    SourceSiteId: string;
    TargetSiteName: string;
    TargetSiteId: string;
    ListPicOption: string;
    SourceListName: string;
    SourceListId: string;
    TargetListName: string;
    TargetListId: string;
    IsHiddenList: boolean;
    SourceListUrl: String;
    TargetListUrl: string;
    IncludeListSettings: boolean;
}
export declare class LibrarySettingsDM {
    SourceSiteName: string;
    SourceSiteId: string;
    TargetSiteName: string;
    TargetSiteId: string;
    SourceLibraryName: string;
    SourceLibraryId: string;
    TargetLibraryName: string;
    TargetLibraryId: string;
    IsHiddenLibrary: boolean;
    LibPicOption: string;
    SourceLibUrl: string;
    TargetLibUrl: string;
    IncludeLibrarySettings: boolean;
}
export declare class NetworkSettingsDM {
    SourceNetworkName: string;
    SourceNetworkId: string;
    SourceNetworkCreated: string;
    IsInternalNetwork: boolean;
    SourceM365NativeMode: boolean;
    NetworkPicOption: string;
    TargetNetworkId: string;
    TargetNetworkName: string;
    TargetNetworkCreated: string;
    TargetM365NativeMode: boolean;
    GroupSettings: YammerGroupSettingsDM[];
}
export declare class YammerGroupSettingsDM {
    SourceNetworkName: string;
    TargetNetworkName: string;
    SourceGroupId: string;
    SourceGroupName: string;
    SourceGroupPrivacy: string;
    SourceGroupEMail: string;
    IsSourceExternal: boolean;
    GroupPicOption: string;
    TargetGroupId: string;
    TargetGroupName: string;
    TargetGroupPrivacy: string;
    TargetGroupEMail: string;
    IsTargetExternal: boolean;
    NewGroupSetting: any;
    NewGroupName: string;
    NetworkType: string;
    GroupType: string;
}
export declare class OtherSettings {
    ThrottlingWaitTime: number;
    PlanResolve_BatchLimit: number;
    GroupProvisioningDelay: number;
    TeamProvisioningDelay: number;
    TaskDetails_BatchLimit: number;
    Comments_BatchLimit: number;
    ReportSize: number;
    key_Setting: string;
    DateFormat: string;
    TimeFormat: string;
    ExcelFormat: string;
    SiteURLSettings: SiteURLSettings;
    ColumnFilter: any[];
    BatchLimit: number;
    HttpTimeOut: number;
    PCThrottlingWaitTime: number;
    TotalNumberofMultiplejobs: number;
    AppDataFetchLimit: number;
    ExportType: string;
    NoofItemsPerRequest: number;
    TimeZone: string;
    Language: string;
    SourceDataverseUrl: string;
    TargetDataverseUrl: string;
}
export declare class MigratedChat {
    SourceUserId: string;
    TargetUserId: string;
    SourceChatId: string;
    TargetChatId: string;
    ChatTopic: string;
    Key: string;
}
export declare class MigratedChatInfo {
    SourceUserId: string;
    TargetUserId: string;
    SourceChatId: string;
    TargetChatId: string;
    ChatTopic: string;
    Members: MappedMembers[];
    Key: string;
}
export declare class MappedMembers {
    SourceUserId: string;
    TargetUserId: string;
    SourceUser: string;
    TargetUser: string;
    SourceUserMail: string;
    TargetUserMail: string;
}
export declare class Chat {
    id: string;
    topic: string;
    members: any[];
    chatType: string;
    createdDateTime: string;
    lastUpdatedDateTime: string;
}
export declare class MigratedChatWithMsgInfo {
    SourceChatId: string;
    TargetChatId: string;
    MessageInfo: any;
    ChatTopic: string;
    Key: string;
}
export declare class MigratedMessage {
    SourceMessageId: string;
    TargetMessageId: string;
    Message: string;
    OriginalArrivalTime: string;
    LastModifiedDateTime: string;
}
export declare class ChatInfo {
    id: string;
}
export declare class ChatProperties {
    chatFilesIndexId: any;
    uniquerosterthread: any;
    fixedRoster: any;
    isMigrated: any;
    creator: any;
    threadType: any;
    tenantid: any;
    historydisclosed: any;
    gapDetectionEnabled: any;
    createdat: any;
    capabilities: any;
}
export declare class ChatMembers {
    id: any;
    type: any;
    userLink: any;
    role: any;
    capabilities: any;
    linkedMri: any;
    cid: any;
    isFollowing: any;
    rangeStart: any;
    rangeEnd: any;
    hidden: any;
}
export declare class ChatThread {
    id: string;
    type: string;
    properties: ChatProperties;
    members: ChatMembers;
    version: string;
    messages: string;
    rosterVersion: string;
    eTag: string;
}
export declare class MigratedChatThreadsInfo {
    Key: any;
    SourceChatId: any;
    TargetChatId: any;
    StausCode: any;
    Status: any;
}
export declare class ChatThreadsInfo {
    Key?: any;
    SourceChatId: any;
    TargetChatId: any;
}
export declare class StorageSettings {
    JobSettings: StorageInfo;
    CommonSettings: StorageInfo;
    AppInstanceName: string;
    SchemaVersion: string;
    IsStorageSettingsEnable: boolean;
    AccountInfo: string;
}
export declare class StorageInfo {
    location: string;
    locationId: string;
    AppInstanceName: string;
    IncludeSettings: {
        MigratedInfo: boolean;
        CommonSettings: boolean;
        ConnectionSettings: boolean;
    };
}
export declare class APISettings {
    MigPostComment: string;
    key_Setting: string;
    FetchTeams: string;
    FetchPlans: string;
}
export declare class OneDriveBackupSettings {
    DonotOverwriteFile: boolean;
    ColumnSettings: any;
    FetchTasksapiType: string;
    FileType: string;
    FileName: string;
    SelectedOneDriveItem: any;
    SelectedPlans: any[];
}
export declare class migratedVideoSettings {
    Migrated_Stream_Videos: migratedVideosObj[];
    key_Setting: string;
}
export declare class YammerExportData {
    Yammer_Export_Data: YammerExportDataObj;
    key_Setting: string;
}
export declare class YammerExportDataObj {
    SourceNetworkDomains: any[];
    SourceUPN: string;
    SourceRootSite: string;
    SourcePersonalSite: string;
}
export declare class migratedVideosObj {
    SourceVideoId: string;
    SourceVideoName: string;
    SourceTenantId: string;
    TargetVideoId: string;
    TargetVideoName: string;
    TargetTenantId: string;
    Key: string;
}
export declare class AppUsersMapping {
    mapped_Users: any[];
    key_Setting: string;
}
export declare class NotRequiredUsersMapping {
    mapped_Users: any[];
    key_Setting: string;
}
export declare class YammerUsersMapping {
    mapped_Users: any[];
    key_Setting: string;
}
export declare class SharePointSettings {
    OverWriteFiles: boolean;
    MigrateExternalUser: boolean;
    MigrateSiteWikiPage: boolean;
    SiteURL: string;
    SourceConnectorSiteAdminURL: string;
    TargetConnectorSiteAdminURL: string;
    key_Setting: string;
    MigrateFilesVersionHistory: boolean;
    FileVersionsLimit: string;
    FileVersionsCount: number;
    ThrottlingWaitTime: number;
    MultiThreadCount: number;
    PnPModuleVersion: string;
    SiteGroupsAutoMapping: boolean;
    MigrateGlobalTermGroups: boolean;
    OverWriteExistFilePermissions: boolean;
    OverWriteExistPermissions: boolean;
    DeleteExistFilePermissions: boolean;
    MigrateDeletedFiles: boolean;
    NumberOfItemsPerQuery: number;
    BasicJobSettings: SPBasicJobSettings;
    MigrateMembership: boolean;
    MigrateSiteStorageQuota: boolean;
    ThreadCountPerJob: number;
    SyncBatchLimit: number;
    LargeFileSize: number;
    LargeFileChunkSize: number;
    RemigratePermissions: boolean;
    OverWriteExistingFileVersions: boolean;
    SkipStudentWorkLibrary: boolean;
    MigrateRootSite: boolean;
}
export declare class PlanSettingsTemp {
    SourcePlanName: string;
    PlanId: string;
    TargetPlan: PlanDetails;
    TargetPlanId: string;
    CreatePlan: boolean;
}
export declare class WikiData {
    wikiTitle: string;
    wikiOrder: string;
    id: string;
    ContentType: string;
    Title: string;
    wikiCanvasId: number;
    wikiUser: string;
    wikiTimestamp: string;
    wikiDeleted: boolean;
    wikiMetadata: string;
    Attachments: string;
    wikiPageId: number;
    wikiSession: string;
    wikiContent: string;
}
export declare class NewPlanSettings {
    PlanId: string;
    PlanName: string;
    GroupId: string;
    SubscriptionOption: boolean;
    categoryView: CategoryView;
    CreatePlanInOldGroup: boolean;
}
export declare class NewTeamSettings {
    TeamId: string;
    GroupId: string;
    TeamName: string;
    GroupName: string;
    MailNickname: string;
    Description: string;
    Privacy: string;
    Members: any[];
    Owners: any[];
}
export declare class MigrationResult {
    JobName: string;
    JobStatus: string;
    JobCreatedTime: Date;
    JobId: string;
    ActionResults: any[];
    TeamSettings: TeamSetting[];
    UsersMapping: any[];
    ConversationResult: any[];
    PlannerResult: any[];
    FilesResult: any[];
    OneNoteResult: any[];
    WikiResult: any[];
    GroupUserResult: any[];
    PrivateChannelUserResult: any[];
    SharedChannelUserResult: any[];
    StreamSettings: any[];
    PermissionResult: any[];
}
export declare class TeamSetting {
    TeamPicOption: string;
    SourceTeamName: string;
    SourceTeamId: string;
    TargetTeamName: string;
    TargetTeamId: string;
    IncludeConversation: boolean;
    ConversationFormat: string;
    IncludeOneNote: boolean;
    IncludePlanner: boolean;
    IncludeFiles: boolean;
    IncludeWiki: boolean;
    IncludeWord: boolean;
    IncludeExcel: boolean;
    IncludePPT: boolean;
    IncludePDF: boolean;
    IncludeWebsite: boolean;
    IncludeSharepoint: boolean;
    NewTeamName: string;
    NewTeamPrivacy: string;
    NewTeamOwners: string;
    NewTeamMembers: string;
    SourceTeamOwners: string;
    SourceTeamMembers: string;
    NewTeamDescription: string;
    NewTeamMailnickName: string;
    IsNewGroupCreated: boolean;
    IsNewTeamCreated: boolean;
    TargetGroupId: string;
    IsNewTeamEnabled: boolean;
    Status: string;
    StatusCode: string;
    MigrationSetting: string;
    IncludePrivateChannel: boolean;
}
export declare class NewGroupSettings {
    GroupId: string;
    GroupName: string;
    MailNickname: string;
    Description: string;
    Privacy: string;
    Members: any[];
    Owners: any[];
    HasPlans: boolean;
}
export declare class ProjectDetail {
    SharedWith: string[];
    Categories: string[];
    NotifyWhen: number;
    Id: string;
    ItemVersion: number;
    Type: number;
}
export declare class MembersWrapper {
    Item1: string;
    Item2: UserDetails[];
}
export declare class UserDetails {
    DisplayName: string;
    GivenName: string;
    Id: string;
    Mail: string;
    ProxyAddresses: string;
    Surname: string;
    TotalPlansOwned: number;
    TotalPlansSharedWith: number;
    TotalTasks: number;
    TotalTasksCreated: number;
    UserPrincipalName: string;
}
export declare class Bucket {
    Title: string;
    PlanId: string;
    OrderHint: string;
    ActiveTasks: number;
    TotalTasks: number;
    Id: string;
    ItemVersion: number;
    Type: number;
}
export declare class Bucket2 {
    name: string;
    planId: string;
    orderHint: string;
    id: string;
}
export declare class Checklist {
    IsChecked: boolean;
    OrderHint: string;
    Title: string;
}
export declare class Reference {
    Alias: string;
    PreviewPriority: string;
    Type: string;
}
export declare class PlanDetails {
    CreatedByAppId: string;
    CreatedByUserId: string;
    Owner: string;
    CreatedDate?: any;
    Title: string;
    TotalBuckets: number;
    ActiveTasks: number;
    TotalTasks: number;
    Id: string;
    ItemVersion: number;
    Type: number;
    GroupMail?: string;
}
export declare class TeamInfo {
    CreatedByAppId: string;
    CreatedByUserId: string;
    Owner: string;
    CreatedDate?: any;
    title: string;
    TotalBuckets: number;
    ActiveTasks: number;
    TotalTasks: number;
    Id: string;
    ItemVersion: number;
    Type: number;
    GroupMail?: string;
}
export declare class O365Group {
    Description: string;
    DisplayName: string;
    Id: string;
    ImageSource: string;
    IsFavorite: boolean;
    Mail: string;
    MailNickname: string;
    Visibility: string;
    AutoSubscribeNewMembers: boolean;
    resourceProvisioningOptions: string[];
}
export declare class GroupWrapper {
    skipCount: number;
    favorites: O365Group[];
}
export declare class O365GroupDetail {
    Id: string;
    ExchangeConversationsWorkLoadUrl: string;
    OneDriveUrl: string;
    ProjectWorkLoadUrl: string;
    SharepointSiteWorkLoadUrl: string;
    SharepointWorkLoadFallbackUrl: string;
    OtherWorkLoads: WorkLoad[];
    Owners: any;
}
export declare class WorkLoad {
    WorkLoadName: string;
    WorkLoadUrl: string;
    IsVisibleOnNavBar: boolean;
}
export declare class TaskData {
    Results: TaskWrapper;
    NextContinuationToken: string;
}
export declare class TaskWrapper {
    [x: string]: any;
    AppliedCategories: number[];
    Assignments: any;
    AssignedToDate?: any;
    AssigneePriority: string;
    BucketId: string;
    CompletedBy: string;
    CompletedDate?: any;
    ConversationThreadId: string;
    CreatedBy: string;
    CreatedDate?: any;
    UserContentLastModifiedBy: string;
    UserContentLastModifiedDate?: any;
    DueDate?: string;
    HasDescription: string;
    NumberOfActiveChecklistItems?: number;
    NumberOfChecklistItems?: number;
    NumberOfReferences?: number;
    OrderHint: string;
    Priority?: string;
    PercentComplete?: number;
    PreviewType: number;
    PlanId: string;
    StartDate?: string;
    Title: string;
    Id: string;
    ItemVersion: number;
    Type: number;
    PlanName?: string;
    Bucket?: string;
    Progress?: string;
    AssignedTo: string[];
    AssignedBy?: string;
    Comments?: Comment[];
    Checklist: any;
    Description: string;
    References: any;
    GroupId: string;
}
export declare class TaskDetail {
    Checklist: any;
    CompletedBy: string;
    Description: string;
    PreviewType: number;
    References: any;
    Id: string;
    ItemVersion: number;
    Type: number;
}
export declare class TaskFormatting {
    AssignmentBoardFormat: any;
    BucketBoardFormat: BucketBoardFormat;
    ProgressBoardFormat: any;
}
export declare class BucketBoardFormat {
    Id: string;
    ItemVersion?: null;
    OrderHint: string;
    TaskBoardType: number;
}
export declare class Assignment {
    Order: string;
    AssignedBy: string;
    AssignedDate?: any;
}
export declare class Comment {
    Comment: string;
    PostedBy: string;
    PostedDate?: any;
    conversationThreadId: string;
}
export declare class ApiRequest {
    requestType: string;
    data?: any;
}
export declare class LibRequest {
    requestType: string;
    data?: any;
    Id: string;
}
export declare class BatchRequest {
    id: string;
    method: string;
    url: string;
    body?: string;
}
export declare enum PlannerPreviewType {
    Automatic = 0,
    NoPreview = 1,
    Checklist = 2,
    Description = 3,
    Attachment = 4
}
export declare class CategoryView {
    Label0: string;
    Label1: string;
    Label2: string;
    Label3: string;
    Label4: string;
    Label5: string;
    constructor(categoryArray: string[]);
    getCategoryValue(): string;
}
export declare class ColumnInfo {
    field: string;
    title: string;
    type?: string;
    width?: string;
}
export declare class ReportInfo {
    columns?: ColumnInfo[];
    filtering?: any;
    grouping?: any;
    sorting?: any;
    reportType: string;
    reportName: string;
    category?: string;
    tab?: string;
    searching?: string;
    plans?: any[];
    teams?: any[];
    isDefault?: boolean;
}
export declare class ConstantStrings {
    static CustomFieldSettingsStart: string;
    static CustomFieldStart: string;
    static CustomSettingsTaskName: string;
}
export declare class Team_Settings {
    Migrated_Teams: any[];
    key_Setting: string;
}
export declare class ActionResults {
    SourceTeam: string;
    SourceTeamId: string;
    TargetTeam: string;
    TargetTeamId: string;
    SourceChannel: string;
    TargetChannel: string;
    SourceChannelId: string;
    TargetChannelId: string;
    ItemName: string;
    SourceItemId: string;
    TargetItemId: string;
    Action: string;
    Status: string;
    StatusCode: string;
    SourceChannelMembershipType: string;
    TargetChannelMembershipType: string;
    SourceGroupId: string;
    TargetGroupId: string;
    SourceAssignmentId: string;
    TargetAssignmentId: string;
    AssignmentTitle: string;
    SubmissionName: string;
    SourceSubmissionId: string;
    TargetSubmissionId: string;
    ResouceFolderUrl: string;
}
export declare class ClassModuleActionResults {
    SourceTeam: string;
    SourceTeamId: string;
    TargetTeam: string;
    TargetTeamId: string;
    SourceChannel: string;
    TargetChannel: string;
    SourceChannelId: string;
    TargetChannelId: string;
    Action: string;
    Status: string;
    StatusCode: string;
    SourceGroupId: string;
    TargetGroupId: string;
    SourceModuleId: string;
    TargetModuleId: string;
    ModuleTitle: string;
    SourceResourceFolderUrl: string;
    TargetResourceFolderUrl: string;
}
export declare class TeamSettings1 {
    SourceTeam: any;
    TargetTeam: any;
    SourceTeamName: string;
    TeamId: string;
    TeamName: string;
    TeamPicOption: string;
    NewTeamName: string;
    Members: string[];
    Owners: string[];
    GroupName: string;
    GroupId: string;
    NewTeamSetting: NewTeamSettings;
    ChannelSetting: ChannelSettings[];
    AllChannelSetting: ChannelSettings[];
    SelectedChannelSetting: ChannelSettings[];
    SelectedChannels: any[];
    isAllChannels: boolean;
    TargetChannels: any[];
    SourceChannels: any[];
    IncludeWiki: boolean;
    IncludeOneNote: boolean;
    IncludePlanner: boolean;
    IncludePrivateChannel: boolean;
    IncludeSharepoint: boolean;
    IncludeWebsite: boolean;
    SourceTeamMembers: any[];
    SourceTeamOwners: any[];
}
export declare class MigrationSetting {
    SourceTeamId: string;
    TargetTeamId: string;
    ChannelSetting: ChannelSetting[];
}
export declare class ChannelSetting {
    SourceChannelId: string;
    TargetChannelId: string;
    SourceChannelName: string;
    TargetChannelName: string;
    SourceChannelMembershipType: string;
    TargetChannelMembershipType: string;
    WikiSetting: WikiSetting[];
    OneNoteSetting: OneNoteSetting[];
    PlannerSetting: PlannerSetting[];
}
export declare class WikiSetting {
    SourceWikiTabId: string;
    TargetWikiTabId: string;
    SourceWikiId: string;
    TargetWikiId: string;
}
export declare class OneNoteSetting {
    SourceOneNoteTabId: string;
    TargetOneNoteTabId: string;
    SourceOneNoteId: string;
    TargetOneNoteId: string;
    TargetOneNoteTabName: string;
}
export declare class PlannerSetting {
    SourcePlannerTabId: string;
    TargetPlannerTabId: string;
    SourcePlanId: string;
    TargetPlanId: string;
    TargetPlannerTabName: string;
}
export declare class ChannelSettings1 {
    SourceChannelId: any;
    SourceChannelName: string;
    TargetChannelId: any;
    TargetChannelName: string;
    ChannelPicOption: string;
    WikiSettings: WikiSettings[];
    OneNoteSettings: OneNoteSettings[];
    PlannerSettings: PlannerSettings[];
    TargetTabs: any;
    SourceChannelMembershipType: string;
    TargetChannelMembershipType: string;
}
export declare class WikiSettings {
    SourceWikiTabId: string;
    TargetWikiTabId: string;
    SourceWikiTabName: string;
    TargetWikiTabName: string;
    SourceWikiId: string;
    TargetWikiId: string;
}
export declare class OneNoteSettings {
    OneNotePicOption: string;
    SourceOneNoteTabId: string;
    TargetOneNoteTabId: string;
    SourceOneNoteTabName: string;
    TargetOneNoteTabName: string;
    SourceOneNoteId: string;
    TargetOneNoteId: string;
}
export declare class PlannerSettings {
    PlannerPicOption: string;
    SourcePlannerTabId: string;
    TargetPlannerTabId: string;
    SourcePlannerTabName: string;
    TargetPlannerTabName: string;
    SourcePlanId: string;
    TargetPlanId: string;
}
export declare class CustomSettings {
    Comments_Prefix: string;
    Connections_Configure_Mode: string;
    streamAdminMode: boolean;
    IsScanGroupMailbox: boolean;
    key_Setting: string;
    IsAppUsersMapping: boolean;
    IsEnableOptionInTask: boolean;
    EnableAutoUsersMapping: boolean;
    IsAllowToUpdateJobStaus: boolean;
    IsOneNotePageOverWrite: boolean;
    SetCurrentDateForAssignments: boolean;
    isEnableUserImpersonation: boolean;
    IsOneDriveOverWriteFilePermissions: boolean;
    CleanUpAppMapping: boolean;
    AppDataCommonSync: boolean;
    EnableCreateChatAction: boolean;
    AutoStart: {
        isSchedule: boolean;
        TeamTaskCount: number;
        SharePointTaskCount: number;
        PrivateChatTaskCount: number;
        TriggerTime: number;
    };
    AutoRetry: {
        isSchedule: boolean;
        TeamTaskCount: number;
        SharePointTaskCount: number;
        PrivateChatTaskCount: number;
        TriggerTime: number;
    };
    AutoRerun: {
        isSchedule: boolean;
        TeamTaskCount: number;
        SharePointTaskCount: number;
        PrivateChatTaskCount: number;
        TriggerTime: number;
    };
    RetryMigratedTaskCount: number;
    IncrementalCount: number;
    SkipWarningsDuringRetry: boolean;
}
export declare class AppMappingSettings {
    ImportAppUsersMappingClientSideBatchLimit: number;
    ImportAppUsersMappingBatchLimit: number;
    ImportAppUsersMappingByUPN: boolean;
    ImportAppUsersMappingBySMTPProxyAddress: boolean;
    ImportAppUsersMappingByUserId: boolean;
    SearchOnlineForNotFoundUsers: boolean;
    key_Setting: string;
}
export declare class Teamsettings {
    Conversation_Prefix: string;
    IsTeamTemplate: boolean;
    OverWriteTeamFiles: boolean;
    IsDynamicMembershipGroup: boolean;
    MigrateMembership: boolean;
    key_Setting: string;
    MigrateAssociatedSPOSite: boolean;
    MigrateAssociatedGroupMailbox: boolean;
    MigrateAssociatedGroupPlans: boolean;
    Source_ClassMaterialsName: string;
    Target_ClassMaterialsName: string;
    AutoGenerateSubJobs: boolean;
    MoveFilesIfSourceChannelRenamed: boolean;
    MigrateTabFilesFromOtherTeam: boolean;
    ChannelMappingByChannelId: boolean;
    IsExistingGradeCategory: boolean;
    AssignedToAllCurrentandFutureStudents: boolean;
    MoveFilesIfClassMaterialsMigratedSP: boolean;
    MoveDocumentFilesIfNameChanged: boolean;
}
export declare class UsersMappingSettings {
    key_Setting: string;
    SearchKey: string;
}
export declare const AttachmentMigrationSettings: {
    KeepSourceURL: string;
    ReplaceTargetDomaininSourceURL: string;
    MigrateAttachmentandReplacetheSourceURL: string;
};
export declare const InlineImageMigrationSettings: {
    UploadtoOriginatorsTargetOneDrive: string;
    UploadtoTaskPrimaryUsersOneDrive: string;
    UploadtoTargetServiceAccountOneDrive: string;
};
export declare class PrivateChatCustomSettings {
    CustomPCTopicSeparator: string;
    CustomPCTopicText: string;
    CustomPCTopicTextPosition: string;
    IncludeAllChatHistory: boolean;
    MergeMessagesLimit: number;
    MergeMessagesCount: number;
    Use_UsersWithoutMappingAsFirstPriority: boolean;
    UploadFilesToJobPrimaryUserOneDriveIfUserMappingNotFound: boolean;
    NewCustomPlaceholderMessageText: string;
    MigrateMembership: boolean;
    AttachmentMigrationSettings: string;
    MigrateAlreadyReadChats: boolean;
    AddMembersInAlreadyMigChats: boolean;
    AllowToDeleteMigratedChats: boolean;
    MigratePinnedMessage: boolean;
    PostCutoverRetainSourceDomainNameInTarget: boolean;
    OneDriveCustomRootFolderNameForFile: string;
    OneDriveCustomRootFolderNameForInlineData: string;
    InlineImageMigrationSettings: string;
    key_Setting: string;
}
export declare class DUJobSettings {
    Download: {
        JobSettings: boolean;
        JobResult: boolean;
    };
    Upload: {
        JobSettings: boolean;
        JobResult: boolean;
    };
    ExportType: string;
    key_Setting: string;
}
export declare class StreamSettings {
    AllowVideoViewEveryone: boolean;
    SkiptoCopyUserVideoFromMigratedVideo: boolean;
    IgnoreSPConnection: boolean;
    MigrateVideosTocorrespondingContainerGroup: boolean;
    AutoMapContainerGroup: boolean;
    CreateGroupIfMappingNotFound: boolean;
    key_Setting: string;
}
export declare class ServerSettings {
    Url: string;
    key_Setting: string;
}
export declare class MigrationSettings {
    Type: string;
    TeamSettings: TeamSettings[];
    ChannelSettings: ChannelSettings[];
    GroupSettings: GroupSettings[];
    PlanSettings: PlanSettings[];
}
export declare class MigrationSettingsDM {
    JobSettings: JobSettings;
    TeamSettings: TeamSettings[];
    UsersMapping: any[];
    ChannelSettings: ChannelSettingsDM[];
    TabSettings: TabSettingsDM[];
    GroupSettings: GroupSettingsDM[];
}
export declare class JobSettings {
    JobName: string;
    JobId: string;
    JobStatus: string;
    JobCreatedTime: string;
    JobLastRunTime: string;
    JobLastReRunTime: string;
    JobType: string;
}
export declare class TaskSettings {
    TaskName: string;
    TaskId: string;
    TaskStatus: string;
    TaskCreatedTime: string;
    TaskLastRunTime: string;
    TaskLastReRunTime: string;
    TaskType: string;
}
export declare class TeamSettings {
    SourceTeamName: string;
    SourceTeam: any;
    TargetTeam: any;
    TeamId: string;
    TeamName: string;
    TeamPicOption: string;
    NewTeamName: string;
    GroupName: string;
    GroupId: string;
    IncludeConversation: boolean;
    IncludeWiki: boolean;
    IncludeOneNote: boolean;
    IncludePlanner: boolean;
    IncludeOfficeTabs: boolean;
    IncludeSharepoint: boolean;
    IncludeStream: boolean;
    IncludeWebsite: boolean;
    IncludePrivateChannel: boolean;
    IncludeTeamSettings: boolean;
    Members: string[];
    Owners: string[];
    SourceTeamMembers: any[];
    SourceTeamOwners: any[];
    NewTeamSetting: NewTeamSettings;
    SourceChannels: any[];
}
export declare class ChannelSettings {
    SourceTeamName: string;
    SourceTeamId: string;
    TargetTeamName: string;
    TargetTeamId: string;
    TeamPicOption: string;
    SourceChannelName: string;
    SourceChannelId: any;
    TargetChannelName: string;
    TargetChannelId: any;
    SourceChannelMembershipType: string;
    TargetChannelMembershipType: string;
    ChannelPicOption: string;
    IncludeConversation: boolean;
    ConversationFormat: string;
    IncludeFiles: boolean;
    IncludeWiki: boolean;
    IncludePlanner: boolean;
    IncludeOneNote: boolean;
    IncludeOfficeTabs: boolean;
    IncludeWord: boolean;
    IncludeExcel: boolean;
    IncludePPT: boolean;
    IncludePDF: boolean;
    IncludeWebSite: boolean;
    IncludeSharePoint: boolean;
    IncludeStream: boolean;
    TargetChannels: any[];
    IsSelected: boolean;
    IsDeltaSync: boolean;
    DeltaFromDate: string;
}
export declare class TabSettings {
    SourceTabName: string;
    SourceTabId: string;
    TargetTabName: string;
    TargetTabId: string;
    TabPicOption: string;
    SourceChannelId: string;
    SourceTeamId: string;
    TargetTeamId: string;
    TargetChannelId: string;
    TargetTeamName: string;
    TargetChannelName: string;
    'SrcChannel/TeamName': string;
    'TrgtChannel/TeamName': string;
    targetExistingTab: any[];
    TargetTab: any;
    Action: string;
    SourceWikiId: any;
    SourceOneNoteId: any;
    SourcePlanId: any;
    TargetWikiId: any;
    TargetPlanId: any;
    TargetOneNoteId: any;
    isVisible: boolean;
    IsSelected: boolean;
    isedit: boolean;
    ChannelPicOption: string;
    IsNotesTab: boolean;
    TeamsAppId: string;
}
export declare class TMPlanSettings {
    SourcePlanTabName: string;
    SourceTabId: string;
    TargetPlanTabName: string;
    TargetTabId: string;
    SourceChannelId: string;
    SourceTeamId: string;
    TargetTeamId: string;
    TargetChannelId: string;
    'SrcChannel/TeamName': string;
    'TrgtChannel/TeamName': string;
    IncludeAttachments: string;
    IncludeComments: string;
    IsVisible: boolean;
}
export declare class TeamSettingsDM {
    TaskId: string;
    SourceTeamName: string;
    SourceTeamId: string;
    SourceTeamMail: string;
    TeamPicOption: string;
    TargetTeamName: string;
    TargetTeamId: string;
    IncludePrivateChannel: boolean;
    IncludeSharedChannel: boolean;
    IncludeTeamSettings: boolean;
    NewTeamName: string;
    NewTeamPrivacy: string;
    NewTeamMailnickName: string;
    NewTeamDescription: string;
    NewTeamOwners: string;
    NewTeamMembers: string;
    Members: string[];
    Owners: string[];
    SourceTeamOwners: string;
    SourceTeamMembers: string;
    IsNewGroupCreated: boolean;
    IsNewTeamCreated: boolean;
    IsNewTeamEnabled: boolean;
    IsNewSiteCreated: boolean;
    TargetGroupId: string;
    ChannelSettings: ChannelSettingsDM[];
    TabSettings: TabSettingsDM[];
    Status: string;
    StatusCode: string;
    PostComments: string;
    MigrateUser: boolean;
    MigrateAssociatedSite: boolean;
    MigrateAssociatedGroupMailBox: boolean;
    MigrateAssociatedGroupPlans: boolean;
    Source_ClassMaterialsUrl: string;
    Target_ClassMaterialsUrl: string;
    NewTeamSiteAlias: string;
    TargetTenantUrl: string;
    IsEdited: boolean;
    CheckConnectorValidation: boolean;
}
export declare class ChannelSettingsDM {
    SourceChannelName: string;
    SourceChannelId: string;
    SourceChannelMembershipType: string;
    ChannelPicOption: string;
    TargetChannelName: string;
    TargetChannelId: string;
    TargetChannelMembershipType: string;
    IncludeConversation: boolean;
    ConversationFormat: string;
    IncludeFiles: boolean;
    IncludeWiki: boolean;
    IncludePlanner: boolean;
    IncludeOneNote: boolean;
    IncludeWord: boolean;
    IncludeExcel: boolean;
    IncludePPT: boolean;
    IncludePDF: boolean;
    IncludeWebSite: boolean;
    IncludeWhiteBoard: boolean;
    IncludeSharePoint: boolean;
    IncludeStream: boolean;
    IncludeOnedrive: boolean;
    IncludeDeltaSync: boolean;
    DeltaMessageFrom: string;
    ConversationRerunTime: string;
    IsEdited: boolean;
}
export declare class TabSettingsDM {
    SourceChannelId: any;
    SourceTabId: string;
    SourceTabName: string;
    TabPicOption: string;
    TargetTabId: string;
    TargetTabName: string;
    SourceOneNoteId: string;
    TargetOneNoteId: string;
    SourcePlanId: string;
    TargetPlanId: string;
    SourceWikiId: string;
    TargetWikiId: string;
    IncludeAttachments: string;
    IncludeComments: string;
    Tab: string;
    SourceWhiteBoardDriveId: any;
    SourceWhiteBoardId: any;
    SourceWhiteBoardTabWebURL: any;
    EncodedUrl: any;
    DomainName: any;
    IsNotesTab: boolean;
    IsEdited: boolean;
    TeamsAppId: string;
}
export declare class GroupSettings {
    SourceGroupId: string;
    SourceGroupName: string;
    TargetGroupId: string;
    TargetGroupName: string;
    TargetTeamId: string;
    TargetTeamName: string;
    SourcePlans: any[];
    SourcePlanName: any[];
    GroupPicOption: string;
    IsEnableTeam: boolean;
    NewTeamName: string;
    NewTeamSetting: NewTeamSettings;
    Members: string[];
    Owners: string[];
    SourceGroupMembers: any[];
    SourceGroupOwners: any[];
    IncludePlans: boolean;
    IncludeAttachment: string;
    IncludeComments: string;
    IncludeGroupSettings: boolean;
    IncludeMailBox: boolean;
    SourceGroupMail: string;
    TargetGroupMail: string;
}
export declare class OnedriveSettings {
    JobId: string;
    SourceUserId: string;
    SourceUserName: string;
    SourceUserMail: string;
    TargetUserId: string;
    TargetUserName: string;
    TargetUserMail: string;
    isPermission: boolean;
    IncludeOneNote: boolean;
}
export declare class PrivateChatSettings {
    TaskId: string;
    SourceUserId: string;
    SourceUserName: string;
    SourceUserMail: string;
    TargetUserId: string;
    SourceUserUpn: string;
    TargetUserUpn: string;
    TargetUserName: string;
    TargetUserMail: string;
}
export declare class PlanSettings {
    SourcePlanName: string;
    SourcePlanId: string;
    TargetPlanName: string;
    TargetPlanId: string;
    PlanPicOption: string;
    IncludePlans: boolean;
    IncludeAttachments: string;
    IncludeComments: string;
    SourceGroupName: string;
    SourceGroupId: string;
    TargetGroupName: string;
    TargetGroupId: string;
    IsTeam: boolean;
    TargetPlans: any[];
    AddAsTab: boolean;
    GroupPicOption: string;
    isedit: boolean;
    IsSelected: boolean;
    IsTab: boolean;
}
export declare class PlanTabSettings {
    SourcePlanId: string;
    SourceGroupId: string;
    TargetTeamName: string;
    TargetPlanName: string;
    TargetChannels: any[];
    TargetTabName: string;
    TargetChannelName: string;
    TargetChannelId: string;
    ChannelPicOption: string;
    isVisible: boolean;
    IsSelected: boolean;
    isedit: boolean;
}
export declare class GroupSettingsDM {
    JobId: string;
    SourceGroupId: string;
    SourceGroupName: string;
    GroupPicOption: string;
    TargetGroupId: string;
    TargetGroupName: string;
    TargetTeamId: string;
    TargetTeamName: string;
    IsEnableTeam: boolean;
    NewTeamName: string;
    NewTeamDescription: string;
    NewTeamMailnickName: string;
    NewTeamPrivacy: string;
    IsNewGroupCreated: boolean;
    IsNewTeamCreated: boolean;
    StatusCode: string;
    Status: string;
    Members: string[];
    Owners: string[];
    SourceGroupMembers: string;
    SourceGroupOwners: string;
    NewTeamMembers: string;
    NewTeamOwners: string;
    IncludePlans: boolean;
    PlanSettings: PlanSettingsDM[];
    TabSettings: PlanTabSettingsDM[];
    IncludeGroupSettings: boolean;
    MigratePlans: boolean;
    PostComments: string;
    IncludeMailBox: boolean;
    SourceGroupMail: string;
    TargetGroupMail: string;
    IsTeamTemplate: boolean;
    IsDynamicMembership: boolean;
    NewTeamDynamicMembership: boolean;
    MigrateUser: boolean;
}
export declare class GroupStreamSettingsDM {
    JobId: string;
    SourceGroupId: string;
    SourceGroupName: string;
    GroupPicOption: string;
    TargetGroupId: string;
    TargetGroupName: string;
    NewTeamName: string;
    NewTeamDescription: string;
    NewTeamMailnickName: string;
    NewTeamPrivacy: string;
    IsNewGroupCreated: boolean;
    IsNewTeamCreated: boolean;
    StatusCode: string;
    Status: string;
    Members: string[];
    Owners: string[];
    SourceGroupMembers: string;
    SourceGroupOwners: string;
    NewTeamMembers: string;
    NewTeamOwners: string;
    StreamChannelSettings: StreamChannelSettingsDM[];
    groupType: string;
}
export declare class StreamChannelSettingsDM {
    SourceChannelName: string;
    SourceChannelId: string;
    ChannelPicOption: string;
    TargetChannelName: string;
    TargetChannelId: string;
    SourceGroupId: string;
    SourceGroupName: string;
    TargetGroupId: string;
    TargetGroupName: string;
    ChannelType: string;
}
export declare class PlanSettingsDM {
    SourcePlanName: string;
    SourcePlanId: string;
    PlanPicOption: string;
    TargetPlanName: string;
    TargetPlanId: string;
    IncludeAttachments: string;
    IncludeComments: string;
    IsTeam: boolean;
    AddAsTab: boolean;
    IsTab: boolean;
}
export declare class PlanTabSettingsDM {
    SourcePlanId: string;
    SourceGroupId: string;
    ChannelPicOption: string;
    TargetTabName: string;
    TargetTabId: string;
    NewChannelName: string;
    TargetChannelId: string;
}
export declare class TeamSettingsSM {
    SourceTeamName: string;
    TargetTeamName: string;
    IncludeTeamSettings: string;
}
export declare class ChannelSettingsSM {
    SourceTeamName: string;
    TargetTeamName: string;
    SourceChannelName: string;
    TargetChannelName: string;
    ConversationFormat: string;
    OtherComponents: string;
}
export declare class TabSettingsSM {
    SourceTabName: string;
    TargetTabName: string;
    'SrcChannel/TeamName': string;
    'TrgtChannel/TeamName': string;
    Action: string;
}
export declare class GroupSettingsSM {
    SourceGroupName: string;
    TargetGroupName: string;
    SourcePlanName: string;
    IsEnableTeam: string;
    IncludeGroupSettings: string;
    IncludeMailBox: string;
}
export declare class PlanSettingsSM {
    SourcePlanName: string;
    TargetPlanName: string;
    IncludeAttachments: string;
    IncludeComments: string;
    SourceGroupName: string;
    TargetGroupName: string;
    AddAsTab: string;
}
export declare class PlanTabSettingsSM {
    TargetTeamName: string;
    TargetPlanName: string;
    TargetChannelName: string;
    TargetTabName: string;
}
export declare class UsersMappingSM {
    SourceUserName: string;
    TargetUserName: string;
}
export declare class GroupStreamSettings {
    SourceGroupId: string;
    SourceGroupName: string;
    TargetGroupId: string;
    TargetGroupName: string;
    GroupPicOption: string;
    NewGroupName: string;
    NewTeamName: string;
    NewTeamSetting: NewTeamSettings;
    Members: string[];
    Owners: string[];
    SourceGroupMembers: any[];
    SourceGroupOwners: any[];
    GroupType: string;
    ChannelName: string;
    ChannelId: string;
}
export declare class StreamChannelSettings {
    SourceGroupName: string;
    SourceGroupId: string;
    TargetGroupName: string;
    TargetGroupId: string;
    GroupPicOption: string;
    SourceChannelName: string;
    SourceChannelId: string;
    SourceChannelDisplayName: string;
    TargetChannelName: string;
    TargetChannelId: string;
    SourceChannelMembershipType: string;
    TargetChannelMembershipType: string;
    ChannelPicOption: string;
    ChannelType: string;
    TargetChannels: any[];
    IsSelected: boolean;
}
export declare class GroupStreamSettingsSM {
    SourceGroupName: string;
    TargetGroupName: string;
}
export declare class StreamChannelSettingsSM {
    SourceGroupName: string;
    TargetGroupName: string;
    SourceChannelName: string;
    SourceChannelDisplayName: string;
    TargetChannelName: string;
    ChannelType: string;
}
export declare class Apps4ProSetting {
    CommonSettings: CommonSettings;
    JobSettings: MigrationResultDM;
}
export declare class CommonSettings {
    otherSettings: OtherSettings;
    apiSettings: APISettings;
    migratedVideoSettings: migratedVideoSettings;
}
export declare class SourceDetails {
    Teams: number;
    Channels: number;
    PrivateChannels: number;
    Files: number;
    Groups: number;
    Plans: number;
    Users: number;
    StreamSize: string;
    key_Setting: string;
}
export declare class YActionResults {
    SourceNetwork: string;
    SourceNetworkId: string;
    TargetNetwork: string;
    TargetNetworkId: string;
    SourceGroup: string;
    TargetGroup: string;
    SourceGroupId: string;
    TargetGroupId: string;
    Action: string;
    Status: string;
    StatusCode: string;
    FileName: string;
    NetworkType: string;
    GroupPrivacy: string;
    SourceUser: string;
    SourceUserId: string;
    SourceUserMail: string;
    TargetUser: string;
    TargetUserId: string;
    TargetUserMail: string;
    TargetMessageId: any;
}
export declare class YammerSettings {
    TargetConnectorClientId: string;
    TargetConnector: string;
    YammerDataFetchInterval: {
        unit: string;
        count: number;
    };
    YammerDataFetchSubInterval: {
        unit: string;
        count: number;
    };
    FetchYammerNetworkGroupsLimit: number;
    IsAddMemberYammerAPI: boolean;
    isEnableUserImpersonation: boolean;
    IsInviteExternalUser: boolean;
    IsSkipUserImpersonation: boolean;
    isEnableYammerExportDelta: boolean;
    MigrateNetworkUsers: boolean;
    YammerGroupCSV: boolean;
    YammerErrorSettings: string;
    ExportWithImportMessage: boolean;
    isUserImpersonation: boolean;
    IsYammerGroupMigration: boolean;
    YammerMigrationFiles: string;
    IsGroupReset: boolean;
    key_Setting: string;
    YammerMessageMaximumCharacters: number;
    SourcePostAndPinConversation: boolean;
    SourcePostAndPinConversationText: string;
    TargetPostAndPinConversation: boolean;
    TargetPostAndPinConversationText: string;
    CloseConversation: boolean;
    IsLiveMigration: boolean;
    MissingConversationRetry: boolean;
}
export interface INetworkUserTokens {
    networkId: string;
    UserTokens: IUserToken[];
}
export interface IUserToken {
    UserMail: string;
    UserId: number | string;
    TokenValue: string;
    NetworkId: string;
    ExpirationDateTime: string;
    Details: string;
}
export declare class MigratedStreamVideosInfo {
    Key: string;
    SourceVideoId: string;
    TargetVideoId: string;
    SourceVideoName: string;
    TargetVideoName: string;
    StatusCode: number;
    Status: string;
    TargetTenantId: string;
    SourceTenantId: string;
}
export declare class PriavateChatUsersData {
    SourceUserId: string;
    TargetUserId: string;
    Status: string;
    IsRunInAnotherMachine: boolean;
    ChatsInfo: PriavateChatUsersChatsInfo[];
}
export declare class PriavateChatUsersChatsInfo {
    chatId: string;
    Status: string;
}
export declare class MigrateMessageObj {
    MergeMessages: any[];
    MergeMessagesContent: string;
    IsAttachments: boolean;
    IsInlineImg: boolean;
    IsNotNormal: boolean;
    IsFinalMessage: boolean;
    attachments: any[];
    hostedContents: any[];
    isLargeMsg: boolean;
    isStop: boolean;
}
export declare class SiteInfo {
    name: string;
    webUrl: string;
    description: string;
    id: string;
    displayName: string;
}
export interface IResourceGetter {
    ids: string[];
    userId: string;
    resourceName?: string;
}
export interface IResourceMapper {
    searchString: string[];
    searchKey: string;
    userId: string;
    resourceName: string;
}
export interface IResourceDataGetter {
    resourceName?: string[];
    userId?: string;
}
export interface IResourceMappingUpdate {
    resourceName: string;
    id: string;
    mappings: any[];
}
export declare enum ResourceNames {
    Planner = "Planner",
    Groups = "Groups",
    Channels = "Channels",
    Users = "Users",
    SharePoint = "SharePoint"
}
export declare enum Resources {
    Planner = "Planner",
    Groups = "Groups",
    Channels = "Channels",
    Users = "Users",
    SharePoint = "SharePoint"
}
export declare class SPBasicJobSettings {
    MigrateSiteSettings: boolean;
    MigrateSitePages: boolean;
    MigrateNavigation: boolean;
    MigrateGenericList: boolean;
    MigrateDocumentLibrary: boolean;
    MigrateSiteAssets: boolean;
    MigrateAllFilesandFolders: boolean;
    MigrateOnenote: boolean;
    MigrateSubsites: boolean;
    MigrateExternalUserPermission: boolean;
    MigrateTermGroups: boolean;
    MigrateReginalSettings: boolean;
}
export declare class AppTenantData {
    SourceTenantUsers: TenantData;
    TargetTenantUsers: TenantData;
    SourceTenantPlans: TenantData;
    TargetTenantPlans: TenantData;
    SourceTenantTeams: TenantData;
    TargetTenantTeams: TenantData;
    SourceTenantGroups: TenantData;
    TargetTenantGroups: TenantData;
    SourceTenantStream: TenantData;
    TargetTenantStream: TenantData;
    SourceTenantSites: TenantData;
    TargetTenantSites: TenantData;
    SourceStreamVideosInfo: TenantData;
    SourceTenantPlannerPremiumProjects: TenantData;
    TargetTenantPlannerPremiumProjects: TenantData;
}
export declare class TenantData {
    Count: number;
    LastSyncEndDateTime: string;
}
export declare class ChatStorageSettings {
    location: string;
    locationId: string;
    locationURL: string;
}
export declare enum TaskStatusCode {
    NotStarted = "0",
    InProgress = "1",
    Stopped = "2",
    Completed = "3"
}
export declare enum ChatAction {
    CopyChat = "CopyChat",
    MigrateChat = "MigrateChat",
    AddMembership = "AddMembership",
    ExportResolvedAttachment = "ExportResolvedAttachment"
}
export declare class BulkEditTeamMigrationSettings {
    MigrateAllChannels: boolean;
    IncludePrivateChannels: boolean;
    IncludeSharedChannels: boolean;
    IncludeConversation: boolean;
    IncludeFiles: boolean;
    IncludeWiki: boolean;
    IncludePlanner: boolean;
    IncludeOneNote: boolean;
    IncludeOfficeTabs: boolean;
    IncludeWebSite: boolean;
    IncludeAssignments: boolean;
    IncludeWhiteBoard: boolean;
    IncludeDeltaSync: boolean;
    IncludeClassModule: boolean;
}
export declare class CutoverTargetDomainSettings {
    OldDomainName: string;
    NewDomainName: string;
}
export declare class AzureAppSettings {
    key_Setting: string;
    ApplicationTokenConfiguration: ApplicationTokenAzureConfiguration;
    SourceDelegatedTokenConfiguration: SourceDelegatedTokenAzureConfiguration;
    TargetDelegatedTokenConfiguration: TargetDelegatedTokenAzureConfiguration;
}
export declare class ApplicationTokenAzureConfiguration {
    ClientId: string;
    ClientSecret: string;
}
export declare class SourceDelegatedTokenAzureConfiguration {
    ClientId: string;
}
export declare class TargetDelegatedTokenAzureConfiguration {
    ClientId: string;
}
export declare class CutoverDomainSettings {
    OldDomainName: string;
    NewDomainName: string;
}
export declare class AzureTableStorageSettings {
    ConnectionString: string;
    SourceTenantId: string;
    EnableAzureTableStorage: boolean;
    AppInstanceName: string;
    key_Setting: string;
}
export declare class FileTabViewDetails {
    TaskId: string;
    SourceChatId: any;
    TargetChatId: any;
    TargetFileId: any;
    FilesTabView: any;
    TargetFileURL: any;
    SourceMessageId: any;
    TargetMessageId: any;
    SourceFileId: any;
    SourceFileWebURL: any;
}
export declare class RetrySettings {
    ChatMigrateMembership: boolean;
    ChatCreation: boolean;
    SourceChatIds: any[];
    AddMembershipV2: boolean;
    CreateChatV2: boolean;
    MigrateMessagesV2: boolean;
}
