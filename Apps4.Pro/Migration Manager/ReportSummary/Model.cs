using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ReportSummary
{
    internal class Model
    {
    }

    public class MigrationStatus
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string ProgressMsg { get; set; }
        public dynamic Results { get; set; }
        public Boolean IsStopMigration { get; set; }
    }

    public class JobSettings
    {
        public string JobId { get; set; }
        public string TaskId { get; set; }
        public string JobName { get; set; }
        public string JobType { get; set; }
        public string JobStatus { get; set; }
        public string JobCreatedTime { get; set; }
        public string JobLastRunTime { get; set; }
        public string JobLastReRunTime { get; set; }
        public string LastRunStartTime { get; set; }
        public string LastRunEndTime { get; set; }
        public string LastRetryStartTime { get; set; }
        public string LastRetryEndTime { get; set; }
        public string LastReRunStartTime { get; set; }
        public string LastReRunEndTime { get; set; }
        public string LastRestartStartTime { get; set; }
        public string LastRestartEndTime { get; set; }
        public string SchemaVersion { get; set; }
        //public int TotalMigratedFileSize { get; set; }
        public Boolean IsUsersMappingEdit { get; set; }
        public string MigrationType { get; set; }
        public dynamic MigrationSettings { get; set; }
        public string JobDebugMode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceTenantId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetTenantId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUPN { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetUPN { get; set; }
        public string IsYammerGroupMigration { get; set; }

        public string YammerMigrationType { get; set; }

    }

    public class groupMessages
    {
        public dynamic groupId { get; set; }
        public dynamic groupName { get; set; }
        public int messagesCount { get; set; }
        public int FilesCount { get; set; }
    }

    public class CreateChatThreadAction
    {
        public string SourceUserId { get; set; }
        public string TargetUserId { get; set; }
        public string SourceChatId { get; set; }
        public string TargetChatId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChatTopic { get; set; }
    }


    public class OneDriveColumnDetails
    {
        public string SourceUserName { get; set; }
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string TargetUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public int TotalFilesCount { get; set; }
        public string MigrationStatus { get; set; }
        public string JobNames { get; set; }
        public string JobIds { get; set; }
        public long TotalMigratedFilesCount { get; set; }
        public long OneNoteFilesCount { get; set; }
        public long WhiteboardFilesCount { get; set; }
        public string JobLastRunTime { get; set; }

    }
    public class PlanSettings
    {
        public string JobId { get; set; }
        public string SourcePlanId { get; set; }
        public string SourcePlanName { get; set; }
        public string SourceGroupId { get; set; }
        public string TargetPlanId { get; set; }
        public string TargetPlanName { get; set; }
        public string GroupPicOption { get; set; }
    }
    public class PlannerColumnDetails
    {
        public string JobIds { get; set; }
        public string JobNames { get; set; }
        public string SourceGroupId { get; set; }
        public string SourceGroupName { get; set; }
        public string TargetGroupId { get; set; }
        public string TargetGroupName { get; set; }
        public string SourcePlanId { get; set; }
        public string SourcePlanName { get; set; }
        public string TargetPlanId { get; set; }
        public string TargetPlanName { get; set; }
        public string GroupCreationApproach { get; set; }
        public long TotalNoOfTasksinSource { get; set; }
        public long TotalNumberofTasksMigrated { get; set; }
        public bool IsTeamsAssociatedinSource { get; set; }
        public bool IsTeamsAssociatedinTarget { get; set; }
        public long ErrorCount { get; set; }
        public string MigrationStatus { get; set; }
    }

    public class PlanActionInfo
    {
        public string SourceGroupId { get; set; }
        public string SourceGroup { get; set; }
        public string TargetGroupId { get; set; }
        public string TargetGroup { get; set; }
        public string TargetPlanId { get; set; }
        public string TargetPlanName { get; set; }
        public string ActionName { get; set; }
        public string StatusCode { get; set; }
        public string Status { get; set; }
        public long TotalTasks { get; set; }
        public long TotalMigratedTasks { get; set; }
        public long FailedTasks { get; set; }
    }


    public class OneDriveFilesInfo
    {
        public int TotalFolderCount { get; set; }  
        public int TotalFilesCount { get; set; }
        public int SuccessFilesCount { get; set; }
        public int FailedFilesCount { get; set; }
        public int SuccessFolderCount { get; set; }
        public int FailedfolderCount { get; set; }
        public long MigratedFilesCount { get; set; }
        public string MigrationStatus { get; set; }
        public long OneNoteFilesCount { get; set; }
        public long WhiteboardFilesCount { get; set; }
    }

    public class ColumnSettings
    {
        public string ColumnName { get; set; }
        public string ColumnType { get; set; }
    }
    public class ConfigDetails
    {
        public List<ColumnSettings> OneDriveSummaryColumns { get; set; }
        public List<ColumnSettings> TeamsSummaryColumns { get; set; }
        public List<ColumnSettings> TeamsDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> TeamsSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> TeamsDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> SharePointSiteSummaryColumns { get; set; }
        public List<ColumnSettings> SharePointSiteDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> SharePointSiteSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> SharePointSiteDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> PrivateChatSummaryColumns { get; set; }
        public List<ColumnSettings> PrivateChatSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> PrivateChatDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> PrivateChatDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> AllVMsPrivateChatDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> AllVMsPrivateChatDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> PrivateChatsInfoFromAllRunningVMsColumns { get; set; }
        public List<ColumnSettings> PrivateChatsInfoFromAllRunningVMsIndexedColumns { get; set; }
        public List<ColumnSettings> Apps4ProMigrationManagerRunningVMsColumns { get; set; }
        public List<ColumnSettings> Apps4ProMigrationManagerRunningVMsIndexedColumns { get; set; }
        public List<ColumnSettings> AllVMsTeamDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> AllVMsTeamDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> AllVMsSiteDetailedSummaryColumns { get; set; }
        public List<ColumnSettings> MigratedChatsDetailsSummaryV1Columns { get; set; }
        public List<ColumnSettings> MigratedUserChatsSummaryColumns { get; set; }

        public List<ColumnSettings> AllVMsSiteDetailedSummaryIndexedColumns { get; set; }
        public List<ColumnSettings> PlannerSummaryColumns { get; set; }

        public List<ColumnSettings> YammerSummaryColumns { get; set; }

        public List<ColumnSettings> PlannerDetailsSummaryColumns { get; set; }
        public List<ColumnSettings> SourceStreamVideosInfoColumns { get; set; }
        public List<ColumnSettings> SourceStreamVideosInfoIndexedColumns { get; set; }

    }
    public class OneDriveActionResultInfo
    {
        public string ActionName { get; set; }
        public string StatusCode { get; set; }
        public string Status { get; set; }
        public int TotalFiles { get; set; }
    }

    public class OneDriveSettings
    {
        public string JobId { get; set; }
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public string TargetUserName { get; set; }
    }

        public class PrivateChatSettings
    {
        public string JobId { get; set; }
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public string TargetUserName { get; set; }
        public int TotalChatMessage { get; set; }
        public int TotalMigratedChatMessage { get; set; }
        public string DeltaSyncTo { get; set; }
        public bool IncludeDeltaSync { get; set; }
        public bool IncludeExternalUserChats { get; set; }
        public bool MergeMessages { get; set; }
    }
    public class PrivateChatSummary
    {
        public string JobNames { get; set; }
        public string MigrationStatus { get; set; }
        public string JobIds { get; set; }
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public string TargetUserName { get; set; }
    }
    public class PrivateChatDetailedSummary
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JobNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AppInstanceNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MigrationStatus { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JobIds { get; set; }
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public string TargetUserName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalChatMessages { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalMigratedChatMessages { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalChatThreads { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalMigratedChatThreads { get; set; }
        //public bool IncludeExternalUserChats { get; set; }
        //public bool MergeMessage { get; set; }
        //public bool IncludeDeltaSync { get; set; }
    }

    public class MigratedChatsDetailsSummary
    {
        public string SourceChatId { get; set; }
        public string TaskId { get; set; }
        public string ResourceType { get; set; }
        public string ChatTopic { get; set; }
        public string ChatType { get; set; }
        public string TargetChatId { get; set; }
        public string SourceChatLink { get; set; }
        public string TargetChatLink { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalChatMessages { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalMigratedChatMessages { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceChatMemberNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceChatMemberEmails { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceChatMemberIds { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetChatMemberNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetChatMemberEmails { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetChatMemberIds { get; set; }

    }

    public class MigratedUserChatsSummary
    {
        public string SourceUserId { get; set; }
        public string SourceUserName { get; set; }
        public string SourceUserMail { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserName { get; set; }
        public string TargetUserMail { get; set; }
        public string SourceChatId { get; set; }
        public string ChatTopic { get; set; }
        public string TargetChatId { get; set; }
        public string SourceChatLink { get; set; }
        public string TargetChatLink { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalChatMessages { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalMigratedChatMessages { get; set; }
    }
    public class Count
    {
        public long COUNT { get; set; }
    }
    public class ChatMessageSettings
    {
        public string SourceChatId { get; set; }
        public string SourceUserId { get; set; }
        public string Status {get;set;}
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int MigratedCount {get;set;}
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int TotalCount {get;set;}
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUserIds { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JobIds { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JobNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUserName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUserMail{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetUserId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetUserName{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TargetUserMail { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AppInstanceName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TaskId { get; set; }
    }
    public class Apps4ProMigrationManagerRunningVMs
    {
        public string AppInstanceName { get; set; }
        public string PrivateChatDetails{ get; set; }
        public string TeamDetails { get; set; }
        public string StreamDetails { get; set; }
        public string GroupDetails { get; set; }
        public string YammerDetails { get; set; }
        public string OneDriveDetails { get; set; }
        public string PlanDetails { get; set; }
        public string StreamOnSharePointDetails{ get; set; }
        public string SharePointDetails { get; set; }
        public string Status { get; set; }
        public string Details { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int ID { get; set; }
    }
    public class UserMapping
    {
        public string SourceUserMail { get; set; }
        public string TargetUserMail { get; set; }
        public string SourceUserLoginName { get; set; }
        public string TargetUserLoginName { get; set; }
        public string SourceUserId { get; set; }
        public string TargetUserId { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserName { get; set; }
        public string SourceTenantUserId { get; set; }
        public string TargetTenantUserId { get; set; }

    }
    public class MigratedChatDetails
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUserId { get; set; }
        public string TargetUserId { get; set; }
        public string SourceChatId { get; set; }
        public string TargetChatId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChatTopic { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChatType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalMigratedChatMessage { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TaskId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Members { get; set; }
    }
    public class TokenInfo
    {
        public string ValidTo { get; set; }
        public string key_Setting { get; set; }
        public bool isEncrypted { get; set; }
        public string refreshToken { get; set; }
        public string tenantId { get; set; }
        public string token { get; set; }
        public string upn { get; set; }
        public string userId { get; set; }
        public string rootSite { get; set; }

    }
    public class AdalSettingsInfo
    {
        public string clientId { get; set; }
        public string scope { get; set; }
        public string resource { get; set; }
        public string redirectUri { get; set; }

    }
    public class AuthResult
    {
        public string refresh_token { get; set; }
        public string access_token { get; set; }
        public dynamic expires_in { get; set; }
    }
    public class GraphTokenDetail
    {
        public string key_Setting { get; set; }
        public string Value { get; set; }
    }
    public class StorageSettingsWrapper
    {
        public string AppInstanceName { get; set; }
        public string AccountInfo { get; set; }
        public CommonSettings CommonSettings { get; set; }

    }
    public class CommonSettings
    {
        public string location { get; set; }
        public string locationId { get; set; }
        public IncludeSettings IncludeSettings { get; set; }
    }
    public class IncludeSettings
    {
        public bool CommonSettings { get; set; }
        public bool ConnectionSettings { get; set; }
        public bool MigratedInfo { get; set; }
    }
    public class PrivateChatsInfoFromAllRunningVMsWrapper
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int ID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AppInstanceName{ get; set; }
        public string JobIds { get; set; }
        public string JobNames { get; set; }
        public string SourceChatId{ get; set; }
        public string TargetChatId { get; set; }
        public string SourceUserId{ get; set; }
        public string SourceUserName { get; set; }
        public string SourceUserMail { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserName { get; set; }
        public string TargetUserMail { get; set; }
        // 'JobName',
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long TotalCount{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long MigratedCount{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastFetchDateTime{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Status{ get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SourceUserIds{ get; set; }
        public string Details{ get; set; }
    }


    //Teams
    public class TeamSettings
    {
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string TeamPicOption { get; set; }
        //public string JobName { get; set; }
        //public string JobType { get; set; }
        //public string JobStatus { get; set; }
        //public string JobId { get; set; }
        public string MigrationType { get; set; }
        public string TaskId { get; set; }
        public string TaskType { get; set; }
        public string TaskStatus { get; set; }

    }
    public class MigratedTeamsInfo
    {
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string MigrationStatus { get; set; }
        public string JobName { get; set; }

    }
    public class MigratedTeamsDetailedReportInfo
    {
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string MigrationApproach { get; set; }
        public string IsArchivedTeam { get; set; }
        public int TotalChannels { get; set; }
        public int TotalMigratedChannels { get; set; }
        public int TotalMigratedStandardChannels { get; set; }
        public int TotalMigratedSharedChannels { get; set; }
        public int TotalMigratedPrivateChannels { get; set; }
        public int TotalConversations { get; set; }
        public int TotalMigratedConversations { get; set; }
        public int TotalFiles { get; set; }
        public int TotalMigratedFiles { get; set; }
        public int TotalWikiTabs { get; set; }
        public int TotalMigratedWikiTabs { get; set; }
        public int TotalOnenoteTabs { get; set; }
        public int TotalMigratedOnenoteTabs { get; set; }
        public int TotalPlannerTabs { get; set; }
        public int TotalMigratedPlannerTabs { get; set; }
        public int TotalWhiteboardTabs { get; set; }
        public int TotalMigratedWhiteboardTabs { get; set; }
        public string MigrationStatus { get; set; }
        public string JobName { get; set; }

    }
    public class AddListPayload
    {
        public bool AllowContentTypes { get; set; }
        public bool ContentTypesEnabled { get; set; }
        public long BaseTemplate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
    public class FieldPayLoad
    {
        public ParametersWra parameters { get; set; }
    }
    public class ParametersWra
    {
        public string Title { get; set; }
        public int FieldTypeKind { get; set; }
    }
    public class FieldIndex
    {
        public bool Indexed { get; set; }
        public MetaData __metadata { get; set; }
    }
    public class MetaData
    {
        public string type { get; set; }
    }
    public class BatchReturnData
    {
        public string data { get; set; }
        public string contentType { get; set; }
    }
    public class BatchReqData
    {
        public string apiUrl { get; set; }
        public string method { get; set; }
        public PrivateChatDetailedSummary data { get; set; }
        public List<string> headerKeys { get; set; }
        public List<string> headerValues { get; set; }

    }
    public class BatchRequestdata: PrivateChatDetailedSummary
    {
        public MetaData? __metadata { get; set; }
    }

    //SharePoint
    public class SiteInfo
    {
        public string JobId { get; set; }
        public string TaskId { get; set; }
        public string JobName { get; set; }
        public string JobStatus { get; set; }
        public string TaskStatus { get; set; }
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string SourceSiteType { get; set; }
        public string SourceSiteTemplate { get; set; }
        public Boolean IsSourceHubSite { get; set; }
        public string SourceHubSiteId { get; set; }
        public string SourceWebId { get; set; }
        public string TargetWebId { get; set; }
        public string ParentWebUrl { get; set; }
        public Boolean OverWriteFiles { get; set; }
        public string SitePicOption { get; set; }
        public Boolean IncludeAssociatedSites { get; set; }
        public Boolean IncludeGenericLists { get; set; }
        public Boolean IncludeDocumentLibrary { get; set; }
        public Boolean IncludeHiddenList { get; set; }
        public Boolean IsSubSite { get; set; }
        public Boolean IsAssociatedSite { get; set; }
        public Boolean IsNewSiteCreated { get; set; }
        public NewsiteInfo NewSiteSetting { get; set; }
        public List<string> Handlers { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string TargetSiteType { get; set; }
        public string TargetSiteTemplate { get; set; }
        public Guid TargetHubSiteId { get; set; }
        public string TargetHubSiteUrl { get; set; }
        public Boolean IsTargetHubSite { get; set; }
        public int FileVersionsCount { get; set; }
        public Boolean IsMigrateExternalUser { get; set; }
        public string Status { get; set; }
        public Boolean IncludeSiteAssets { get; set; }
        public Boolean DeleteExistFilePermissions { get; set; }
        public Boolean OverWriteExistFilePermissions { get; set; }
        public Boolean MigrateDeletedFiles { get; set; }
    }

    public class MigratedSitesInfo
    {
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string MigrationStatus { get; set; }
        public string JobName { get; set; }

    }
    

    public class MigratedSitesDetailedInfo
    {
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string SourceSiteType { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string TargetSiteType { get; set; }
        public string MigrationApproach { get; set; }
        public Boolean IsHubSite { get; set; }
        public Boolean MigrateExternalUserPermission { get; set; }
        public int TotalDocumentLibraries { get; set; }
        public int MigratedDocumentLibraries { get; set; }
        public int TotalLists { get; set; }
        public int MigratedLists { get; set; }
        public int TotalSubsites { get; set; }
        public int MigratedSubsites { get; set; }
        public int MigratedAssociatedSites { get; set; }
        public string MigrationStatus { get; set; }
        public string JobName { get; set; }

    }

    public class NewsiteInfo
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        public string TenantUrl { get; set; }
        public string SiteTitle { get; set; }
        public string SiteAlias { get; set; }
        public string GroupMail { get; set; }
        public string SiteType { get; set; }
        public string SiteTemplate { get; set; }
        public string SiteUrl { get; set; }
        public string SiteDesign { get; set; }
        public string SiteDescription { get; set; }
        public int TimeZone { get; set; }
        public string Privacy { get; set; }

    }
    public class BasicChannelInfo
    {
        public string SourceChannelName { get; set; }
        public string SourceChannelId { get; set; }
        public string ChannelPicOption { get; set; }
        public string SourceChannelMembershipType { get; set; }
        //public string JobId { get; set; }
        public string TaskId { get; set; }
        public string MigrationType { get; set; }
        //public string JobStatus { get; set; }
        public string TaskStatus { get; set; }

    }
    public class BasicTabInfo
    {
        public string SourceTabName { get; set; }
        public string SourceTabId { get; set; }
        public string Tab { get; set; }
        public string JobId { get; set; }
        public string TaskId { get; set; }
        public string MigrationType { get; set; }
        public string JobStatus { get; set; }
        public string TaskStatus { get; set; }

    }
    public class TeamTokenDetail
    {
        public TokenDetail migrationSrcTenant_teams_graphtoken { get; set; }
    }
    public class TokenDetail
    {
        public string key_Setting { get; set; }
        public string refreshToken { get; set; }
        public string token { get; set; }
        public string ValidTo { get; set; }

    }

    public class YammerColumnDetails
    {
        public string JobIds { get; set; }
        public string JobNames { get; set; }
        public string SourceNetworkId { get; set; }
        public string SourceNetworkName { get; set; }
        public string TargetNetworkId { get; set; }
        public string TargetNetworkName { get; set; }
        public string SourceGroupId { get; set; }
        public string SourceGroupName { get; set; }
        public string TargetGroupId { get; set; }
        public string TargetGroupName { get; set; }
        public string SourceGroupMail { get; set; }
        public string TargetGroupMail { get; set; }
        public string MigrationStatus { get; set; }
        public string SourceGroupPrivacy { get; set; }
        public string TargetGroupPrivacy { get; set; }
        public string GroupCreationApproach { get; set; }
        public string TotalSourceGroupConversationsCount {get; set;}
        public string TotalMigratedGroupConversationsCount { get; set; }
        public string TotalSourceGroupFilesCount { get; set; }
        public string TotalMigratedGroupFilesCount { get; set; }

    }
    public class MigrationSettings
    {
        public bool IncludePrivateChannels { get; set; }
    }
    public class TeamsInfoFromAllRunningVMsWrapper
    {
        public int ID { get; set; }
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string MigrationApproach { get; set; }
        public int TotalSourceChannel { get; set; }
        public int TotalMigratedChannel { get; set; }
        public int TotalFiles { get; set; }
        public int TotalMigratedFiles { get; set; }
        public int TotalConversation { get; set; }
        public int TotalMigratedConversation { get; set; }
        public int TotalWikiTab { get; set; }
        public int TotalMigratedWikiTab { get; set; }
        public int TotalOnenoteTab { get; set; }
        public int TotalMigratedOnenoteTab { get; set; }
        public int TotalPlannerTab { get; set; }
        public int TotalMigratedPlannerTab{ get; set; }
        public int TotalWhiteboardTab { get; set; }
        public int TotalMigratedWhiteboardTab { get; set; }
        public string MigrationStatus { get; set; }
        public long ErrorCount { get; set; }
        public string AppInstanceName { get; set; }
        //public string JobName { get; set; }
        //public string JobType { get; set; }
        public string TaskType { get; set; }

    }
    public class TeamDetailedSummary
    {
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string MigrationApproach { get; set; }
        public int TotalSourceChannel { get; set; }
        public int TotalMigratedChannel { get; set; }
        public int TotalFiles { get; set; }
        public int TotalMigratedFiles { get; set; }
        public int TotalConversation { get; set; }
        public int TotalMigratedConversation { get; set; }
        public int TotalWikiTab { get; set; }
        public int TotalMigratedWikiTab { get; set; }
        public int TotalOnenoteTab { get; set; }
        public int TotalMigratedOnenoteTab { get; set; }
        public int TotalPlannerTab { get; set; }
        public int TotalMigratedPlannerTab { get; set; }
        public int TotalWhiteboardTab { get; set; }
        public int TotalMigratedWhiteboardTab { get; set; }
        public string MigrationStatus { get; set; }
        public long ErrorCount { get; set; }
        public string AppInstanceName { get; set; }
        public string JobName { get; set; }
        //public string JobType { get; set; }
        public string TaskType { get; set; }

    }
    public class SharePointInfoFromAllRunningVMsWrapper
    {
        public int ID { get; set; }
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string SourceSiteType { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string TargetSiteType { get; set; }
        public string MigrationApproach { get; set; }
        public string SourceSiteSize { get; set; }
        public string TargetSiteSize { get; set; }
        public int TotalFileCount { get; set; }
        public int TotalMigratedFileCount { get; set; }
        public int TotalListItemCount { get; set; }
        public int TotalMigratedListItemCount { get; set; }
        public int TotalDocumentLibraries { get; set; }
        public int TotalMigratedDocumentLibraries { get; set; }
        public int TotalListsCount { get; set; }
        public int TotalMigratedListsCount { get; set; }
        public int TotalSubsitesCount { get; set; }
        public int TotalMigratedSubsitesCount { get; set; }
        public int MigratedAssociatedSites { get; set; }
        public bool IsHubsite { get; set; }
        public bool IsMigratedExternalUserPermission { get; set; }
        public string MigrationStatus { get; set; }
        public string AppInstanceName { get; set; }
        //public string JobName { get; set; }

    }
    public class SiteDetailedSummary
    {
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string SourceSiteType { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string TargetSiteType { get; set; }
        public string MigrationApproach { get; set; }
        public string SourceSiteSize { get; set; }
        public string TargetSiteSize { get; set; }
        public int TotalFileCount { get; set; }
        public int TotalMigratedFileCount { get; set; }
        public int TotalListItemCount { get; set; }
        public int TotalMigratedListItemCount { get; set; }
        public int TotalDocumentLibraries { get; set; }
        public int TotalMigratedDocumentLibraries { get; set; }
        public int TotalListsCount { get; set; }
        public int TotalMigratedListsCount { get; set; }
        public int TotalSubsitesCount { get; set; }
        public int TotalMigratedSubsitesCount { get; set; }
        public int MigratedAssociatedSites { get; set; }
        public bool IsHubsite { get; set; }
        public bool IsMigratedExternalUserPermission { get; set; }
        public string MigrationStatus { get; set; }
        public string AppInstanceName { get; set; }
        public string JobName { get; set; }

    }
    public class TokenDetail1
    {
        public string key_Setting { get; set; }
        public string upn { get; set; }
        public string tenantId { get; set; }
        public string tenantUrl { get; set; }
        public string SharePointAdminUrl { get; set; }
        public string userId { get; set; }
        public string refreshToken { get; set; }
        public string token { get; set; }
        public string ValidTo { get; set; }
        public string adminToken { get; set; }
        public string adminTokenValidTo { get; set; }
        public string graphToken { get; set; }
        public string graphTokenValidTo { get; set; }
        public Boolean isEncrypted { get; set; }

    }
    public class SharePointTokenDetail
    {
        public TokenDetail1 migrationSrcTenant_sharePoint_token { get; set; }
        public TokenDetail1 migrationTrgtTenant_sharePoint_token { get; set; }
    }
    public class TaskSettings
    {
        public string TaskId { get; set; }
        public string TaskStatus { get; set; }
        public string TaskType { get; set; }
        public string MigrationType { get; set; }
        public dynamic MigrationSettings { get; set; }
       
    }
    public class MigratedTeamsInfoNew
    {
        public string SourceTeamName { get; set; }
        public string SourceTeamId { get; set; }
        public string TargetTeamName { get; set; }
        public string TargetTeamId { get; set; }
        public string MigrationStatus { get; set; }
        public string JobName { get; set; }
        public string MigrationApproach { get; set; }
        public string IsArchivedTeam { get; set; }
        public int TotalChannels { get; set; }
        public int TotalStandardChannels { get; set; }
        public int TotalPrivateChannels { get; set; }
        public int TotalSharedChannels { get; set; }
        public int TotalMigratedChannels { get; set; }
        public int TotalMigratedStandardChannels { get; set; }
        public int TotalMigratedPrivateChannels { get; set; }
        public int TotalMigratedSharedChannels { get; set; }
        public int TotalConversations { get; set; }
        public int TotalMigratedConversations { get; set; }
        public int TotalFiles { get; set; }
        public int TotalMigratedFiles { get; set; }
        public int TotalOfficeTabs { get; set; }
        public int TotalMigratedOfficeTabs { get; set; }
        public int TotalWebsiteTabs { get; set; }
        public int TotalMigratedWebsiteTabs { get; set; }
        public int TotalWikiTabs { get; set; }
        public int TotalMigratedWikiTabs { get; set; }
        public int TotalOnenoteTabs { get; set; }
        public int TotalMigratedOnenoteTabs { get; set; }
        public int TotalPlannerTabs { get; set; }
        public int TotalMigratedPlannerTabs { get; set; }
        public int TotalWhiteboardTabs { get; set; }
        public int TotalMigratedWhiteboardTabs { get; set; }
        public long ErrorCount { get; set; }
        public string AppInstanceName { get; set; }
        public string TaskType { get; set; }
        public string Details { get; set; }

    }
    public class MigratedSitesInfoNew
    {
        public string SourceSiteName { get; set; }
        public string SourceSiteId { get; set; }
        public string SourceSiteUrl { get; set; }
        public string SourceSiteType { get; set; }
        public long SourceSiteSize { get; set; }
        public string TargetSiteName { get; set; }
        public string TargetSiteId { get; set; }
        public string TargetSiteUrl { get; set; }
        public string TargetSiteType { get; set; }
        public long TargetSiteSize { get; set; }
        public string MigrationApproach { get; set; }
        public Boolean IsHubSite { get; set; }
        public Boolean MigrateExternalUserPermission { get; set; }
        public int TotalDocumentLibraries { get; set; }
        public int MigratedDocumentLibraries { get; set; }
        public int TotalLists { get; set; }
        public int MigratedLists { get; set; }
        public int TotalSubsites { get; set; }
        public int MigratedSubsites { get; set; }
        public int MigratedAssociatedSites { get; set; }
        public int TotalFileCount { get; set; }
        public int TotalMigratedFileCount { get; set; }
        public int TotalFolderCount { get; set; }
        public int TotalMigratedFolderCount { get; set; }
        public int TotalListItemCount { get; set; }
        public int TotalMigratedListItemCount { get; set; }
        public int AppInstanceName { get; set; }
        public string MigrationStatus { get; set; }
        //public string JobName { get; set; }
        public string Details { get; set; }

    }
    public class MappedMembersInfo
    {
        public string SourceUserId { get; set; }
        public string SourceUserMail { get; set; }
        public string SourceUserName { get; set; }
        public string TargetUserId { get; set; }
        public string TargetUserMail { get; set; }
        public string TargetUserName { get; set; }
    }
    public class TokenConfiguration
    {
        public string ClientId { get; set; }
        public string? ClientSecret { get; set; }
    }
    public class AzureTokenInfo
    {
        public string key_Setting { get; set; }
        public TokenConfiguration ApplicationTokenConfiguration { get; set; }
        public TokenConfiguration SourceDelegatedTokenConfiguration { get; set; }
        public TokenConfiguration TargetDelegatedTokenConfiguration { get; set; }

    }
}
