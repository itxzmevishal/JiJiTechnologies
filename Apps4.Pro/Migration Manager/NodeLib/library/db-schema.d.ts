export declare const TaskSettings: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const ActionTaskSettings: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const ActionSettings: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const PrivateChat: {
    TableNames: {
        JobSettings: string;
        SourceUserChats: string;
        PrivateChatSettings: string;
        ActionSettings: string;
        CreateChatThread: string;
        MigrateChatMessage: string;
        MigratePinnedMessage: string;
        AddChatThreadMembers: string;
        AddMemberAndShareChatHistory: string;
        ChatUserResult: string;
        ChatMessageResult: string;
        FilesTabViewResult: string;
        RemoveMigratedChatMembers: string;
        MigratedChatsDetails: string;
        MigratedChatsDetailsV2: string;
        MigratedMessagesDetails: string;
        MigratedMessagesDetailsV2: string;
        UserChatMessage: string;
        UserChatMessageSetting: string;
        Account_Validation: string;
        FetchingUserChatMessage: string;
        MigratedChatsFilesDetails: string;
        ResolvedChatsAttachmentsDetails: string;
        MigratedChatsFilesTabViewDetails: string;
        MigrateChatFilePermission: string;
        ChatFilePermissionResult: string;
        ChatMessageSettings: string;
        ChatMessageSettingsV2: string;
        FetchingUserChats: string;
        FetchingUserChatMessages: string;
        AppDataSyncSettings: string;
        ChatSettings: string;
        UserSettings: string;
        ReplaceAttachmentsResult: string;
        TargetCutoverSettings: string;
    };
    ActionResultsTableName: {
        FetchingUserChats: string;
        FetchingUserChatMessages: string;
        CreateChatThread: string;
        MigrateChatMessage: string;
        MigratePinnedMessage: string;
        AddChatThreadMembers: string;
        RemoveMigratedChatMembers: string;
        MigrateChatFilePermission: string;
    };
    SubActionResultsTableName: {
        ChatUserResult: string;
        ChatMessageResult: string;
        ChatFilePermissionResult: string;
        FilesTabViewResult: string;
    };
    Keys: {
        JobSettings: string[];
        TaskSettings: string[];
        PrivateChatSettings: string[];
        ActionSettings: string[];
        PrivateChatUsersMapping: string[];
        CreateChatThread: string[];
        MigrateChatMessage: string[];
        MigratePinnedMessage: string[];
        AddChatThreadMembers: string[];
        AddMemberAndShareChatHistory: string[];
        ChatUserResult: string[];
        ChatMessageResult: string[];
        FilesTabViewResult: string[];
        MigratedChatsDetails: string[];
        MigratedChatsDetailsV2: string[];
        MigratedMessagesDetailsV2: string[];
        Account_Validation: string[];
        FetchingUserChatMessage: string[];
        RemoveMigratedChatMembers: string[];
        FetchingUserChats: string[];
        FetchingUserChatMessages: string[];
        MigrateChatFilePermission: string[];
        ChatFilePermissionResult: string[];
        MigratedMessagesDetails: string[];
        MigratedChatsFilesDetails: string[];
        ResolvedChatsAttachmentsDetails: string[];
        UserChatMessage: string[];
        UserChatMessageSetting: string[];
        ApplicationUsersMapping: string[];
        NotRequiredUsersMapping: string[];
        ChatMessageSettings: string[];
        ChatMessageSettingsV2: string[];
        AppDataSyncSettings: string[];
        ChatSettings: string[];
        UserSettings: string[];
        ReplaceAttachmentsResult: string[];
    };
};
export declare const UserSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const CreateChatThread: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigrateChatMessage: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const AddChatThreadMembers: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatMessageResult: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const FilesTabViewResult: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratePinnedMessage: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatUserResult: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const AllTasksResults: {
    Columns: string[];
    IndexColumns: string[];
    TableName: string;
};
export declare const AllTasksResultsSummary: {
    Columns: string[];
    TableName: string;
};
export declare const Teams_AllTasksResults: {
    Columns: string[];
    ObjectColumns: any[];
    IndexColumns: string[];
    TableName: string;
};
export declare const Teams_AllTasksResultsSummary: {
    Columns: string[];
    ObjectColumns: string[];
    TableName: string;
};
export declare const SharePoint_AllTasksResults: {
    Columns: string[];
    ObjectColumns: any[];
    IndexColumns: string[];
    TableName: string;
};
export declare const SharePoint_AllTasksResultsSummary: {
    Columns: string[];
    ObjectColumns: string[];
    TableName: string;
};
export declare const UsersMapping: {
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const JobSettings: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const JobSettingsV2: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const PrivateChatSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const PrivateChatUsersMapping: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratedChatsDetails: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratedChatsDetailsV2: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatMessageSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatMessageSettingsV2: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratedMessagesDetails: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratedMessagesDetailsV2: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const UserChatMessage: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const UserChatMessageSetting: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const Account_Validation: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const FetchingUserChatMessage: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const SourceUserChats: {
    Columns: string[];
    IndexedColumns: string[];
    TableName: string;
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key?: undefined;
    } | {
        Value: string;
        Type: string;
        Key: string;
    })[];
};
export declare const FetchingUserChats: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const FetchingUserChatMessages: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const StreamM365Group: {
    Columns: string[];
    Keys: string[];
    IndexColumns: string[];
};
export declare const StreamVideos: {
    Columns: string[];
    Keys: string[];
    IndexColumns: string[];
};
export declare const StreamChannelVideosReport: {
    Columns: string[];
    Keys: string[];
    IndexColumns: string[];
};
export declare const StreamUserVideosReport: {
    Columns: string[];
    Keys: string[];
    IndexColumns: string[];
};
export declare const StreamGroupVideosReport: {
    Columns: string[];
    Keys: string[];
    IndexColumns: string[];
};
export declare const ApplicationUsersMapping: {
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const NotRequiredUsersMapping: {
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const NotRequiredGroupsMapping: {
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationGroupsMapping: {
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const MigratedChatsFilesDetails: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ResolvedChatsAttachmentsDetails: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const MigratedChatsFilesTabViewDetails: {
    Columns: string[];
};
export declare const MigrateChatFilePermission: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ChatFilePermissionResult: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const ReplaceAttachmentsResult: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const SourceTenantUsers: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TargetTenantUsers: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantTeams: {
    SourceTeamsTableName: string;
    TargetTeamsTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantGroups: {
    SourceGroupsTableName: string;
    TargetGroupsTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantPlans: {
    SourcePlansTableName: string;
    TargetPlansTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantPlannerPremiumProjects: {
    SourceProjectsTableName: string;
    TargetProjectsTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantStream: {
    SourceStreamTableName: string;
    TargetStreamTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantStreamVideo: {
    SourceStreamVideosInfoTableName: string;
    TargetStreamTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantYammerNetwork: {
    SourceYammerTableName: string;
    TargetYammerTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantYammerNetworkUsers: {
    SourceYammerTableName: string;
    TargetYammerTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantYammerNetworkGroups: {
    SourceYammerTableName: string;
    TargetYammerTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const SharePointAssociatedReportsData: {
    SourceTableName: string;
    TargetTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const MigratedTargetChats: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const ApplicationTenantSites: {
    SourceSitesTableName: string;
    TargetSitesTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const SourceTargetSubSites: {
    SourceSubSitesTableName: string;
    TargetSubSitesTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamAssignmentReports: {
    SrcTableName: string;
    TrgtTableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const SiteListsTable: {
    SourceTenantSiteLists: string;
    TargetTenantSiteLists: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const CurrentPopupReportRecords: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamsAssociatedPlansReports: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamsChannelsReports: {
    SourceTeamsChannelsReports: string;
    TargetTeamsChannelsReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamsPrivateChannelsReports: {
    SourceTeamsPrivateChannelsReports: string;
    TargetTeamsPrivateChannelsReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamsSharedChannelsReports: {
    SourceTeamsSharedChannelsReports: string;
    TargetTeamsSharedChannelsReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const GroupsandTeamsUsersReports: {
    SourceGroupsandTeamsUsersReports: string;
    TargetGroupsandTeamsUsersReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const PrivateChannelUsersReports: {
    SourcePrivateChannelUsersReports: string;
    TargetPrivateChannelUsersReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const TeamsChannelTabsReports: {
    SourceTeamsChannelTabsReports: string;
    TargetTeamsChannelTabsReports: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const AppDataSyncSettings: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const Plans_CommonDB: {
    TableName: string;
    Columns: string[];
    Keys: string[];
    IndexedColumns: string[];
};
export declare const Columns: {
    JobSettings: string[];
    TaskSettings: string[];
    ActionTaskSettings: string[];
    PrivateChatSettings: string[];
    ActionSettings: string[];
    PrivateChatUsersMapping: string[];
    CreateChatThread: string[];
    MigrateChatMessage: string[];
    MigratePinnedMessage: string[];
    AddChatThreadMembers: string[];
    AddMemberAndShareChatHistory: string[];
    ChatMessageResult: string[];
    FilesTabViewResult: string[];
    ChatUserResult: string[];
    RemoveMigratedChatMembers: string[];
    MigratedChatsDetails: string[];
    MigratedChatsDetailsV2: string[];
    MigratedMessagesDetails: string[];
    MigratedMessagesDetailsV2: string[];
    UserChatMessage: string[];
    UserChatMessageSetting: string[];
    Account_Validation: string[];
    FetchingUserChatMessage: string[];
    UsersMapping: string[];
    ApplicationUsersMapping: string[];
    NotRequiredUsersMapping: string[];
    ApplicationGroupsMapping: string[];
    MigratedChatsFilesDetails: string[];
    ResolvedChatsAttachmentsDetails: string[];
    MigratedChatsFilesTabViewDetails: string[];
    MigrateChatFilePermission: string[];
    ChatFilePermissionResult: string[];
    SourceTenantUsers: string[];
    TargetTenantUsers: string[];
    AppDataUsers: string[];
    ChatMessageSettings: string[];
    ChatMessageSettingsV2: string[];
    FetchingUserChatMessages: string[];
    FetchingUserChats: string[];
    SourceUserChats: string[];
    AppDataSyncSettings: string[];
    ChatSettings: string[];
    UserSettings: string[];
    AllTasksResults: string[];
};
export declare const IndexColumns: {
    JobSettings: string[];
    PrivateChatSettings: string[];
    ActionSettings: string[];
    PrivateChatUsersMapping: string[];
    CreateChatThread: string[];
    MigrateChatMessage: string[];
    MigratePinnedMessage: string[];
    AddChatThreadMembers: string[];
    AddMemberAndShareChatHistory: string[];
    ChatMessageResult: string[];
    FilesTabViewResult: string[];
    ChatUserResult: string[];
    RemoveMigratedChatMembers: string[];
    MigratedChatsDetails: string[];
    MigratedChatsDetailsV2: string[];
    MigratedMessagesDetails: string[];
    MigratedMessagesDetailsV2: string[];
    UserChatMessage: string[];
    UserChatMessageSetting: string[];
    Account_Validation: string[];
    FetchingUserChatMessage: string[];
    UsersMapping: string[];
    ApplicationUsersMapping: string[];
    NotRequiredUsersMapping: string[];
    ApplicationGroupsMapping: string[];
    MigratedChatsFilesDetails: string[];
    ResolvedChatsAttachmentsDetails: string[];
    MigrateChatFilePermission: string[];
    ChatFilePermissionResult: string[];
    SourceTenantUsers: string[];
    TargetTenantUsers: string[];
    ChatMessageSettings: string[];
    ChatMessageSettingsV2: string[];
    FetchingUserChatMessages: string[];
    FetchingUserChats: string[];
    AppDataSyncSettings: string[];
    ChatSettings: string[];
    UserSettings: string[];
};
export declare const StreamMigrationTableName: {
    Stream_ActionResults: string;
    StreamVideoResult: string;
    StreamUsersMapping: string;
    StreamSettings: string;
    StreamChannelSettings: string;
    GroupUserResult: string;
};
export declare const StreamIndexedColumns: {
    [StreamMigrationTableName.StreamChannelSettings]: string[];
    [StreamMigrationTableName.Stream_ActionResults]: string[];
    [StreamMigrationTableName.StreamVideoResult]: string[];
    [StreamMigrationTableName.GroupUserResult]: string[];
    [StreamMigrationTableName.StreamSettings]: string[];
    StreamGroupIndexedColumns: string[];
    StreamGroupActionIndexedColumns: string[];
};
export declare const StreamTableColumns: {
    [StreamMigrationTableName.Stream_ActionResults]: {
        Value: string;
        Type: string;
    }[];
    [StreamMigrationTableName.GroupUserResult]: {
        Value: string;
        Type: string;
    }[];
    [StreamMigrationTableName.StreamSettings]: {
        Value: string;
        Type: string;
    }[];
    [StreamMigrationTableName.StreamVideoResult]: {
        Value: string;
        Type: string;
    }[];
    [StreamMigrationTableName.StreamChannelSettings]: {
        Value: string;
        Type: string;
    }[];
    [StreamMigrationTableName.StreamUsersMapping]: {
        Value: string;
        Type: string;
    }[];
    JobSettings: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
    StreamGroupTableColumns: {
        Value: string;
        Type: string;
    }[];
    StreamChannelTableColumns: {
        Value: string;
        Type: string;
    }[];
};
export declare const StreamActionConstants: {
    GroupActions: string[];
    ChannelActions: string[];
};
export declare const TeamMigrationTableName: {
    TeamSettigs: string;
    ChannelSettings: string;
    TabSettings: string;
    Team_ActionResults: string;
    Channel_ActionResults: string;
    GroupUsersResult: string;
    PrivateChannelUsersResult: string;
    FilesResult: string;
    ClassMaterialsFilesResult: string;
    MigrateWikiTab: string;
    WikiResult: string;
    MigrateOfficeTabs: string;
    MigrateWhiteBoardTab: string;
    ConversationResult: string;
    TeamOneNoteActionResult: string;
    TeamOneNoteSectionResult: string;
    TeamOneNotePageResult: string;
    TeamPlannerTabActionResult: string;
    PlannerResults: string;
    ClassAssignmentActionResults: string;
    ClassAssignmentSubActionResults: string;
    ClassAssignmentSubmissionSubActionResults: string;
    ClassAssignmentResourceResults: string;
    ClassResourceResults: string;
    SharedChannelUsersResult: string;
    TeamsOnenoteSharepointTaskSettings: string;
    Teams_SharepointSiteSettings: string;
    TeamsGroupMailBoxJobSettings: string;
    TeamsSitesInfo: string;
    ClassModuleActionResults: string;
    ClassModuleSubActionResults: string;
    ClassModuleResourcesResults: string;
    ClassInlineImageResults: string;
    MigratedTeamsData: string;
    MigratedChannelsData: string;
    MigratedTeamFiles: string;
    Teams_SharePointSiteData: string;
    TeamOneNoteData: string;
    TeamsChannelOneNoteData: string;
    SharePointListMapping: string;
    TeamTaskInfo: string;
    TeamsChannelMapping: string;
};
export declare const TeamMigrationTableColumns: {
    TeamSettings: string[];
    Team_ChannelSettings: string[];
    Team_TabSettings: string[];
    Team_ActionResults: string[];
    Channel_ActionResults: string[];
    Team_GroupUsersResult: string[];
    PrivateChannelUsersResult: string[];
    SharedChannelUsersResult: string[];
    FilesResult: string[];
    ClassMaterialsFilesResult: string[];
    MigrateWikiTab: string[];
    WikiResult: string[];
    MigrateOfficeTabs: string[];
    ConversationResult: string[];
    TeamOneNoteActionResult: string[];
    TeamOneNoteSectionResult: string[];
    TeamOneNotePageResult: string[];
    TeamPlannerTabActionResult: string[];
    PlannerResults: string[];
    ClassAssignmentActionResults: string[];
    ClassAssignmentSubActionResults: string[];
    ClassAssignmentSubmissionSubActionResults: string[];
    ClassAssignmentResourceResults: string[];
    ClassResourceResults: string[];
    MigrateWhiteBoardTab: string[];
    TeamOneNoteData: string[];
    TeamsChannelOneNoteData: string[];
    TeamsOnenoteSharepointTaskSettings: string[];
    Teams_SharepointSiteSettings: string[];
    TeamsGroupMailBoxJobSettings: string[];
    TeamsSitesInfo: string[];
    ClassModuleActionResults: string[];
    ClassModuleSubActionResults: string[];
    ClassModuleResourcesResults: string[];
    ClassInlineImageResults: string[];
    MigratedTeamsData: string[];
    MigratedChannelsData: string[];
    MigratedTeamFiles: string[];
    Teams_SharePointSiteData: string[];
    SharePointListMapping: string[];
    TeamTaskInfo: string[];
    TeamsChannelMapping: string[];
};
export declare const TeamIndexedColumns: {
    JobSettings: string[];
    TeamSettings: string[];
    Team_ChannelSettings: string[];
    Team_TabSettings: string[];
    Team_ActionResults: string[];
    Team_GroupUsersResult: string[];
    Channel_ActionResults: string[];
    PrivateChannelUsersResult: string[];
    SharedChannelUsersResult: string[];
    FilesResult: string[];
    ClassMaterialsFilesResult: string[];
    MigrateWikiTab: string[];
    WikiResult: string[];
    MigrateOfficeTabs: string[];
    ConversationResult: string[];
    TeamOneNoteActionResult: string[];
    TeamOneNoteSectionResult: string[];
    TeamOneNotePageResult: string[];
    TeamPlannerTabActionResult: string[];
    PlannerResults: string[];
    MigratedTeamsData: string[];
    MigratedTeamFiles: string[];
    MigratedChannelsData: string[];
    TeamOneNoteData: string[];
    TeamsChannelOneNoteData: string[];
    Teams_SharePointSiteData: string[];
    TeamsChannelMapping: string[];
    ClassAssignmentActionResults: string[];
    ClassAssignmentSubActionResults: string[];
    ClassAssignmentSubmissionSubActionResults: string[];
    ClassAssignmentResourceResults: string[];
    ClassResourceResults: string[];
    MigrateWhiteBoardTab: string[];
    TeamsOnenoteSharepointTaskSettings: string[];
    Teams_SharepointSiteSettings: string[];
    TeamsGroupMailBoxJobSettings: string[];
    TeamsSitesInfo: string[];
    ClassModuleActionResults: string[];
    ClassModuleSubActionResults: string[];
    ClassModuleResourcesResults: string[];
    ClassInlineImageResults: string[];
    SharePointListMapping: string[];
    TeamTaskInfo: string[];
};
export declare const TeamMigrationActionTableName: {
    Team_ActionResults: string;
    Channel_ActionResults: string;
    MigrateWikiTab: string;
    TeamOneNoteActionResult: string;
    TeamPlannerTabActionResult: string;
    ClassAssignmentActionResults: string;
    MigrateOfficeTabs: string;
    MigrateWhiteBoardTab: string;
    ClassModuleActionResults: string;
};
export declare const TeamMigrationSubActionTableName: {
    Name: string;
    Key: string;
}[];
export declare const TeamMigrationSummaryColumns: {
    Team_ActionResults: any[];
    Channel_ActionResults: any[];
    MigrateWikiTab: any[];
    TeamOneNoteActionResult: string[];
    TeamPlannerTabActionResult: string[];
    ClassAssignmentActionResults: string[];
    MigrateOfficeTabs: any[];
    MigrateWhiteBoardTab: any[];
    ClassModuleActionResults: string[];
    Team_GroupUsersResult: string[];
    PrivateChannelUsersResult: string[];
    SharedChannelUsersResult: string[];
    FilesResult: string[];
    ClassMaterialsFilesResult: string[];
    WikiResult: any[];
    ConversationResult: string[];
    TeamOneNoteSectionResult: string[];
    PlannerResults: string[];
    ClassAssignmentSubActionResults: string[];
    ClassAssignmentSubmissionSubActionResults: string[];
    ClassAssignmentResourceResults: any[];
    ClassResourceResults: string[];
    TeamsOnenoteSharepointTaskSettings: any[];
    Teams_SharepointSiteSettings: any[];
    ClassModuleSubActionResults: string[];
    ClassModuleResourcesResults: string[];
};
export declare const SPMigrationTableName: {
    SharePointSettings: string;
    ListSettings: string;
    LibrarySettings: string;
    SiteActionResults: string;
    ListActionResults: string;
    LibraryActionResults: string;
    GroupUsersResult: string;
    SitePermissionResult: string;
    SiteSecurityGroupResult: string;
    ContentTypeResult: string;
    ListPermissionResult: string;
    ListItemResult: string;
    DocumentPermissionResult: string;
    LibraryFilesResult: string;
    SitePagesResult: string;
    TermGroupResults: string;
    TermSet_TermsResults: string;
    TermSet_ActionResults: string;
};
export declare const SPMigrationTableColumns: {
    SharePointSiteSettings: string[];
    SharePoint_LibrarySettings: string[];
    SharePoint_ListSettings: string[];
    Site_ActionResults: string[];
    List_ActionResults: string[];
    Library_ActionResults: string[];
    SharePoint_GroupUsersResult: string[];
    SitePermissionResult: string[];
    SiteSecurityGroupResult: string[];
    ContentTypeResult: string[];
    ListPermissionResult: string[];
    ListItemResult: string[];
    DocumentPermissionResult: string[];
    LibraryFilesResult: string[];
    SitePagesResult: string[];
    TermGroupResults: string[];
    TermSet_TermsResults: string[];
    TermSet_ActionResults: string[];
    MigratedSP_LibraryFiles: string[];
    MigratedSP_ListItems: string[];
    MigratedSP_WebParts: string[];
    SpDocumentMigration: string[];
    SpListMigration: string[];
    SpWebpartMigration: string[];
};
export declare const SPMigrationIndexedColumns: {
    SharePointSiteSettings: string[];
    SharePoint_LibrarySettings: string[];
    SharePoint_ListSettings: string[];
    Site_ActionResults: string[];
    List_ActionResults: string[];
    Library_ActionResults: string[];
    SharePoint_GroupUsersResult: string[];
    SitePermissionResult: string[];
    SiteSecurityGroupResult: string[];
    ContentTypeResult: string[];
    ListPermissionResult: string[];
    ListItemResult: string[];
    DocumentPermissionResult: string[];
    LibraryFilesResult: string[];
    SitePagesResult: string[];
    TermGroupResults: string[];
    TermSet_TermsResults: string[];
    TermSet_ActionResults: string[];
};
export declare const SPMigrationActionTableName: {
    SiteActionResults: string;
    ListActionResults: string;
    LibraryActionResults: string;
    TermSet_ActionResults: string;
};
export declare const SPMigrationSubActionTableName: {
    Name: string;
    Key: string[];
}[];
export declare const SPMigrationSummaryColumns: {
    Site_ActionResults: any[];
    List_ActionResults: string[];
    Library_ActionResults: string[];
    SharePoint_GroupUsersResult: string[];
    SitePermissionResult: string[];
    SiteSecurityGroupResult: string[];
    ContentTypeResult: string[];
    ListPermissionResult: string[];
    ListItemResult: string[];
    DocumentPermissionResult: string[];
    LibraryFilesResult: string[];
    SitePagesResult: string[];
    TermGroupResults: string[];
    TermSet_TermsResults: string[];
    TermSet_ActionResults: string[];
};
export declare const StreamonSharePointMigrationTableName: {
    JobSettings: string;
    StreamSettings: string;
    StreamChannelSettings: string;
    StreamActionResults: string;
    StreamGroupUserResults: string;
    StreamVideoResults: string;
};
export declare const StreamonSharePointTableColumns: {
    StreamSettings: string[];
    StreamChannelSettings: string[];
    StreamActionResults: string[];
    StreamGroupUserResults: string[];
    StreamVideoResults: string[];
};
export declare const StreamonSharePointTableIndexedColumns: {
    StreamSettings: string[];
    StreamChannelSettings: string[];
    StreamActionResults: string[];
    StreamGroupUserResults: string[];
    StreamVideoResults: string[];
};
export declare const YammerMigrationTableName: {
    JobSettings: string;
    YammerFilesResult: string;
    YammerVivaFilesResult: string;
    YammerNetworkGroupResult: string;
    YammerUsersMapping: string;
    YammerExportResult: string;
    YammerGroupUserResult: string;
    YammerMessageMetadataResult_GetUserInfo: string;
    YammerMessageMetadataResult_MigrateUserBestReply: string;
    YammerMessageResult: string;
    YammerMessageDetailResult: string;
    YammerExportCCResult: string;
    YammerFileDetailResult: string;
    YammerNetworkSettings: string;
    YammerGroupSettings: string;
    YammerGroupSettingsV2: string;
    YammerNetworkUsersMapping: string;
    YammerNetworkUserResult: string;
    YammerTopicMessageResult: string;
    Yammer_ActionResults: string;
    Yammer_NetworkGroups: string;
    Yammer_NetworkGroupMembers: string;
    YammerExportFilesResult: string;
    ExportNetworkGroup_ActionResult: string;
    YammerExportMessageResult: string;
    YammerExportMessageDetails: string;
    ExportTopicsMessages: string;
    ExportBestReply: string;
    YammerExportTopicMessageResult: string;
    YammerExportCommonResult: string;
    YammerGroupMessages: string;
    YammerGroupReferences: string;
    ExportYammerGroupMessage: string;
    MigrateYammerGroupMessages: string;
    YammerNetworkUserTokens: string;
    ExportMessageUserInfo: string;
};
export declare const YammerUpdateTableName: {
    MigrateYammerGroupMessages: string;
    YammerGroupSettings: string;
    YammerGroupUserResult: string;
    YammerMessageMetadataResult_GetUserInfo: string;
    YammerMessageMetadataResult_MigrateUserBestReply: string;
    YammerNetworkSettings: string;
    YammerVivaFilesResult: string;
    Yammer_ActionResults: string;
};
export declare const YammerTableColumns: {
    [YammerMigrationTableName.Yammer_ActionResults]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerFilesResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerVivaFilesResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerNetworkGroupResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerUsersMapping]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportCommonResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerGroupUserResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerMessageResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerMessageDetailResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportCCResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerFileDetailResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerNetworkSettings]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerGroupSettings]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerGroupSettingsV2]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerNetworkUsersMapping]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerNetworkUserResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerTopicMessageResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerMessageMetadataResult_GetUserInfo]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerMessageMetadataResult_MigrateUserBestReply]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.Yammer_NetworkGroups]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.Yammer_NetworkGroupMembers]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.ExportNetworkGroup_ActionResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportFilesResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportMessageResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportMessageDetails]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.ExportTopicsMessages]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.ExportBestReply]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportTopicMessageResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerExportCommonResult]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerGroupMessages]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.YammerGroupReferences]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.MigrateYammerGroupMessages]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.ExportYammerGroupMessage]: {
        Value: string;
        Type: string;
    }[];
    [YammerMigrationTableName.ExportMessageUserInfo]: {
        Value: string;
        Type: string;
    }[];
    JobSettings: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const YammerIndexedColumns: {
    [YammerMigrationTableName.YammerFilesResult]: string[];
    [YammerMigrationTableName.YammerVivaFilesResult]: string[];
    [YammerMigrationTableName.YammerNetworkGroupResult]: string[];
    [YammerMigrationTableName.YammerUsersMapping]: string[];
    [YammerMigrationTableName.YammerExportResult]: string[];
    [YammerMigrationTableName.YammerExportCommonResult]: string[];
    [YammerMigrationTableName.YammerGroupUserResult]: string[];
    [YammerMigrationTableName.YammerMessageMetadataResult_GetUserInfo]: string[];
    [YammerMigrationTableName.YammerMessageMetadataResult_MigrateUserBestReply]: string[];
    [YammerMigrationTableName.YammerMessageResult]: string[];
    [YammerMigrationTableName.YammerMessageDetailResult]: string[];
    [YammerMigrationTableName.YammerExportCCResult]: string[];
    [YammerMigrationTableName.YammerFileDetailResult]: string[];
    [YammerMigrationTableName.Yammer_ActionResults]: string[];
    [YammerMigrationTableName.YammerNetworkSettings]: string[];
    [YammerMigrationTableName.YammerGroupSettings]: string[];
    [YammerMigrationTableName.YammerGroupSettingsV2]: string[];
    [YammerMigrationTableName.YammerNetworkUsersMapping]: string[];
    [YammerMigrationTableName.YammerNetworkUserResult]: string[];
    [YammerMigrationTableName.YammerTopicMessageResult]: string[];
    [YammerMigrationTableName.Yammer_NetworkGroups]: string[];
    [YammerMigrationTableName.Yammer_NetworkGroupMembers]: string[];
    [YammerMigrationTableName.YammerExportFilesResult]: string[];
    [YammerMigrationTableName.ExportNetworkGroup_ActionResult]: string[];
    [YammerMigrationTableName.YammerExportMessageResult]: string[];
    [YammerMigrationTableName.YammerExportMessageDetails]: string[];
    [YammerMigrationTableName.ExportTopicsMessages]: string[];
    [YammerMigrationTableName.ExportBestReply]: string[];
    [YammerMigrationTableName.YammerExportTopicMessageResult]: string[];
    [YammerMigrationTableName.YammerExportCommonResult]: string[];
    [YammerMigrationTableName.YammerGroupMessages]: string[];
    [YammerMigrationTableName.YammerGroupReferences]: string[];
    [YammerMigrationTableName.MigrateYammerGroupMessages]: string[];
    [YammerMigrationTableName.ExportMessageUserInfo]: string[];
    YammerExportNetworkUserResultColumns: string[];
    YammerAllGroupSettings: string[];
    YammerGroupActionIndexedColumns: string[];
};
export declare const GroupAndPlan: {
    TableNames: {
        GroupSettings: string;
        Group_PlanSettings: string;
        Group_TabSettings: string;
        GroupActionResults: string;
        MigratePlannerAndTab: string;
        GroupUsersResults: string;
        GroupMailMigration: string;
        PlannerResults: string;
        PremiumPlannerResults: string;
        PlannerPremiumMapping: string;
        PremiumTaskActionDetails: string;
        PremiumTaskAssignmentHistory: string;
    };
    Keys: {
        GroupSettings: string[];
        Group_PlanSettings: string[];
        Group_TabSettings: string[];
        GroupActionResults: string[];
        MigratePlannerAndTab: string[];
        GroupUsersResults: string[];
        GroupMailMigration: string[];
        PlannerResults: string[];
        PremiumPlannerResults: string[];
        PlannerPremiumMapping: string[];
        PremiumTaskActionDetails: string[];
        PremiumTaskAssignmentHistory: string[];
    };
};
export declare const GroupAndPlanTableColumns: {
    JobSettings: string[];
    GroupSettings: string[];
    Group_PlanSettings: string[];
    Group_TabSettings: string[];
    GroupActionResults: string[];
    MigratePlannerAndTab: string[];
    GroupUsersResults: string[];
    GroupMailMigration: string[];
    PlannerResults: string[];
    PremiumPlannerResults: string[];
    PlannerPremiumMapping: string[];
    PremiumTaskActionDetails: string[];
    PremiumTaskAssignmentHistory: string[];
};
export declare const OneDriveJob: {
    TableNames: {
        OneDriveSettings: string;
        OneDriveActionResults: string;
        MigrateOneNoteDriveFile: string;
        OneDriveFilesResults: string;
        WhiteBoardsFilesResults: string;
        DriveOneNoteFilesResults: string;
        DriveOneNotePageResults: string;
    };
    Keys: {
        OneDriveSettings: string[];
        OneDriveActionResults: string[];
        MigrateOneNoteDriveFile: string[];
        OneDriveFilesResults: string[];
        WhiteBoardsFilesResults: string[];
        DriveOneNoteFilesResults: string[];
        DriveOneNotePageResults: string[];
    };
};
export declare const OneDriveJobTableColumns: {
    JobSettings: string[];
    OneDriveSettings: string[];
    OneDriveActionResults: string[];
    MigrateOneNoteDriveFile: string[];
    OneDriveFilesResults: string[];
    WhiteBoardsFilesResults: string[];
    DriveOneNoteFilesResults: string[];
    DriveOneNotePageResults: string[];
};
export declare const Apps4ProMigrationManagerRunningVMs: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const AppDataDBPath: {
    SourceTenantUsers: string;
    TargetTenantUsers: string;
    SourceTenantTeams: string;
    TargetTenantTeams: string;
    SourceTenantSites: string;
    TargetTenantSites: string;
};
export declare const TaskSettingsV2: {
    Columns: string[];
    IndexedColumns: string[];
    ColumnsObj: ({
        Value: string;
        Type: string;
        Key: string;
    } | {
        Value: string;
        Type: string;
        Key?: undefined;
    })[];
};
export declare const CutOverSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const CutOverSettings1: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const CutOverTargetSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const AzureTableStorageSettings: {
    Columns: string[];
    IndexedColumns: string[];
};
export declare const TableNameByAction: {
    FetchingUserChats: string;
    FetchingUserChatMessages: string;
    CreateChatThread: string;
    MigrateChatMessage: string;
    MigratePinnedMessage: string;
    AddChatThreadMembers: string;
    MigrateChatFilePermission: string;
    AddFilePermission: string;
    AddChatMember: string;
    AddMemberAndShareChatHistory: string;
    PostChatMessage: string;
};
export declare const TeamsTableNameByAction: {
    AddGroupUsers: string;
    AddGroupUser: string;
    AddPrivateChannelUsers: string;
    AddPrivateChannelUser: string;
    AddSharedChannelUsers: string;
    AddSharedChannelUser: string;
    MigrateFilesTab: string;
    MigrateFile: string;
    GetTeamOneNotes: string;
    MigrateOneNoteFile: string;
    MigrateOneNoteFolder: string;
    MigrateOneNoteTab: string;
    MigratePlannerTab: string;
    MigrateTask: string;
    ValidateTeamTask: string;
    CreateSharePointTask: string;
    SiteSettings: string;
    MigrateWordTab: string;
    MigrateExcelTab: string;
    MigratePPTTab: string;
    MigratePDFTab: string;
    MigrateWebsiteTab: string;
    MigrateConversations: string;
    MigrateMessage: string;
};
