export declare class YammerUtil {
    static readCsvFromZip(filename: any, network_id: any, user_id?: any, job_id?: any, migrationResult?: any): Promise<void>;
    static readContentFromZip(filePath: any, filename: any, migrationResult?: any, network_id?: any, job_id?: any): Promise<void>;
    static convertCsvFileContentToJSON(csvContent: any, filename: any, migrationResult?: any, networkId?: any, job_id?: any): Promise<any>;
}
export declare const Constants4Yammer: {
    YammerApiUrlV1: string;
    YammerApiUrlV2: string;
    VivaEngageApiUrl: string;
    StorageTypes: {
        sharepoint: string;
        azure: string;
    };
    Message_Types: {
        announcement: string;
        poll: string;
        praise: string;
        normal: string;
        question: string;
        system: string;
        update: string;
        article: string;
    };
    network_types: {
        internal: string;
        external: string;
    };
    ExportNetworkDataBefore: number;
    MigrationStatusDir: string;
    MessageFrequencyDays: number;
    ExportInfo: {
        unit: string;
        count: number;
    };
};
export declare const YammerSettings: {
    source: string;
    target: string;
    GraphToken: string;
    SPRestToken: string;
    MySpRestToken: string;
    consumer_key: string;
    userMapping: {
        170232078336: number;
        803397509120: number;
        170249281536: number;
        819497394176: number;
        823355621376: number;
        865165180928: number;
        170249641984: number;
        170249265152: number;
    };
    __dirname: string;
    sourceSPRootSite: string;
    targetSPRootSite: string;
    sourcePersonalRootSite: string;
    targetPersonalRootSite: string;
    sourceAccount: string;
    targetAccount: string;
    sourceTenantName: string;
    targetTenantName: string;
    dirContainsMultipleNw: boolean;
    ExternalNetworkMapping: {
        38547398656: number;
    };
    m365_native_mode: boolean;
    CreateExternalGroupAsInternal: boolean;
};
export declare class ActionResults {
    SourceNetworkId: string;
    SourceNetwork: string;
    TargetNetworkId: string;
    TargetNetwork: string;
    SourceGroup: string;
    SourceGroupId: string;
    TargetGroup: string;
    TargetGroupId: string;
    SourceFile: string;
    TargetFile: string;
    TargetFileUrl: string;
    SourceFileId: string;
    TargetFileId: string;
    SourceMessageId: string;
    TargetMessageId: string;
    SourceThreadId: string;
    TargetThreadId: string;
    SourceSenderId: string;
    TargetSenderId: string;
    Action: string;
    Status: string;
    StatusCode: string;
    lastUpdatedTime: string;
}
export declare class ActionResultForAddMember {
    SourceNetworkId: string;
    SourceNetwork: string;
    SourceUserId: string;
    TargetUserId: string;
    SourceEmail: string;
    TargetEmail: string;
    SourceGroupId: string;
    TargetGroupId: string;
    Action: string;
    Status: string;
    StatusCode: string;
    lastUpdatedTime: string;
}
export declare enum StatusCodes {
    SuccessCode = "Success Code",
    ErrorCode = "Error Code",
    ErrorInCreateGroup = "Error In Create Group",
    AlreadyExist = "Already Exist",
    ErrorAddMembersToGroup = "Error Add Members To Group",
    ErrorInUploadFile = "Error In Upload File",
    ErrorInPostMessage = "Error In Post Message",
    ErrorInAddMemeber = "Error In Add Memeber",
    UserNotFound = "User Not Found",
    ErrorInMakeAdmin = "Error In Make Admin",
    FileMissing = "File Missing",
    NotFound = "Not Found",
    InProgressCode = "In Progress Code",
    StoppedCode = "Stopped Code",
    TokenError = "Token Error"
}
export declare enum Actions {
    createGroup = "CreateGroup",
    addMemebersToGroup = "AddMembersToGroup",
    uploadFile = "UploadFile",
    postMessage = "PostMessage",
    migrateGroup = "MigrateGroup",
    addMember = "AddMember",
    makeAdmin = "MakeAdmin"
}
export declare enum status {
    success = "Success",
    failed = "Failed",
    inProgress = "InProgress",
    stopped = "Stopped"
}
export declare enum JsonFileNames {
    groups = "Groups",
    files = "Files",
    messages = "Messages",
    MessageVersions = "MessageVersions",
    groupMemebers = "GroupMembers",
    tags = "Tags"
}
export declare class NetworkInfo {
    SourceNetworkId: string;
    SourceNetworkName: string;
    TargetNetworkId: string;
    TargetNetworkName: string;
    IsSourceInternalNetwork: boolean;
    IsTargetInternalNetwork: boolean;
    NetworkPicOption: string;
    SourceM365NativeMode: boolean;
    SourceNetworkCreated: Date;
    TargetM365NativeMode: boolean;
    TargetNetworkCreated: Date;
    GroupSettings: YammerGroupSetting[];
    UsersMapping: any[];
    YammerExportDateStartFrom: string;
    YammerExportDueEndDate: string;
    YammerMigrationFiles: string;
    JobId: string;
    IncludeConversation: boolean;
}
export declare class YammerGroupSetting {
    GroupPicOption: string;
    GroupType: string;
    IsSourceExternal: false;
    IsTargetExternal: false;
    SourceNetworkType: string;
    TargetNetworkType: string;
    NewGroupName: string;
    SourceGroupEMail: string;
    SourceGroupId: number;
    SourceGroupName: string;
    SourceNetworkName: string;
    TargetGroupId: number;
    TargetGroupName: string;
    TargetNetworkName: string;
    NewGroupSetting?: {
        SourceNetworkType: string;
        TargetNetworkType: string;
        NewGroupDescription: string;
        NewGroupId: string | number;
        NewGroupMail: string;
        NewGroupMembers: {};
        NewGroupName: string;
        NewGroupPrivacy: string;
    };
    IsSourceCompanyGroup: boolean;
    IsTargetCompanyGroup: boolean;
    SourceGroupPrivacy: string;
    TargetGroupPrivacy: string;
    IsNewGroupCreated: boolean;
    IncludeConversation: boolean;
    TargetYammerGroupId: number;
    TargetVivaGroupId: string;
    TargetO365GroupId: string;
    TargetGroupCreatedAt: any;
}
export declare class YammerJobSettings {
    JobName: string;
    JobStatus: string;
    JobCreatedTime: string;
    JobId: string;
    JobLastRunTime: string;
    externalNetworkIncluded: boolean;
    YammerNetworkSettings: NetworkInfo[];
    UsersMapping: any[];
    ActionResults: any[];
}
export declare class YammerNetworkSettings {
    id: number;
    name: string;
    GroupSettings: YGroupSettings[];
}
export declare class YGroupSettings {
    id: number;
    name: string;
    privacy: boolean;
}
export declare class UsersMapping {
    SourceTenantUser: string;
    SourceTenantUserId: string;
    SourceTenantUserMail: string;
    TargetTenantUser: string;
    TargetTenantUserId: string;
    TargetTenantUserMail: string;
}
export declare class CommunityReaction {
    Id?: string;
    createdDateTime?: string;
    likeduser?: string;
    reaction?: string;
    convId?: string;
    msgId?: string;
}
export declare class MessageData {
    body?: string;
    createdTime?: string;
    communityId?: string;
    sender_id?: string;
    mentions?: Array<{
        id: string;
        mentioned: {
            user: {
                id: string;
            };
        };
    }>;
    poll?: any[];
    praises: any[];
    queston?: any;
    title?: string;
    type: string;
    attachments: any[];
}
