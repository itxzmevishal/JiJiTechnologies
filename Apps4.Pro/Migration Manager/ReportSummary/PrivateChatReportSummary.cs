using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Serilog;
using SharepointMigration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace ReportSummary
{
    public class PrivateChatReportSummary
    {
        private static string SourceTenantId = "";
        private static string TargetTenantId = "";
        private static readonly ILogger log = Serilog.Log.ForContext<PrivateChatReportSummary>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(PrivateChatSummary));
        //public string CommonDBPath = "./Apps4Pro_Migration_Manager_DB.db";
        //public const string StreamCommonDBPath = "./AppData/StreamOnSharePoint";
        //public const string StreamCommonDBName = "StreamOnSharePoint_Common_DB.db";
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];

        //public static string appdatapath = "JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
        //public const string PCJobDBPath = "JiJicoreSvc\\MigrationManager_DB\\Jobs_DB";
        //public const string PCMessagesDBPath = "JiJicoreSvc\\MigrationManager_DB\\PrivateChatMessages_DB";
        //public static string PCCommonDBPath = "JiJicoreSvc\\AppData\\PrivateChat\\PrivateChat_Common_DB.db";
        //public static string AppMappingDBPath = "JiJicoreSvc\\AppData\\ApplicationMapping_DB.db";
        //public static string configPath = curPath + "ReportSummary\\Config.json";

        public static string configPath = ".\\ReportSummary\\Config.json";
        public static string appdatapath = "\\AppData\\MigrationManagerSummary.db";
        public const string PCJobDBPath = "\\MigrationManager_DB\\PrivateChatTasks";
        public const string PCMessagesDBPath = "\\MigrationManager_DB\\PrivateChatMessages";
        //public static string PCCommonDBPath = "\\AppData\\PrivateChat\\PrivateChat_Common_DB.db";
        public static string PrivateChat_ChatMessageSettings_DBPath = "AppData/PrivateChat/ChatMessageSettings";
        public static string PrivateChat_MigratedChatsDetails_DBPath = "AppData/PrivateChat/MigratedChatsDetails";
        public static string PrivateChat_MigratedMessagesDetails_DBPath = "AppData/PrivateChat/MigratedMessagesDetails";
        public static string AppMappingDBPath = "\\AppData\\ApplicationMapping_DB.db";

        //public const string StreamCommonDBPath = "./AppData/StreamOnSharePoint";
        //public const string StreamCommonDBName = "StreamOnSharePoint_Common_DB.db";
        //public const string StreamAppDataDBPath = "./AppData";
        //public const string StreamAppDataDBName = "ApplicationTenantData_DB.db";
        //public const string StreamAppMappingDBName = "ApplicationMapping_DB.db";

        //public const string CommonDBPath = "JiJiCoreSvc\\Apps4Pro_Migration_Manager_DB.db";

        public static string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";

        //public const string CommonDBName = "Apps4Pro_Migration_Manager_DB.db";
        public static string siteURL = "";
        public static string sqlCommonDBPath = string.Empty;
        public static string SummaryDBPath = string.Empty;
        public static string sqlSummaryDBPath = string.Empty;
        public static string sqlMigratedChatsDBPath = string.Empty;
        public static string sqlCMSDBPath = string.Empty;
        //public static string sqlAppMappingDBPath = string.Empty;
        //public static string sqlStreamCommonDBPath = string.Empty;
        public static string sqlJobDBPath = string.Empty;
        public static string StorageGraphToken = "migrationTrgtTenant_token";
        public static string StorageGraphSPToken = "migrationTrgtTenant_sp_token";
        public static string SourceSharePointRestAPIToken = "migrationSrcTenant_sp_token";
        public static string TargetSharePointRestAPIToken = "migrationTrgtTenant_sp_token";
        public static string SourceToken = "migrationSrcTenant_token";
        public static string TargetToken = "migrationTrgtTenant_token";
        public static string PrivateChatsInfoFromAllRunningVMs = "PrivateChatsInfoFromAllRunningVMs";
        public static List<string> PrivateChatChatsDetailsListColumns = new List<string> {"AppInstanceName","SourceChatId",
        "SourceUserId",
        // 'JobName',
        "TotalCount",
        "MigratedCount",
        "LastFetchDateTime",
        "Status",
        "SourceUserIds",
        "TargetChatId",
        "JobIds",
        "JobNames",
        "SourceUserName",
        "SourceUserMail",
        "TargetUserId",
        "TargetUserName",
        "TargetUserMail",
        "Details" };

        public static async void GetPrivateChatSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                log.Error("GetPrivateChatSummaryReport Started");
                getProfilePath();
                string TaskSettingsTableName = $"{TableName.TaskSettings}_{SourceTenantId}_{TargetTenantId}";
                //string SummaryDBPath = $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db";
                //string sqlSummaryDBPath = curPath + SummaryDBPath;
                //CamlQuery query = new CamlQuery();
                //query.ViewXml = "<View><RowLimit>2000</RowLimit><Query><Where><And><Eq><FieldRef Name='SourceChatId' /><Value Type='Text'>19:c3cd79cc7cbe4802992bd93b11e1cea7@thread.v2</Value></Eq><And><Eq><FieldRef Name='SourceUserName' /><Value Type='Text'>Remi</Value></Eq><Eq><FieldRef Name='AppInstanceName'/><Value Type='Text'>Sundar Virtual Machine</Value></Eq></And></And></Where></Query></View>";
                //ReportDataSummary reportSummary = new ReportDataSummary();
                //string value = await reportSummary.getReportSummaryFromList("https://m365x111621.sharepoint.com/teams/permission6/", "PrivateChatsInfoFromAllRunningVMs", query);
                List<PrivateChatSummary> PCSummaryData = new List<PrivateChatSummary>();
                //sqlCommonDBPath = curPath + CommonDBPath;
                //sqlAppMappingDBPath = Path.Combine(Path.GetFullPath(StreamAppDataDBPath), StreamAppMappingDBName);
                //sqlStreamCommonDBPath = Path.Combine(Path.GetFullPath(StreamCommonDBPath), StreamCommonDBName);
                Report_DBManager.CreateTables("PrivateChatSummary", sqlSummaryDBPath);
                CommonUtil.migrationStatus.ProgressMsg = "Fetching Migration Jobs";
                string TaskSettingsStr = await Report_DBManager.GetSPDataFromTable("TaskType ='PrivateChat'", TaskSettingsTableName, sqlCommonDBPath);
                List<TaskSettings> _taskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(TaskSettingsStr);
                int i = 1;
                foreach (TaskSettings taskSetting in _taskSettings)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Resolving Jobs " +i+ " of " + _taskSettings.Count;
                        string sqlJobDBName = PCJobDBPath + $"_{SourceTenantId}_{TargetTenantId}\\MigrationTask_{taskSetting.TaskId}.db";
                        sqlJobDBPath = curPath + sqlJobDBName;
                        CommonUtil.migrationStatus.ProgressMsg = "Tasks " + i + " of " + _taskSettings.Count + "Fetching Task Settiings";
                        string PCSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.PrivateChatSettings, sqlJobDBPath);
                        List<PrivateChatSettings> _PCSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(PCSettingsStr);
                        int j = 1;
                        foreach (PrivateChatSettings _PrivateChatSettings in _PCSettings)
                        {
                            try
                            {
                                CommonUtil.migrationStatus.ProgressMsg = "Resolving Tasks " + i + " of " + _taskSettings.Count + "Settings (" +j+ ")";
                                int index = PCSummaryData.FindIndex(data => data.SourceUserId == _PrivateChatSettings.SourceUserId);
                                if (index > -1)
                                {
                                    //PCSummaryData[index].JobNames = PCSummaryData[index].JobNames + "," + taskSetting.JobName;
                                    //PCSummaryData[index].JobIds = PCSummaryData[index].JobIds + "," + taskSetting.JobId;
                                    PCSummaryData[index].MigrationStatus = ((PCSummaryData[index].MigrationStatus == "InProgress" || taskSetting.TaskStatus == "InProgress") ? "InProgress" : ((PCSummaryData[index].MigrationStatus == "Stopped" || taskSetting.TaskStatus == "Stopped") ? "Stopped" : "Completed"));
                                }
                                else
                                {
                                    PrivateChatSummary PCSummary = new PrivateChatSummary();
                                    //PCSummary.JobIds = taskSetting.JobId;
                                    //PCSummary.JobNames = taskSetting.JobName;
                                    PCSummary.MigrationStatus = taskSetting.TaskStatus;
                                    PCSummary.SourceUserId = _PrivateChatSettings.SourceUserId;
                                    PCSummary.SourceUserMail = _PrivateChatSettings.SourceUserMail;
                                    PCSummary.SourceUserName = _PrivateChatSettings.SourceUserName;
                                    //PCSummary.TargetUserId = _PrivateChatSettings.TargetUserId;
                                    //PCSummary.TargetUserMail = _PrivateChatSettings.TargetUserMail;
                                    //PCSummary.TargetUserName = _PrivateChatSettings.TargetUserName;
                                    PCSummaryData.Add(PCSummary);
                                }
                            }
                            catch (Exception error_chatsumary)
                            {
                                log.Error(error_chatsumary,"GetPrivateChatSummary");
                                //throw error_chatsumaryre1;
                            }
                        }
                    }
                    catch (Exception error_chatsumaryre1)
                    {
                        log.Error(error_chatsumaryre1,"GetPrivateChatSummaryReport");
                        //throw error_chatsumaryre1;
                    }
                    i++;
                }
                if (PCSummaryData.Count > 0)
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to DB";
                    var res =  await Report_DBManager.RemoveAllDataFromDB("PrivateChatSummary", sqlSummaryDBPath);
                    //for(int i = 0; i<= PCSummaryData.Count; i+=10000 )
                    //{
                    //    List<PrivateChatSummary> val = new List<PrivateChatSummary>();
                    //    if (PCSummaryData.Count > (i + 10000))
                    //    {
                    //        val = PCSummaryData.GetRange(i, i + 10000);
                    //    }
                    //    else
                    //    {
                    //        val = PCSummaryData.GetRange(i, PCSummaryData.Count);
                    //    }
                    await Report_DBManager.AddRecordsUsingTransaction("PrivateChatSummary", PCSummaryData, sqlSummaryDBPath);
                    //}

                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception error_chatsumaryre)
            {
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                log.Error(error_chatsumaryre,"GetPCSummaryReport");
                throw error_chatsumaryre;
            }

        }
        public static async void GetPrivateChatDetailedSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                log.Error("GetPrivateChatDetailedSummaryReport Started");
                getProfilePath();
                string TaskSettingsTableName = $"{TableName.TaskSettings}_{SourceTenantId}_{TargetTenantId}";
                //log.Error("TaskSettingsTableName" + TaskSettingsTableName);
                List <PrivateChatDetailedSummary> PCSummaryData = new List<PrivateChatDetailedSummary>();

                CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
                sqlCommonDBPath = curPath + CommonDBPath;
                string summaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db";
                var sqlSummaryDBPath = curPath + summaryDBPath;
                var migratedChatsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db";
                sqlMigratedChatsDBPath = curPath + migratedChatsDBPath;
                var cmsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db" : $"\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db";
                sqlCMSDBPath = curPath + cmsDBPath;

                //sqlCommonDBPath = curPath + CommonDBPath;
                //sqlAppMappingDBPath = Path.Combine(Path.GetFullPath(StreamAppDataDBPath), StreamAppMappingDBName);
                //var sqlSummaryDBPath = curPath + $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db"; ;
                //sqlStreamCommonDBPath = Path.Combine(Path.GetFullPath(StreamCommonDBPath), StreamCommonDBName);
                //log.Error("sqlSummaryDBPath" + sqlSummaryDBPath);
                Report_DBManager.CreateTables("PrivateChatDetailedSummary", sqlSummaryDBPath);
                //log.Error("ExtraColumns");
                CommonUtil.migrationStatus.ProgressMsg = "Fetching Jobs ";
                List<string> extraColumns = new List<string> { "SourceTenantId", "TargetTenantId" };
                string TaskSettingsStr = await Report_DBManager.GetSPDataFromTable("TaskType = 'PrivateChat'", TaskSettingsTableName, sqlCommonDBPath, null, extraColumns);
                //log.Error("TaskSettingsStr");
                List<TaskSettings> _taskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(TaskSettingsStr);
                int i = 1;
                foreach (TaskSettings taskSetting in _taskSettings)
                {
                    try
                    {
                        //log.Error("TaskSetting");
                        CommonUtil.migrationStatus.ProgressMsg = "Resolving Jobs " + i + " of " + _taskSettings.Count + "Fetching Private Chat Settings";
                        string sqlJobDBName = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db" : $"\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db";
                        //PCJobDBPath + $"_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db";
                        sqlJobDBPath = curPath + sqlJobDBName;
                        string PCSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.PrivateChatSettings, sqlJobDBPath);
                        List<PrivateChatSettings> _PCSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(PCSettingsStr);
                        int j = 1;
                        foreach (PrivateChatSettings _PrivateChatSettings in _PCSettings)
                        {
                            try
                            {
                                //log.Error("PCSetting");
                                CommonUtil.migrationStatus.ProgressMsg = "Resolving Jobs " + i + " of " + _taskSettings.Count + "Resolving Chats Settings("+j+")";
                                int index = PCSummaryData.FindIndex(data => data.SourceUserId == _PrivateChatSettings.SourceUserId);
                                if (index > -1)
                                {
                                    //PCSummaryData[index].JobNames = PCSummaryData[index].JobNames + "," + taskSetting.JobName;
                                    //PCSummaryData[index].JobIds = PCSummaryData[index].JobIds + "," + taskSetting.JobId;
                                    PCSummaryData[index].MigrationStatus = ((PCSummaryData[index].MigrationStatus == "InProgress" || taskSetting.TaskStatus == "InProgress") ? "InProgress" : ((PCSummaryData[index].MigrationStatus == "Stopped" || taskSetting.TaskStatus == "Stopped") ? "Stopped" : "Completed"));
                                }
                                else
                                {
                                    PrivateChatDetailedSummary PCSummary = new PrivateChatDetailedSummary();
                                    //PCSummary.JobIds = taskSetting.JobId;
                                    //PCSummary.JobNames = taskSetting.JobName;
                                    PCSummary.MigrationStatus = taskSetting.TaskStatus;
                                    PCSummary.SourceUserId = _PrivateChatSettings.SourceUserId;
                                    PCSummary.SourceUserMail = _PrivateChatSettings.SourceUserMail;
                                    PCSummary.SourceUserName = _PrivateChatSettings.SourceUserName;
                                    //PCSummary.TargetUserId = _PrivateChatSettings.TargetUserId;
                                    //PCSummary.TargetUserMail = _PrivateChatSettings.TargetUserMail;
                                    //PCSummary.TargetUserName = _PrivateChatSettings.TargetUserName;
                                    //PCSummary.IncludeDeltaSync = _PrivateChatSettings.IncludeDeltaSync;
                                    //PCSummary.IncludeExternalUserChats = _PrivateChatSettings.IncludeExternalUserChats;
                                    //PCSummary.MergeMessage = _PrivateChatSettings.MergeMessages;
                                    CommonUtil.migrationStatus.ProgressMsg = "Resolving Private Chats Settings(" + j + ") - Fetching Total Chat Message Count Info" ;
                                    string _res1 = await GetTotalChatThreadandMessageCount(taskSetting,_PrivateChatSettings, PCSummary);
                                    CommonUtil.migrationStatus.ProgressMsg = "Resolving Private Chats Settings(" + j + ") - Fetching Migrated Chat Message Count Info";
                                    string _res2 = await GetTotalMigratedChatandMessageCount(taskSetting, _PrivateChatSettings, PCSummary);
                                    //string _res3 = await GetAlreadyMigratedChatsCount(jobSetting, _PrivateChatSettings, PCSummary);
                                    PCSummaryData.Add(PCSummary);
                                }
                            }
                            catch (Exception error_chatdetailssumary)
                            {
                                log.Error(error_chatdetailssumary,"GetPCDetailedSummary");
                                //throw error_chatsumaryre1;
                            }
                        }
                    }
                    catch (Exception error_chatdetailssumaryre)
                    {
                        log.Error(error_chatdetailssumaryre,"GetPCDetailedSummaryreport");
                        //throw error_chatsumaryre1;
                    }

                }
                if (PCSummaryData.Count > 0)
                {
                    long totalMessage = 0;
                    long totalMigMessage = 0;
                    long totalChat = 0;
                    long totalMigChat = 0;
                    PrivateChatDetailedSummary pCSummary = new PrivateChatDetailedSummary();
                    PCSummaryData.ForEach(sData =>
                    {
                        if(sData.TotalChatMessages > 0)
                        {
                            totalMessage += sData.TotalChatMessages;
                        }
                        if (sData.TotalMigratedChatMessages > 0)
                        {
                            totalMigMessage += sData.TotalMigratedChatMessages;
                        }
                        if (sData.TotalChatThreads > 0)
                        {
                            totalChat += sData.TotalChatThreads;
                        }
                        if (sData.TotalMigratedChatThreads > 0)
                        {
                            totalMigChat += sData.TotalMigratedChatThreads;
                        }

                    });
                    pCSummary.SourceUserName = "Overall Summary";
                    pCSummary.SourceUserMail = pCSummary.SourceUserId = "-";
                    pCSummary.TotalChatMessages = totalMessage;
                    pCSummary.TotalChatThreads = totalChat;
                    pCSummary.TotalMigratedChatMessages = totalMigMessage;
                    pCSummary.TotalMigratedChatThreads = totalMigChat;
                    PCSummaryData.Insert(0, pCSummary);
                    CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to DB";
                    var res =  await Report_DBManager.RemoveAllDataFromDB("PrivateChatDetailedSummary", sqlSummaryDBPath);
                    ///{
                    //    List<PrivateChatDetailedSummary> val = new List<PrivateChatDetailedSummary>();
                    //    if (PCSummaryData.Count > (i + 10000))
                    //    {
                    //        val = PCSummaryData.GetRange(i, i + 10000);
                    //    }
                    //    else
                    //    {
                    //        val = PCSummaryData.GetRange(i, PCSummaryData.Count);
                    //    }/for (int i = 0; i <= PCSummaryData.Count; i += 10000)

                    await Report_DBManager.AddRecordsUsingTransaction("PrivateChatDetailedSummary", PCSummaryData, sqlSummaryDBPath);
                    CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to List";
                    UpdateList(PCSummaryData);
                    //}
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception error_chatsumaryre)
            {
                log.Error(error_chatsumaryre,"PrivateCHatDetailed SummaryReport");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                throw error_chatsumaryre;
            }
        }

        public static async void GetMigratedChatsDetailsSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                log.Error("GetMigratedChatsDetailsSummaryReport Started");
                getProfilePath();
                string TaskSettingsTableName = $"{TableName.TaskSettings}_{SourceTenantId}_{TargetTenantId}";
                //log.Error("TaskSettingsTableName" + TaskSettingsTableName);
                List<MigratedChatsDetailsSummary> MigratedChatsSummaryData = new List<MigratedChatsDetailsSummary>();
                //sqlAppMappingDBPath = Path.Combine(Path.GetFullPath(StreamAppDataDBPath), StreamAppMappingDBName);
                //sqlStreamCommonDBPath = Path.Combine(Path.GetFullPath(StreamCommonDBPath), StreamCommonDBName);
                //log.Error("sqlSummaryDBPath" + sqlSummaryDBPath);
                Report_DBManager.CreateTables("MigratedChatsDetailsSummaryV1", sqlSummaryDBPath);
                //log.Error("ExtraColumns");
                CommonUtil.migrationStatus.ProgressMsg = "Fetching Chats ";
                string migratedchatsStr = await Report_DBManager.GetSPDataFromTable("", TableName.MigratedChatsDetails, sqlMigratedChatsDBPath);
                List<MigratedChatDetails> migratedChatsDetails = JsonConvert.DeserializeObject<List<MigratedChatDetails>>(migratedchatsStr);
                if (migratedChatsDetails != null && migratedChatsDetails.Count > 0)
                {
                    foreach (MigratedChatDetails migratedChatDetail in migratedChatsDetails)
                    {
                        MigratedChatsDetailsSummary migratedChat = new MigratedChatsDetailsSummary();
                        migratedChat.SourceChatId = migratedChatDetail.SourceChatId;
                        migratedChat.TargetChatId = migratedChatDetail.TargetChatId;
                        migratedChat.TaskId = migratedChatDetail.SourceUserId;
                        migratedChat.ResourceType = "User";
                        migratedChat.ChatTopic = migratedChatDetail.ChatTopic;
                        migratedChat.ChatType = migratedChatDetail.ChatType;
                        migratedChat.SourceChatLink = "https://teams.microsoft.com/l/message/" + migratedChatDetail.SourceChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D";
                        migratedChat.TargetChatLink = "https://teams.microsoft.com/l/message/" + migratedChatDetail.TargetChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D";
                        migratedChat.TotalMigratedChatMessages = migratedChatDetail.TotalMigratedChatMessage;
                        migratedChat.SourceChatMemberIds = GetMemberInfoStr(migratedChatDetail.Members, "Source","Id");
                        migratedChat.SourceChatMemberNames = GetMemberInfoStr(migratedChatDetail.Members, "Source", "Name");
                        migratedChat.SourceChatMemberEmails = GetMemberInfoStr(migratedChatDetail.Members, "Source", "Email");
                        migratedChat.TargetChatMemberIds = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Id");
                        migratedChat.TargetChatMemberNames = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Name");
                        migratedChat.TargetChatMemberEmails = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Email");
                        MigratedChatsSummaryData.Add(migratedChat);
                        
                    }
                    if(MigratedChatsSummaryData != null && MigratedChatsSummaryData.Count > 0)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Fetching Chats Messages Counts";
                        string chatMessageSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.ChatMessageSettings, sqlCMSDBPath);
                        List<ChatMessageSettings> chatMessageSettings = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(chatMessageSettingsStr);
                        if (chatMessageSettings != null && chatMessageSettings.Count > 0)
                        {
                            MigratedChatsSummaryData.ForEach(sData =>
                            {
                                ChatMessageSettings cms = chatMessageSettings.Find(x => x.SourceChatId == sData.SourceChatId);
                                sData.TotalChatMessages = cms != null ? cms.TotalCount : 0;
                            });
                        }
                        var res = await Report_DBManager.RemoveAllDataFromDB("MigratedChatsDetailsSummaryV1", sqlSummaryDBPath);
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data";
                        await Report_DBManager.AddRecordsUsingTransaction("MigratedChatsDetailsSummaryV1", MigratedChatsSummaryData, sqlSummaryDBPath);
                        
                    }

                }
                bool isRemoveOldData = ((MigratedChatsSummaryData != null && MigratedChatsSummaryData.Count > 0) ? false : true);
                GetMigratedChatsSummaryFromV2DB(isRemoveOldData);
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception error_chatsumaryre)
            {
                log.Error(error_chatsumaryre,"MigratedChatsDetailsSummaryReport");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                throw error_chatsumaryre;
            }
        }

        public static string GetMemberInfoStr(string memberInfo, string type, string key)
        {
            string memberStr = "";
            try
            {
                List<MappedMembersInfo> mappedMembersInfo = JsonConvert.DeserializeObject<List<MappedMembersInfo>>(memberInfo);
                foreach (MappedMembersInfo mapMem in mappedMembersInfo)
                {
                    if (type == "Source")
                    {
                        if (key == "Name")
                        {
                            string userName = ((mapMem != null && !string.IsNullOrEmpty(mapMem.SourceUserName)) ? mapMem.SourceUserName : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userName;
                            } else
                            {
                                memberStr = memberStr + "," + userName;
                            }
                        }
                        else if (key == "Email")
                        {
                            string userMail = ((mapMem != null && !string.IsNullOrEmpty(mapMem.SourceUserMail)) ? mapMem.SourceUserMail : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userMail;
                            }
                            else
                            {
                                memberStr = memberStr + "," + userMail;
                            }
                        }
                        else if (key == "Id")
                        {
                            string userId = ((mapMem != null && !string.IsNullOrEmpty(mapMem.SourceUserId)) ? mapMem.SourceUserId : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userId;
                            }
                            else
                            {
                                memberStr = memberStr + "," + userId;
                            }
                        }
                    }
                    else
                    {
                        if (key == "Name")
                        {
                            string userName = ((mapMem != null && !string.IsNullOrEmpty(mapMem.TargetUserName)) ? mapMem.TargetUserName : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userName;
                            }
                            else
                            {
                                memberStr = memberStr + "," + userName;
                            }
                        }
                        else if (key == "Email")
                        {
                            string userEmail = ((mapMem != null && !string.IsNullOrEmpty(mapMem.TargetUserMail)) ? mapMem.TargetUserMail : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userEmail;
                            }
                            else
                            {
                                memberStr = memberStr + "," + userEmail;
                            }
                        }
                        else if (key == "Id")
                        {
                            string userId = ((mapMem != null && !string.IsNullOrEmpty(mapMem.TargetUserId)) ? mapMem.TargetUserId : "");
                            if (string.IsNullOrEmpty(memberStr))
                            {
                                memberStr = userId;
                            }
                            else
                            {
                                memberStr = memberStr + "," + userId;
                            }
                        }
                    }
                }
            } catch(Exception error_getmemstr)
            {
                log.Error(error_getmemstr,"GetMemberInfoStr");
            }
            return memberStr;
        }

        public static async void GetMigratedChatsSummaryFromV2DB(bool isClearData)
        {
            log.Information("GetMigratedChatsSummaryFromV2DB Started");
            List<MigratedChatsDetailsSummary> MigratedChatsSummaryData = new List<MigratedChatsDetailsSummary>();
            try
            {
                getProfilePath();
                string migratedchatsStr = await Report_DBManager.GetSPDataFromTable("", TableName.MigratedChatsDetailsV2, sqlMigratedChatsDBPath);
                List<MigratedChatDetails> migratedChatsDetails = JsonConvert.DeserializeObject<List<MigratedChatDetails>>(migratedchatsStr);
                if (migratedChatsDetails != null && migratedChatsDetails.Count > 0)
                {
                    log.Information("GetMigratedChatsSummaryFromV2DB Started" + migratedChatsDetails.Count.ToString());
                    foreach (MigratedChatDetails migratedChatDetail in migratedChatsDetails)
                    {
                        log.Information("GetMigratedChatsSummaryFromV2DB Started" + migratedChatDetail.SourceChatId);
                        MigratedChatsDetailsSummary migratedChat = new MigratedChatsDetailsSummary();
                        migratedChat.SourceChatId = migratedChatDetail.SourceChatId;
                        migratedChat.TargetChatId = migratedChatDetail.TargetChatId;
                        migratedChat.TaskId = migratedChatDetail.TaskId;
                        migratedChat.ResourceType = "Chat";
                        migratedChat.ChatTopic = migratedChatDetail.ChatTopic;
                        migratedChat.SourceChatLink = "https://teams.microsoft.com/l/message/" + migratedChatDetail.SourceChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D";
                        migratedChat.TargetChatLink = "https://teams.microsoft.com/l/message/" + migratedChatDetail.TargetChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D";
                        migratedChat.TotalMigratedChatMessages = migratedChatDetail.TotalMigratedChatMessage;
                        migratedChat.SourceChatMemberIds = GetMemberInfoStr(migratedChatDetail.Members, "Source", "Id");
                        migratedChat.SourceChatMemberNames = GetMemberInfoStr(migratedChatDetail.Members, "Source", "Name");
                        migratedChat.SourceChatMemberEmails = GetMemberInfoStr(migratedChatDetail.Members, "Source", "Email");
                        migratedChat.TargetChatMemberIds = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Id");
                        migratedChat.TargetChatMemberNames = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Name");
                        migratedChat.TargetChatMemberEmails = GetMemberInfoStr(migratedChatDetail.Members, "Target", "Email");
                        MigratedChatsSummaryData.Add(migratedChat);
                    }
                    if (MigratedChatsSummaryData != null && MigratedChatsSummaryData.Count > 0)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Fetching Chats Messages Counts";
                        string chatMessageSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.ChatMessageSettingsV2, sqlCMSDBPath);
                        List<ChatMessageSettings> chatMessageSettings = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(chatMessageSettingsStr);
                        if (chatMessageSettings != null && chatMessageSettings.Count > 0)
                        {
                            log.Information("chatMessageSettings Count" + chatMessageSettings.Count.ToString());
                            MigratedChatsSummaryData.ForEach(sData =>
                            {
                                log.Information("chatMessageSettings Loop Started " + JsonConvert.SerializeObject(sData));
                                ChatMessageSettings cms = chatMessageSettings.Find(x => x.SourceChatId == sData.SourceChatId && x.TaskId == sData.TaskId);
                                sData.TotalChatMessages = cms != null ? cms.TotalCount : 0;
                            });
                        }
                        if (isClearData)
                        {
                            var res = await Report_DBManager.RemoveAllDataFromDB("MigratedChatsDetailsSummaryV1", sqlSummaryDBPath);
                        }
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data";
                        await Report_DBManager.AddRecordsUsingTransaction("MigratedChatsDetailsSummaryV1", MigratedChatsSummaryData, sqlSummaryDBPath);
                    }

                }
            }
            catch (Exception error_chatsumaryre)
            {
                log.Error(error_chatsumaryre,"GetMigratedChatsSummaryFromV2DB");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                throw error_chatsumaryre;
            }
        }

        public static async void GetMigratedUserChatsSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                log.Error("GetMigratedUserChatsSummaryReport Started");
                getProfilePath();
                string TaskSettingsTableName = $"{TableName.TaskSettings}_{SourceTenantId}_{TargetTenantId}";
                //log.Error("TaskSettingsTableName" + TaskSettingsTableName);
                List<MigratedUserChatsSummary> MigratedUserChatsSummaryData = new List<MigratedUserChatsSummary>();

                CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
                sqlCommonDBPath = curPath + CommonDBPath;
                string summaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db";
                var sqlSummaryDBPath = curPath + summaryDBPath;
                var migratedChatsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db";
                sqlMigratedChatsDBPath = curPath + migratedChatsDBPath;
                var cmsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db" : $"\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db";
                sqlCMSDBPath = curPath + cmsDBPath;

                //sqlCommonDBPath = curPath + CommonDBPath;
                //sqlAppMappingDBPath = Path.Combine(Path.GetFullPath(StreamAppDataDBPath), StreamAppMappingDBName);
                //var sqlSummaryDBPath = curPath + $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db";
                //sqlStreamCommonDBPath = Path.Combine(Path.GetFullPath(StreamCommonDBPath), StreamCommonDBName);
                //log.Error("sqlSummaryDBPath" + sqlSummaryDBPath);
                Report_DBManager.CreateTables("MigratedUserChatsSummary", sqlSummaryDBPath);
                //log.Error("ExtraColumns");
                CommonUtil.migrationStatus.ProgressMsg = "Fetching Tasks ";
                List<string> extraColumns = new List<string> { "SourceTenantId", "TargetTenantId" };
                string TaskSettingsStr = await Report_DBManager.GetSPDataFromTable("TaskType = 'PrivateChat'", TaskSettingsTableName, sqlCommonDBPath, null, extraColumns);
                //log.Error("TaskSettingsStr");
                List<TaskSettings> _taskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(TaskSettingsStr);
                int i = 1;
                foreach (TaskSettings taskSetting in _taskSettings)
                {
                    try
                    {
                        //log.Error("TaskSetting");
                        CommonUtil.migrationStatus.ProgressMsg = "Resolving Tasks " + i + " of " + _taskSettings.Count + "Fetching Private Chat Settings";
                        string sqlJobDBName = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db" : $"\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db";
                        sqlJobDBPath = curPath + sqlJobDBName;
                        string PCSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.PrivateChatSettings, sqlJobDBPath);
                        List<PrivateChatSettings> _PCSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(PCSettingsStr);
                        int j = 1;
                        foreach (PrivateChatSettings _PrivateChatSettings in _PCSettings)
                        {
                            try
                            {
                                //log.Error("PCSetting");
                                CommonUtil.migrationStatus.ProgressMsg = "Resolving Tasks " + i + " of " + _taskSettings.Count + "Resolving Chats Settings(" + j + ")";
                                int index = MigratedUserChatsSummaryData != null && MigratedUserChatsSummaryData.Count > 0 ? MigratedUserChatsSummaryData.FindIndex(data => data.SourceUserId == _PrivateChatSettings.SourceUserId) : -1;
                                if (index == -1)
                                {
                                    List<string> TableNames = new List<string> { TableName.CreateChatThread, TableName.FetchingUserChatMessages };
                                    foreach (string TableName in TableNames)
                                    {
                                        string  ChatThreadsStr = await Report_DBManager.GetSPDataFromTable("", TableName, sqlJobDBPath);
                                        List<CreateChatThreadAction> chatThreads = JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(ChatThreadsStr);
                                        if (chatThreads != null && chatThreads.Count > 0)
                                        {
                                            foreach (CreateChatThreadAction _chatThread in chatThreads)
                                            {
                                                if(MigratedUserChatsSummaryData.Find(x=> x.SourceUserId == _chatThread.SourceUserId && x.SourceChatId == _chatThread.SourceChatId) == null)
                                                {
                                                    MigratedUserChatsSummary migratedUserChatsSummary = new MigratedUserChatsSummary();
                                                    migratedUserChatsSummary.SourceUserId = _PrivateChatSettings.SourceUserId;
                                                    migratedUserChatsSummary.SourceUserName = _PrivateChatSettings.SourceUserName;
                                                    migratedUserChatsSummary.SourceUserMail = _PrivateChatSettings.SourceUserMail;
                                                    migratedUserChatsSummary.TargetUserId = _PrivateChatSettings.TargetUserId;
                                                    migratedUserChatsSummary.TargetUserName = _PrivateChatSettings.TargetUserName;
                                                    migratedUserChatsSummary.TargetUserMail = _PrivateChatSettings.TargetUserMail;
                                                    migratedUserChatsSummary.SourceChatId = _chatThread.SourceChatId;
                                                    migratedUserChatsSummary.TargetChatId = _chatThread.TargetChatId;
                                                    migratedUserChatsSummary.SourceChatLink = "https://teams.microsoft.com/l/message/" + _chatThread.SourceChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D"; ;
                                                    migratedUserChatsSummary.TargetChatLink = "https://teams.microsoft.com/l/message/" + _chatThread.TargetChatId + "?context=%7B%22contextType%22%3A%22chat%22%7D"; ;
                                                    migratedUserChatsSummary.ChatTopic = _chatThread.ChatTopic;
                                                    MigratedUserChatsSummaryData.Add(migratedUserChatsSummary);
                                                }
                                            }
                                        }
                                    }
                                    if (MigratedUserChatsSummaryData != null && MigratedUserChatsSummaryData.Count > 0)
                                    {
                                        CommonUtil.migrationStatus.ProgressMsg = "Fetching Chats Messages Counts";
                                        string chatMessageSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.ChatMessageSettings, sqlCMSDBPath);
                                        List<ChatMessageSettings> chatMessageSettings = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(chatMessageSettingsStr);
                                        if (chatMessageSettings != null && chatMessageSettings.Count > 0)
                                        {
                                            MigratedUserChatsSummaryData.ForEach(sData =>
                                            {
                                                ChatMessageSettings cms = chatMessageSettings.Find(x => x.SourceChatId == sData.SourceChatId);
                                                sData.TotalChatMessages = cms != null ? cms.TotalCount : 0;
                                                sData.TotalMigratedChatMessages = cms != null ? cms.MigratedCount : 0;
                                            });
                                        }
                                        var res = await Report_DBManager.RemoveAllDataFromDB("MigratedUserChatsSummary", sqlSummaryDBPath);
                                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data";
                                        await Report_DBManager.AddRecordsUsingTransaction("MigratedUserChatsSummary", MigratedUserChatsSummaryData, sqlSummaryDBPath);
                                    }
                                }

                            }
                            catch (Exception error_chatdetailssumary)
                            {
                                log.Error(error_chatdetailssumary,"Resolving TaskSettings and PCSettings in GetMigratedUserChatsSummaryReport");
                                //throw error_chatsumaryre1;
                            }
                        }
                    }
                    catch (Exception error_chatdetailssumaryre)
                    {
                        log.Error(error_chatdetailssumaryre,"Resolving Chats in GetMigratedUserChatsSummaryReport");
                        //throw error_chatsumaryre1;
                    }

                }

                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception error_chatsumaryre)
            {
                log.Error(error_chatsumaryre,"GetMigratedUserChatsSummaryReport");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                throw error_chatsumaryre;
            }
        }

        public static async void UpdateList(List<PrivateChatDetailedSummary> PCSummaryData)
        {
            try
            {
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;

                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    //string res4 = await DeleteListByName("PrivateChatDetailedSummary");
                    UpdateMultipleMachinesPrivateChatSummaryToList("PrivateChatDetailedSummary", PCSummaryData, storage_settings);
                }
            }
            catch (Exception error_updatelist)
            {
                log.Error(error_updatelist,"UpdateList");
            }
        }
        public static async void getAllVMsPrivateChatSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                log.Error("AllVMsPrivateChatDetailedSummary started");
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    Report_DBManager.CreateTables("AllVMsPrivateChatDetailedSummary", curPath + appdatapath);
                    List<BatchRequestdata> BatchRequestdatas = new List<BatchRequestdata>();
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Chats Settings From SharePoint List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string resultStr = await ReportDataSummary.getReportSummaryFromList(siteURL, PrivateChatsInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    //await GetAllChatsSettingsFromList(storage_settings);
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> privateChatSettingsDetails = JsonConvert.DeserializeObject<List<PrivateChatsInfoFromAllRunningVMsWrapper>>(resultStr, new JsonSerializerSettings
                    {
                        MissingMemberHandling = MissingMemberHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore
                    });
                    List<PrivateChatDetailedSummary> privateChatDetailedSummaries = new List<PrivateChatDetailedSummary>();
                    int i = 1;
                    foreach (PrivateChatsInfoFromAllRunningVMsWrapper _privateChatSettingsDetail in privateChatSettingsDetails)
                    {
                        BatchRequestdata batchRequestdata = new BatchRequestdata();
                        PrivateChatDetailedSummary privateChatDetailedSummary = new PrivateChatDetailedSummary();
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving Private Chat Settings " + i + " of " + privateChatSettingsDetails.Count;
                            int index = privateChatDetailedSummaries.FindIndex(pc => pc.SourceUserId == _privateChatSettingsDetail.SourceUserId);
                            if (index > -1)
                            {
                                privateChatDetailedSummaries[index].TotalChatMessages += _privateChatSettingsDetail.TotalCount;
                                privateChatDetailedSummaries[index].TotalMigratedChatMessages += _privateChatSettingsDetail.MigratedCount;
                                privateChatDetailedSummaries[index].TotalChatThreads += 1;
                                privateChatDetailedSummaries[index].TotalMigratedChatThreads += ((!string.IsNullOrEmpty(_privateChatSettingsDetail.TargetChatId) || (_privateChatSettingsDetail.MigratedCount != null && _privateChatSettingsDetail.MigratedCount != 0)) ? 1 : 0);
                                privateChatDetailedSummary.AppInstanceNames = batchRequestdata.AppInstanceNames = privateChatDetailedSummaries[index].AppInstanceNames + "," + _privateChatSettingsDetail.AppInstanceName;
                                privateChatDetailedSummary.JobNames = batchRequestdata.JobNames = privateChatDetailedSummaries[index].JobNames + "," + _privateChatSettingsDetail.JobNames;
                                privateChatDetailedSummary.JobIds = batchRequestdata.JobIds = privateChatDetailedSummaries[index].JobIds + "," + _privateChatSettingsDetail.JobIds;
                                BatchRequestdatas[index].TotalChatMessages += _privateChatSettingsDetail.TotalCount;
                                BatchRequestdatas[index].TotalMigratedChatMessages += _privateChatSettingsDetail.MigratedCount;
                                BatchRequestdatas[index].TotalChatThreads += 1;
                                BatchRequestdatas[index].TotalMigratedChatThreads += ((!string.IsNullOrEmpty(_privateChatSettingsDetail.TargetChatId) || (_privateChatSettingsDetail.MigratedCount != null && _privateChatSettingsDetail.MigratedCount != 0)) ? 1 : 0);
                            }
                            else
                            {
                                privateChatDetailedSummary.SourceUserId = batchRequestdata.SourceUserId = _privateChatSettingsDetail.SourceUserId;
                                privateChatDetailedSummary.SourceUserMail = batchRequestdata.SourceUserMail = _privateChatSettingsDetail.SourceUserMail;
                                privateChatDetailedSummary.SourceUserName = batchRequestdata.SourceUserName = _privateChatSettingsDetail.SourceUserName;
                                privateChatDetailedSummary.TargetUserId = batchRequestdata.TargetUserId = _privateChatSettingsDetail.TargetUserId;
                                privateChatDetailedSummary.TargetUserMail = batchRequestdata.TargetUserMail = _privateChatSettingsDetail.TargetUserMail;
                                privateChatDetailedSummary.TargetUserName = batchRequestdata.TargetUserName = _privateChatSettingsDetail.TargetUserName;
                                privateChatDetailedSummary.AppInstanceNames = batchRequestdata.AppInstanceNames = _privateChatSettingsDetail.AppInstanceName;
                                privateChatDetailedSummary.JobNames = batchRequestdata.JobNames = _privateChatSettingsDetail.JobNames;
                                privateChatDetailedSummary.JobIds = batchRequestdata.JobIds = _privateChatSettingsDetail.JobIds;
                                privateChatDetailedSummary.TotalChatMessages = batchRequestdata.TotalChatMessages = _privateChatSettingsDetail.TotalCount;
                                privateChatDetailedSummary.TotalMigratedChatMessages = batchRequestdata.TotalMigratedChatMessages = _privateChatSettingsDetail.MigratedCount;
                                privateChatDetailedSummary.TotalChatThreads = batchRequestdata.TotalChatThreads = 1;
                                privateChatDetailedSummary.TotalMigratedChatThreads = batchRequestdata.TotalMigratedChatThreads = ((!string.IsNullOrEmpty(_privateChatSettingsDetail.TargetChatId) || (_privateChatSettingsDetail.MigratedCount != null && _privateChatSettingsDetail.MigratedCount != 0)) ? 1 : 0);
                                privateChatDetailedSummaries.Add(privateChatDetailedSummary);
                                BatchRequestdatas.Add(batchRequestdata);

                            }

                        }
                        catch (Exception error_data)
                        {
                            log.Error(error_data,"MMPrivateCHatDetailedSummary");
                        }
                    }
                    if (privateChatDetailedSummaries != null && privateChatDetailedSummaries.Count > 0)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to DB";
                        var res = await Report_DBManager.RemoveAllDataFromDB("AllVMsPrivateChatDetailedSummary", curPath + appdatapath);
                        //for (int i = 0; i <= privateChatDetailedSummaries.Count; i += 10000)
                        //{
                        //    List<PrivateChatDetailedSummary> val = new List<PrivateChatDetailedSummary>();
                        //    if (privateChatDetailedSummaries.Count > (i + 10000))
                        //    {
                        //        val = privateChatDetailedSummaries.GetRange(i, i + 10000);
                        //    }
                        //    else
                        //    {
                        //    val = privateChatDetailedSummaries.GetRange(i, i - privateChatDetailedSummaries.Count);
                        //}
                        await Report_DBManager.AddRecordsUsingTransaction("AllVMsPrivateChatDetailedSummary", privateChatDetailedSummaries, curPath + appdatapath);
                        //}
                        if (string.IsNullOrEmpty(siteURL))
                            siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                        //string res4 = await DeleteListByName("AllVMsPrivateChatDetailedSummary");
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to List";
                        UpdateMultipleMachinesPrivateChatSummaryToList("AllVMsPrivateChatDetailedSummary", privateChatDetailedSummaries, storage_settings);
                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception errormultiplemachine)
            {
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = errormultiplemachine.Message;
                log.Error(errormultiplemachine,"GetMultiplemachinesSummaryReport");
            }
        }
        public static async Task<string> GetTotalChatThreadandMessageCount(TaskSettings taskSettings,PrivateChatSettings _PrivateChatSettings, PrivateChatDetailedSummary PCSummary)
        {
            try
            {
                string sqlMessagesDBName = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\PrivateChatMessages_{SourceTenantId}_DB\\User_{_PrivateChatSettings.SourceUserId}_DB.db" : $"\\MigrationManager_DB\\PrivateChatMessages_{SourceTenantId}_DB\\User_{_PrivateChatSettings.SourceUserId}_DB.db";
                    //PCMessagesDBPath + $"_{SourceTenantId}_DB\\User_{_PrivateChatSettings.SourceUserId}_DB.db";
                sqlMessagesDBName = curPath + sqlMessagesDBName;
                string query = $"SELECT COUNT(*) FROM '{_PrivateChatSettings.SourceUserId}'";
                string res = await RunGetQuery(query, sqlMessagesDBName, true);
                //string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{_PrivateChatSettings.SourceUserId}'", sqlMessagesDBName);

                if (!string.IsNullOrEmpty(res))
                {
                    Count resObj = new Count();
                    resObj = JsonConvert.DeserializeObject<List<Count>>(res)[0];
                    PCSummary.TotalChatMessages = resObj.COUNT > 0 ? resObj.COUNT : 0;
                }
                //PCSummary.TotalChatMessage = resObj.COUNT;
                query = $"SELECT COUNT(*) FROM (SELECT DISTINCT(ChatId) FROM '{_PrivateChatSettings.SourceUserId}')";
                string res2 = await RunGetQuery(query, sqlMessagesDBName, true);
                //string res2 = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM (SELECT DISTINCT(ChatId) FROM '{_PrivateChatSettings.SourceUserId}')", sqlMessagesDBName);
                //Count resObj2 = new Count();

                if (!string.IsNullOrEmpty(res2))
                {
                    Count resObj2 = new Count();
                    resObj2 = JsonConvert.DeserializeObject<List<Count>>(res2)[0];
                    PCSummary.TotalChatThreads = resObj2.COUNT > 0 ? resObj2.COUNT : 0;
                }
            }
            catch (Exception error_gettotalMsgs)
            {
                log.Error(error_gettotalMsgs,"GetTotalChatThreadandMessageCount");
            }
            return "";
        }
        public static async Task<string> GetTotalMigratedChatandMessageCount(TaskSettings taskSetting, PrivateChatSettings _PrivateChatSettings, PrivateChatDetailedSummary PCSummary)
        {
            try
            {
                //var CMSDBPath = curPath + "/" + PrivateChat_ChatMessageSettings_DBPath + "_" + SourceTenantId + "_DB" + ".db";
                var cmsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db" : $"\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db";
                sqlCMSDBPath = curPath + cmsDBPath;
                List<ChatMessageSettings> Uniquecms = new List<ChatMessageSettings>();
                string res1 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' OR SourceUserIds LIKE '%" + _PrivateChatSettings.SourceUserId + "%'", TableName.ChatMessageSettings, sqlCMSDBPath, true);
                //string res1 = await Report_DBManager.GetSPDataFromTable($"SourceUserId ='{_PrivateChatSettings.SourceUserId}'", TableName.ChatMessageSettings, curPath + PCCommonDBPath);
                if (!string.IsNullOrEmpty(res1))
                {
                    List<ChatMessageSettings> cmslist = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(res1);
                    if (cmslist.Count > 0)
                    {
                        int mcount = 0;
                        int mchatcount = 0;
                        Uniquecms = cmslist.GroupBy(x => new { x.SourceUserId, x.SourceChatId })
                        .Select(g => g.OrderByDescending(o => o.MigratedCount).First()).ToList();
                        foreach (ChatMessageSettings cms in Uniquecms)
                        {
                            if (cms.MigratedCount != null && cms.MigratedCount > 0)
                            {
                                mchatcount += 1;
                                mcount = mcount + cms.MigratedCount;
                            }
                        }
                        PCSummary.TotalMigratedChatMessages = mcount;
                        PCSummary.TotalMigratedChatThreads = mchatcount;
                    }
                }
                //try
                //{
                //    StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                //    if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                //    {
                //        StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                //        StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                //        if (string.IsNullOrEmpty(siteURL))
                //            siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                //        string res2 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND (StatusCode = '01' OR StatusCode = 01 OR Details LIKE '%Already Read%' )", TableName.CreateChatThread, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db", true);
                //        string res3 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND Details LIKE '%Already Read%'", TableName.FetchingUserChatMessages, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db", true);
                //        if (!string.IsNullOrEmpty(res2) || !string.IsNullOrEmpty(res3))
                //        {
                //            List<CreateChatThreadAction> readChats = (!string.IsNullOrEmpty(res3) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res3) : new List<CreateChatThreadAction>());
                //            List<CreateChatThreadAction> createchats = (!string.IsNullOrEmpty(res2) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res2) : new List<CreateChatThreadAction>());
                //            List<CreateChatThreadAction> CombainedLists = createchats.Concat(readChats).ToList<CreateChatThreadAction>();
                //            List<CreateChatThreadAction> UniqueLists = CombainedLists.GroupBy(x => new { x.SourceUserId, x.SourceChatId }).Select(g => g.First()).ToList();
                //            if (UniqueLists != null && UniqueLists.Count > 0)
                //            {
                //                foreach (CreateChatThreadAction UniqueList in UniqueLists)
                //                {
                //                    if (Uniquecms.Find(cms => cms.SourceChatId == UniqueList.SourceChatId) == null)
                //                    {
                //                        // calculate
                //                        try
                //                        {
                //                            string apiUrl = siteURL + "/_api/web/lists/getbytitle('ChatMessageSettingsV2')/items?$filter=(SourceChatId eq '" + UniqueList.SourceChatId + "')&$top=5000";
                //                            string itemStr = await StorageSettings.GetSPListItems(apiUrl, StorageGraphSPToken);
                //                            if (!string.IsNullOrEmpty(itemStr))
                //                            {
                //                                List<ChatMessageSettings> cmsList = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(itemStr);
                //                                if (cmsList.Count > 0)
                //                                {
                //                                    if (cmsList[0].MigratedCount != null && cmsList[0].MigratedCount > 0)
                //                                    {
                //                                        PCSummary.TotalMigratedChatThreads += 1;
                //                                        PCSummary.TotalMigratedChatMessages = ((PCSummary.TotalMigratedChatMessages != null) ? PCSummary.TotalMigratedChatMessages + cmsList[0].MigratedCount : cmsList[0].MigratedCount);
                //                                    }
                //                                    if (cmsList[0].TotalCount != null && cmsList[0].TotalCount > 0)
                //                                    {
                //                                        PCSummary.TotalChatThreads += 1;
                //                                        PCSummary.TotalChatMessages = ((PCSummary.TotalChatMessages != null) ? PCSummary.TotalChatMessages + cmsList[0].TotalCount : cmsList[0].TotalCount);
                //                                    }
                //                                }
                //                            }

                //                        }
                //                        catch (Exception errorcreatechat)
                //                        {
                //                            log.Error("CreateCHatLoop", errorcreatechat);
                //                        }
                //                    }
                //                }

                //            }
                //        }
                //    }
                //}
                //catch (Exception getmigcount)
                //{
                //    log.Error("GetTotalMigratedChatandMessageCount", getmigcount);
                //}
                try
                {
                    //string taskDBPath = curPath + PCJobDBPath + $"\\MigrationTask_{taskSetting.TaskId}.db";
                    string sqlJobDBName = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db" : $"\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{taskSetting.TaskId}.db";
                    string taskDBPath = curPath + sqlJobDBName;
                    string res2 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND (StatusCode = '01' OR StatusCode = 01 OR Details LIKE '%Already Read%' )", TableName.CreateChatThread, taskDBPath, true);
                    string res3 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND Details LIKE '%Already Read%'", TableName.FetchingUserChatMessages, taskDBPath, true);
                    if (!string.IsNullOrEmpty(res2) || !string.IsNullOrEmpty(res3))
                    {
                        List<CreateChatThreadAction> readChats = (!string.IsNullOrEmpty(res3) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res3) : new List<CreateChatThreadAction>());
                        List<CreateChatThreadAction> createchats = (!string.IsNullOrEmpty(res2) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res2) : new List<CreateChatThreadAction>());
                        List<CreateChatThreadAction> CombainedLists = createchats.Concat(readChats).ToList<CreateChatThreadAction>();
                        List<CreateChatThreadAction> UniqueLists = CombainedLists.GroupBy(x => new { x.SourceUserId, x.SourceChatId }).Select(g => g.First()).ToList();
                        if (UniqueLists != null && UniqueLists.Count > 0)
                        {
                            foreach (CreateChatThreadAction UniqueList in UniqueLists)
                            {
                                if (Uniquecms.Find(cms => cms.SourceChatId == UniqueList.SourceChatId) == null)
                                {
                                    // calculate
                                    try
                                    {
                                        string cmschat = await RunGetWhereQuery($"SourceChatId ='{UniqueList.SourceChatId}'", TableName.ChatMessageSettings, cmsDBPath, true);
                                        if (!string.IsNullOrEmpty(cmschat))
                                        {
                                            List<ChatMessageSettings> cmsList = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(cmschat);
                                            if (cmsList.Count > 0)
                                            {
                                                if (cmsList[0].MigratedCount > 0)
                                                {
                                                    PCSummary.TotalMigratedChatThreads += 1;
                                                    PCSummary.TotalMigratedChatMessages = ((PCSummary.TotalMigratedChatMessages > 0) ? PCSummary.TotalMigratedChatMessages + cmsList[0].MigratedCount : cmsList[0].MigratedCount);
                                                }
                                                if (cmsList[0].TotalCount > 0)
                                                {
                                                    PCSummary.TotalChatThreads += 1;
                                                    PCSummary.TotalChatMessages = ((PCSummary.TotalChatMessages > 0) ? PCSummary.TotalChatMessages + cmsList[0].TotalCount : cmsList[0].TotalCount);
                                                }
                                            }
                                        }

                                    }
                                    catch (Exception errorcreatechat)
                                    {
                                        log.Error(errorcreatechat,"GetAlreadyMigratedChatsCount");
                                    }
                                }
                            }

                        }
                    }
                } catch (Exception error_getAlreadyMigCount)
                {
                    log.Error(error_getAlreadyMigCount,"GetAlreadylMigratedChatandMessageCount");
                }
            }
            catch (Exception getmigcount)
            {
                log.Error(getmigcount,"GetTotalMigratedChatandMessageCount");
            }
            return "";
        }
        public static async Task<string> GetAlreadyMigratedChatsCount(JobSettings jobSetting, PrivateChatSettings _PrivateChatSettings, PrivateChatDetailedSummary PCSummary)
        {
            try
            {
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    string sqlJobDBName = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{jobSetting.TaskId}.db" : $"\\MigrationManager_DB\\PrivateChatTasks_{SourceTenantId}_{TargetTenantId}_DB\\MigrationTask_{jobSetting.TaskId}.db";
                    sqlJobDBPath = curPath + sqlJobDBName;
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    string res1 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND (StatusCode = '01' OR StatusCode = 01 OR Details LIKE '%Already Read%' )", TableName.CreateChatThread, sqlJobDBPath, true);
                    string res2 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND Details LIKE '%Already Read%'", TableName.FetchingUserChatMessages, sqlJobDBPath, true);
                    if (!string.IsNullOrEmpty(res1) || !string.IsNullOrEmpty(res2))
                    {
                        List<CreateChatThreadAction> readChats = (!string.IsNullOrEmpty(res2) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res2) : new List<CreateChatThreadAction>());
                        List<CreateChatThreadAction> createchats = (!string.IsNullOrEmpty(res1) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res1) : new List<CreateChatThreadAction>());
                        if (createchats.Count > 0)
                        {
                            foreach (CreateChatThreadAction createchat in createchats)
                            {
                                try
                                {
                                    // string tokenName = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                                    string apiUrl = siteURL + "/_api/web/lists/getbytitle('ChatMessageSettingsV2')/items?$filter=(SourceChatId eq '" + createchat.SourceChatId + "')&$top=5000";
                                    string itemStr = await StorageSettings.GetSPListItems(apiUrl, StorageGraphSPToken);
                                    if (!string.IsNullOrEmpty(itemStr))
                                    {
                                        List<ChatMessageSettings> cmsList = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(itemStr);
                                        if (cmsList.Count > 0)
                                        {
                                            if (cmsList[0].MigratedCount != null && cmsList[0].MigratedCount > 0)
                                            {
                                                PCSummary.TotalMigratedChatThreads += 1;
                                                PCSummary.TotalMigratedChatMessages = ((PCSummary.TotalMigratedChatMessages != null) ? PCSummary.TotalMigratedChatMessages + cmsList[0].MigratedCount : cmsList[0].MigratedCount);
                                            }
                                            if (cmsList[0].TotalCount != null && cmsList[0].TotalCount > 0)
                                            {
                                                PCSummary.TotalChatThreads += 1;
                                                PCSummary.TotalChatMessages = ((PCSummary.TotalChatMessages != null) ? PCSummary.TotalChatMessages + cmsList[0].TotalCount : cmsList[0].TotalCount);
                                            }
                                        }
                                    }

                                }
                                catch (Exception errorcreatechat)
                                {
                                    log.Error("GetTotalCountsFromList", errorcreatechat);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception error_getalreadymigcount)
            {
                log.Error(error_getalreadymigcount,"GetAlreadyMigratedChatsCount");
            }
            return "";
        }
        public static async Task<string> RunGetQuery(string query, string sqlMessagesDBName, bool ignoreError = false)
        {
            try
            {
                string res = await Report_DBManager.GetDataFromSQLQuery(query, sqlMessagesDBName);
                return res;
            }
            catch (Exception error_getSQLquery)
            {
                log.Error(error_getSQLquery,"RunQuery");
                if (!ignoreError)
                {
                    throw error_getSQLquery;
                }
            }
            return "";
        }
        public static async Task<string> RunGetWhereQuery(string query, string tableName, string sqlMessagesDBName, bool ignoreError = false)
        {
            try
            {
                string res = await Report_DBManager.GetSPDataFromTable(query, tableName, sqlMessagesDBName);
                return res;
            }
            catch (Exception error_getSQLquery)
            {
                log.Error(error_getSQLquery,"RunQuery");
                if (!ignoreError)
                {
                    throw error_getSQLquery;
                }
            }
            return "";
        }
        //public static async Task<string> DeleteListByName(string listName = "AllVMsPrivateChatDetailedSummary")
        //{
        //    try
        //    {
        //        //string tokenName = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
        //        await StorageSettings.DeleteSPListItems(siteURL + "/_api/web/lists/getbytitle('" + listName + "')", tokenName);
        //    }
        //    catch (Exception error_delete)
        //    {
        //        log.Error("DeleteListByName", error_delete);
        //    }
        //    return "success";
        //}
        public static async void UpdateMultipleMachinesPrivateChatSummaryToList(string listName, List<PrivateChatDetailedSummary> data, StorageSettingsWrapper storage_settings)
        {
            try
            {
                // string tokenName = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                if (string.IsNullOrEmpty(siteURL))
                    siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                await CreateListIfNotExist(listName, storage_settings);
                ReportDataSummary reportSummary = new ReportDataSummary();

                //SPList
                List<string> listFields = new List<String>();
                PrivateChatDetailedSummary listItem = new PrivateChatDetailedSummary();
                var keys = listItem.GetType().GetProperties();
                foreach (var propert in keys)
                {
                    if (listName == "PrivateChatDetailedSummary" && propert.Name == "AppInstanceNames")
                    {
                    } else
                    {
                        listFields.Add(propert.Name);
                    }
                }
                reportSummary.updateReportSummaryFromDBIntoList(siteURL,listName , listName, StorageGraphSPToken, listFields, CommonUtil.migrationStatus);


                //foreach (PrivateChatDetailedSummary _BatchRequestdata in data)
                //{
                //    try
                //    {
                //        //string data1 = await StorageSettings.GetSPListItems(siteURL + "/_api/web/lists/getbytitle('AllVMsPrivateChatDetailedSummary')/items", StorageGraphSPToken, true);
                //        //MetaData metaData = new MetaData();
                //        //metaData.type = "SP.Data." + listName + "ListItem";
                //        //_BatchRequestdata.__metadata = metaData;
                //        string apiURL = siteURL + "/_api/web/lists/getbytitle('"+listName+"')/items";
                //        await StorageSettings.PostSPListItems(apiURL, JsonConvert.SerializeObject(_BatchRequestdata), StorageGraphSPToken, false);
                //    }
                //    catch (Exception error_updatelist1)
                //    {
                //        log.Error("Add List", error_updatelist1);
                //    }
                //}

                //StorageSettings.AddValuesToList(siteURL, listName, data, StorageGraphSPToken);
                //string siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                //string apiUrl = siteURL + "/_api/web/lists/getbytitle(\'" + listName + "\')";
                //string result = await StorageSettings.GetSPListItems(apiUrl, StorageGraphSPToken, false);


            }
            catch (Exception error_updatelist)
            {
                log.Error(error_updatelist,"Update Add List");
                //CreateListIfNotExist(listName, storage_settings);
            }
        }
        public static async Task<string> CreateListIfNotExist(string listName, StorageSettingsWrapper storage_settings)
        {
            try
            {
                //string tokenName = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                if (string.IsNullOrEmpty(siteURL))
                    siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                string apiUrl = siteURL + "/_api/web/lists/getbytitle(\'" + listName + "\')";
                string result = await StorageSettings.GetSPListItems(apiUrl, StorageGraphSPToken, false);
            }
            catch (Exception error_createlist)
            {
                log.Error(error_createlist,"List Not Found");
                // string tokenName = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                if (string.IsNullOrEmpty(siteURL))
                    siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                if (error_createlist.Message == "Not Found")
                {
                    AddListPayload listpayload = new AddListPayload();
                    listpayload.AllowContentTypes = true;
                    listpayload.ContentTypesEnabled = true;
                    listpayload.BaseTemplate = 100;
                    listpayload.Title = listName;
                    listpayload.Description = "Apps4Pro Migartion Manager Custom List";

                    string apiUrl = siteURL + "/_api/web/lists";
                    string resultstr = await StorageSettings.PostSPListItems(apiUrl, JsonConvert.SerializeObject(listpayload), StorageGraphSPToken, false);
                    AddListPayload list = JsonConvert.DeserializeObject<AddListPayload>(resultstr);
                    ConfigDetails config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
                    List<ColumnSettings> ColumnSett = config.AllVMsPrivateChatDetailedSummaryColumns;
                    if (listName == "PrivateChatDetailedSummary")
                    {
                        ColumnSett = config.PrivateChatDetailedSummaryColumns;
                    } else if(listName == PrivateChatsInfoFromAllRunningVMs)
                    {
                        ColumnSett = config.PrivateChatsInfoFromAllRunningVMsColumns;
                    } else if(listName == TableName.Apps4ProMigrationManagerRunningVMs)
                    {
                        ColumnSett = config.Apps4ProMigrationManagerRunningVMsColumns;
                    }
                    //else
                    //{
                    //    ColumnSett = config[listName + "Columns"];
                    //}
                    foreach (ColumnSettings columnSettings in ColumnSett)
                    {
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Adding List Fields...";
                            int fileKindType = 2;
                            if (columnSettings.ColumnName == "Details")
                            {
                                fileKindType = 3;
                            }
                            else if (columnSettings.ColumnType == "Number")
                            {
                                fileKindType = 1;
                            }
                            else if (columnSettings.ColumnType == "Boolean")
                            {
                                fileKindType = 8;
                            }
                            FieldPayLoad fieldpayLoad = new FieldPayLoad();
                            ParametersWra para = new ParametersWra();
                            para.Title = columnSettings.ColumnName;
                            para.FieldTypeKind = fileKindType;
                            fieldpayLoad.parameters = para;
                            apiUrl = siteURL + "/_api/web/lists/getbytitle(\'" + list.Title + "\')/fields/addfield";
                            await StorageSettings.PostSPListItems(apiUrl, JsonConvert.SerializeObject(fieldpayLoad), StorageGraphSPToken, false);
                            //if (config.MultipleMachinesPrivateChatDetailedSummaryIndexedColumns.Find(col => col.ColumnName == columnSettings.ColumnName) != null)
                            //{
                            //    FieldIndex fieldIndexPayload = new FieldIndex();
                            //    fieldIndexPayload.Indexed = true;
                            //    MetaData metadata = new MetaData();
                            //    metadata.type = "SP.FieldText";
                            //    fieldIndexPayload.__metadata = metadata;
                            //    apiUrl = siteURL + "/_api/web/lists/getbytitle(\'" + listName + "\')/fields/getbytitle(\'" + columnSettings.ColumnName + "\')";
                            //    await StorageSettings.UpdateSPListItems(apiUrl, JsonConvert.SerializeObject(fieldIndexPayload), StorageGraphSPToken, false);
                            //}
                        }
                        catch (Exception error_addfield)
                        {
                            log.Error(error_addfield,"add field");
                        }

                    }
                };

            }
            return string.Empty;
        }
        public static async Task<List<PrivateChatsInfoFromAllRunningVMsWrapper>> GetAllChatsSettingsFromList(StorageSettingsWrapper storage_settings)
        {
            List<PrivateChatsInfoFromAllRunningVMsWrapper> privateChatSettingsDetails = new List<PrivateChatsInfoFromAllRunningVMsWrapper>();
            try
            {
                if (string.IsNullOrEmpty(siteURL))
                    siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                string apiUrl = siteURL + "/_api/web/lists/getbytitle('" + PrivateChatsInfoFromAllRunningVMs + "')/items?$top=5000";
                List<string> columns = PrivateChatChatsDetailsListColumns;
                if (columns != null && columns.Count > 0)
                {
                    apiUrl += "&$select=" + String.Join(", ", columns.ToArray());
                }
                string resultStr = await StorageSettings.GetSPListItemsPageByPage(apiUrl, StorageGraphSPToken);
                privateChatSettingsDetails = JsonConvert.DeserializeObject<List<PrivateChatsInfoFromAllRunningVMsWrapper>>(resultStr, new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore
                });
            }
            catch (Exception error_getlist)
            {
                log.Error(error_getlist,"Get Chat Settings");
            }
            if (privateChatSettingsDetails.Count > 0)
            {
                List<PrivateChatsInfoFromAllRunningVMsWrapper> _privateChatSettingsDetails = privateChatSettingsDetails.GroupBy(x => new { x.SourceUserId, x.SourceChatId, x.AppInstanceName })
                            .Select(g => g.OrderByDescending(o => o.MigratedCount).First()).ToList();
                return _privateChatSettingsDetails;
            }
            return privateChatSettingsDetails;
        }
        public static async void addOrUpdateSyncData(Apps4ProMigrationManagerRunningVMs apps4ProMigrationManagerRunningVMs)
        {
            try
            {
                Report_DBManager.CreateDatabaseAndTable(curPath + CommonDBPath);
                string resultStr = await Report_DBManager.GetSPDataFromTable($"AppInstanceName = '{apps4ProMigrationManagerRunningVMs.AppInstanceName}'",TableName.Apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                List<Apps4ProMigrationManagerRunningVMs> result = JsonConvert.DeserializeObject<List<Apps4ProMigrationManagerRunningVMs>>(resultStr);
                if (result != null && result.Count == 0)
                {
                    await Report_DBManager.AddDataInTable(TableName.Apps4ProMigrationManagerRunningVMs, apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                } else
                {
                    await Report_DBManager.UpdateDataInTable(TableName.Apps4ProMigrationManagerRunningVMs, apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                }
            } catch(Exception error_addorupdate)
            {
                log.Error(error_addorupdate,"addOrUpdateData");
            }
        }
        public async static Task<bool> UpdateSyncStatus(Apps4ProMigrationManagerRunningVMs apps4ProMigrationManagerRunningVMs, StorageSettingsWrapper storage_settings)
        {
            try
            {
                await CreateListIfNotExist(TableName.Apps4ProMigrationManagerRunningVMs, storage_settings);
                CamlQuery query = new CamlQuery();
                query.ViewXml = "<View><Query><Where><Eq><FieldRef Name='AppInstanceName' /><Value Type='Text'>" + apps4ProMigrationManagerRunningVMs.AppInstanceName + "</Value></Eq></Where></Query></View>";
                string resultStr = await ReportDataSummary.getReportSummaryFromList(siteURL, TableName.Apps4ProMigrationManagerRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                List<Apps4ProMigrationManagerRunningVMs> apps4pro = JsonConvert.DeserializeObject<List<Apps4ProMigrationManagerRunningVMs>>(resultStr);
                string Action = "Add";
                int id = 0;
                if (apps4pro != null && apps4pro.Count > 0)
                {
                    apps4ProMigrationManagerRunningVMs.ID = apps4pro[0].ID;
                    Action = "Update";
                }
                List<Apps4ProMigrationManagerRunningVMs> apps4proList = new List<Apps4ProMigrationManagerRunningVMs>();
                apps4proList.Add(apps4ProMigrationManagerRunningVMs);
                await ReportDataSummary.updateReportSummaryIntoList(siteURL, TableName.Apps4ProMigrationManagerRunningVMs, Action, StorageGraphSPToken, JsonConvert.SerializeObject(apps4proList), CommonUtil.migrationStatus);
            } catch(Exception error_updatesyncstatus)
            {
                log.Error(error_updatesyncstatus,"UpdateSyncStatus");
            }
            return true;
        }
        public async static void SyncPrivateChatMigratedDetails()
        {
            try
            {
                log.Error("SyncPrivateChatMigratedDetails started");
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Update Sync Settings";
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    Apps4ProMigrationManagerRunningVMs apps4proMachineSetting = new Apps4ProMigrationManagerRunningVMs { AppInstanceName = storage_settings.AppInstanceName, Status = "InProgress", PrivateChatDetails = JsonConvert.SerializeObject(new { Status = "InProgress", LastSyncDateTime = DateTime.Now.ToString() }) };
                    apps4proMachineSetting.Details = JsonConvert.SerializeObject(apps4proMachineSetting);
                    addOrUpdateSyncData(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    string sqlCommonDBPath = Path.Combine(Path.GetFullPath(Constants.CommonDBPath), Constants.CommonDBName);
                    string srcTokenStr = await Report_DBManager.GetDataFromGeneralDB("migrationSrcTenant_token", Constants.General_Settings, sqlCommonDBPath);
                    TokenInfo srcTokenInfo = JsonConvert.DeserializeObject<TokenInfo>(srcTokenStr);
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> results = new List<PrivateChatsInfoFromAllRunningVMsWrapper>();
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    // await UpdateSyncStatus(new Apps4ProMigrationManagerRunningVMs { AppInstanceName = storage_settings.AppInstanceName, Status = "InProgress", PrivateChatDetails = new { Status = "InProgress", LastSyncDateTime = DateTime.Now.ToString() } }, storage_settings);
                    List<string> extraColumns = new List<string> { "SourceUserIds", "SourceUserId" };
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Private Chat Settings";
                    string cmsStr = await Report_DBManager.GetSPDataFromTable("", TableName.ChatMessageSettings, curPath + "\\" + PrivateChat_ChatMessageSettings_DBPath + "_"+ srcTokenInfo.tenantId +"_DB.db", null, extraColumns);
                    List<ChatMessageSettings> ChatMsgSettings = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(cmsStr);
                    if (ChatMsgSettings != null && ChatMsgSettings.Count > 0)
                    {
                        int i = 1;
                        List<ChatMessageSettings> _CMS = ChatMsgSettings.ToList();
                        foreach (ChatMessageSettings _cms in _CMS)
                        {
                            try
                            {
                                CommonUtil.migrationStatus.ProgressMsg = "Resolving Private Chat Settings Data";
                                string[] userIds = (!string.IsNullOrEmpty(_cms.SourceUserIds) ? _cms.SourceUserIds.Split(",") : new List<string>().ToArray());
                                if (userIds.Length > 0)
                                {
                                    foreach (string userId in userIds)
                                    {
                                        int index = _CMS.FindIndex(x => x.SourceUserId == userId && x.SourceChatId == _cms.SourceChatId);
                                        if (index == -1)
                                        {
                                            ChatMessageSettings obj = JsonConvert.DeserializeObject<ChatMessageSettings>(JsonConvert.SerializeObject(_cms));
                                            obj.SourceUserId = userId;
                                            string usersMappingStr = await Report_DBManager.GetSPDataFromTable($"SourceUserId = '{userId}'", "ApplicationUsersMapping", curPath + AppMappingDBPath);
                                            List<UserMapping> usersMappings = JsonConvert.DeserializeObject<List<UserMapping>>(usersMappingStr);
                                            if (usersMappings != null && usersMappings.Count > 0)
                                            {
                                                obj.SourceUserName = usersMappings[0].SourceUserName;
                                                obj.SourceUserMail = usersMappings[0].SourceUserMail;
                                                obj.TargetUserName = usersMappings[0].TargetUserName;
                                                obj.TargetUserMail = usersMappings[0].TargetUserMail;
                                                obj.TargetUserId = usersMappings[0].TargetUserId;
                                                ChatMsgSettings.Add(obj);
                                            }
                                        }
                                    }
                                }

                            }
                            catch (Exception error_cms)
                            {
                                log.Error(error_cms,"CMS test");
                            }
                        }
                        // Add already read chats
                        string jobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType = 'Private Chat'", TableName.JobSettings, curPath + CommonDBPath);
                        List<JobSettings> jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettingsStr);
                        int js = 1;
                        if (jobSettings != null && jobSettings.Count > 0)
                        {
                            foreach (JobSettings jobSetting in jobSettings)
                            {
                                try
                                {
                                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Already Read Chats From Jobs " + js + " of " + jobSettings.Count;
                                    string sqlJobDBName = PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db";
                                    sqlJobDBPath = curPath + sqlJobDBName;
                                    CommonUtil.migrationStatus.ProgressMsg = "Jobs " + js + " of " + jobSettings.Count + "Fetching Job Settiings";
                                    string PCSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.PrivateChatSettings, sqlJobDBPath);
                                    List<PrivateChatSettings> _PCSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(PCSettingsStr);
                                    int p = 1;
                                    foreach (PrivateChatSettings _PrivateChatSettings in _PCSettings)
                                    {
                                        try
                                        {
                                            string res2 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND (StatusCode = '01' OR StatusCode = 01 OR Details LIKE '%Already Read%' )", TableName.CreateChatThread, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db", true);
                                            string res3 = await RunGetWhereQuery($"SourceUserId ='{_PrivateChatSettings.SourceUserId}' AND Details LIKE '%Already Read%'", TableName.FetchingUserChatMessages, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db", true);
                                            if (!string.IsNullOrEmpty(res2) || !string.IsNullOrEmpty(res3))
                                            {
                                                List<CreateChatThreadAction> readChats = (!string.IsNullOrEmpty(res3) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res3) : new List<CreateChatThreadAction>());
                                                List<CreateChatThreadAction> createchats = (!string.IsNullOrEmpty(res2) ? JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(res2) : new List<CreateChatThreadAction>());
                                                List<CreateChatThreadAction> CombainedLists = createchats.Concat(readChats).ToList<CreateChatThreadAction>();
                                                List<CreateChatThreadAction> UniqueLists = CombainedLists.GroupBy(x => new { x.SourceUserId, x.SourceChatId }).Select(g => g.First()).ToList();
                                                if (UniqueLists != null && UniqueLists.Count > 0)
                                                {
                                                    foreach (CreateChatThreadAction UniqueList in UniqueLists)
                                                    {
                                                        if (ChatMsgSettings.Find(cms => cms.SourceChatId == UniqueList.SourceChatId && cms.SourceUserId == UniqueList.SourceUserId) == null)
                                                        {
                                                            // calculate
                                                            try
                                                            {
                                                                ChatMessageSettings cmsChat = ChatMsgSettings.Find(cms => cms.SourceChatId == UniqueList.SourceChatId);
                                                                if(cmsChat != null)
                                                                {
                                                                    ChatMessageSettings obj = JsonConvert.DeserializeObject<ChatMessageSettings>(JsonConvert.SerializeObject(cmsChat));
                                                                    obj.SourceUserName = _PrivateChatSettings.SourceUserName;
                                                                    obj.SourceUserMail = _PrivateChatSettings.SourceUserMail;
                                                                    obj.SourceUserId = _PrivateChatSettings.SourceUserId;
                                                                    obj.TargetUserName = _PrivateChatSettings.TargetUserName;
                                                                    obj.TargetUserMail = _PrivateChatSettings.TargetUserMail;
                                                                    obj.TargetUserId = _PrivateChatSettings.TargetUserId;
                                                                    ChatMsgSettings.Add(obj);
                                                                }
                                                            }
                                                            catch (Exception errorcreatechat)
                                                            {
                                                                log.Error(errorcreatechat,"CreateCHatLoop");
                                                            }
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                        catch (Exception error_chatsumary)
                                        {
                                            log.Error(error_chatsumary,"Adding Already Read Chats in CMS");
                                        }
                                        p++;
                                    }
                                }
                                catch (Exception error_chatsumaryre1)
                                {
                                    log.Error(error_chatsumaryre1,"Adding Already Read Chats in CMS during jobs loop");
                                }
                                js++;
                            }
                        }
                        int j = 1;
                        foreach (ChatMessageSettings _ChatMsgSetting in ChatMsgSettings)
                        {
                            try
                            {
                                CommonUtil.migrationStatus.ProgressMsg = "Resolving Private Chat Settings "+ j + " of " + ChatMsgSettings.Count;
                                PrivateChatsInfoFromAllRunningVMsWrapper privateChatSettingsDetails = new PrivateChatsInfoFromAllRunningVMsWrapper();
                                privateChatSettingsDetails.SourceUserId = _ChatMsgSetting.SourceUserId;
                                if (string.IsNullOrEmpty(_ChatMsgSetting.JobIds))
                                {
                                    //string jobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType = 'Private Chat'", TableName.JobSettings, curPath + CommonDBPath);
                                    //List<JobSettings> jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettingsStr);
                                    if (jobSettings != null && jobSettings.Count > 0)
                                    {
                                        foreach (JobSettings jobSetting in jobSettings)
                                        {
                                            try
                                            {
                                                string pcSettingsStr = await Report_DBManager.GetSPDataFromTable($"SourceUserId = '{_ChatMsgSetting.SourceUserId}'", TableName.PrivateChatSettings, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db");
                                                List<PrivateChatSettings> pcSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(pcSettingsStr);
                                                if (pcSettings != null && pcSettings.Count > 0)
                                                {
                                                    _ChatMsgSetting.JobIds = ((!string.IsNullOrEmpty(_ChatMsgSetting.JobIds)) ? _ChatMsgSetting.JobIds + ',' + jobSetting.JobId : jobSetting.JobId);
                                                    _ChatMsgSetting.JobNames = ((!string.IsNullOrEmpty(_ChatMsgSetting.JobNames)) ? _ChatMsgSetting.JobNames + ',' + jobSetting.JobName : jobSetting.JobName);
                                                    _ChatMsgSetting.SourceUserName = pcSettings[0].SourceUserName;
                                                    _ChatMsgSetting.SourceUserMail = pcSettings[0].SourceUserMail;
                                                    _ChatMsgSetting.TargetUserId = pcSettings[0].TargetUserId;
                                                    _ChatMsgSetting.TargetUserName = pcSettings[0].TargetUserName;
                                                    _ChatMsgSetting.TargetUserMail = pcSettings[0].TargetUserMail;
                                                }
                                            }
                                            catch (Exception error_jobsett)
                                            {
                                                log.Error(error_jobsett,"Jobsetting err");
                                            }
                                        }
                                    }
                                }

                                privateChatSettingsDetails.SourceUserName = _ChatMsgSetting.SourceUserName;
                                privateChatSettingsDetails.SourceUserMail = _ChatMsgSetting.SourceUserMail;
                                privateChatSettingsDetails.TargetUserId = _ChatMsgSetting.TargetUserId;
                                privateChatSettingsDetails.TargetUserName = _ChatMsgSetting.TargetUserName;
                                privateChatSettingsDetails.TargetUserMail = _ChatMsgSetting.TargetUserMail;
                                privateChatSettingsDetails.AppInstanceName = storage_settings.AppInstanceName;
                                privateChatSettingsDetails.SourceChatId = _ChatMsgSetting.SourceChatId;
                                privateChatSettingsDetails.TotalCount = _ChatMsgSetting.TotalCount;
                                privateChatSettingsDetails.MigratedCount = _ChatMsgSetting.MigratedCount;
                                privateChatSettingsDetails.JobIds = _ChatMsgSetting.JobIds;
                                privateChatSettingsDetails.JobNames = _ChatMsgSetting.JobNames;
                                string trgtTokenStr = await Report_DBManager.GetDataFromGeneralDB("migrationSrcTenant_token", Constants.General_Settings, sqlCommonDBPath);
                                TokenInfo trgtTokenInfo = JsonConvert.DeserializeObject<TokenInfo>(srcTokenStr);
                                string migratedchatsStr = await Report_DBManager.GetSPDataFromTable($"SourceChatId ='{_ChatMsgSetting.SourceChatId}'", TableName.MigratedChatsDetails, curPath + PrivateChat_MigratedChatsDetails_DBPath + "_" + srcTokenInfo.tenantId + "_" + trgtTokenInfo.tenantId + ".db");
                                List<MigratedChatDetails> migratedDetails = JsonConvert.DeserializeObject<List<MigratedChatDetails>>(migratedchatsStr);
                                if (migratedDetails != null && migratedDetails.Count > 0)
                                {
                                    privateChatSettingsDetails.TargetChatId = migratedDetails[0].TargetChatId;
                                }
                                results.Add(privateChatSettingsDetails);
                            }
                            catch (Exception error_cms)
                            {
                                log.Error(error_cms,"Resolve CMS");
                            }
                            j++;
                        }

                        // Add / Update rseults to PrivateChatsInfoFromAllRunningVMs
                    }
                    CommonUtil.migrationStatus.ProgressMsg = "Resolving Already Migrated Chats";
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> alreadyMigChatsSett = await GetAlreadyMigratedChatsCounts();
                    results.AddRange(alreadyMigChatsSett);
                    CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Fetching Data From List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string  listDataStr = await ReportDataSummary.getReportSummaryFromList(siteURL, PrivateChatsInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> listData = JsonConvert.DeserializeObject<List<PrivateChatsInfoFromAllRunningVMsWrapper>>(listDataStr);
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> AddlistItems = new List<PrivateChatsInfoFromAllRunningVMsWrapper>();
                    List<PrivateChatsInfoFromAllRunningVMsWrapper> UpdatelistItems = new List<PrivateChatsInfoFromAllRunningVMsWrapper>();
                    log.Error("All ListItems" + listData.Count);
                    foreach (PrivateChatsInfoFromAllRunningVMsWrapper _listItem in results)
                    {
                        log.Error("ListItem" + _listItem.SourceChatId);
                        PrivateChatsInfoFromAllRunningVMsWrapper listInSP = listData.Find(res => res.AppInstanceName == _listItem.AppInstanceName && res.SourceUserId == _listItem.SourceUserId && res.SourceChatId == _listItem.SourceChatId);
                        if (listInSP != null)
                        {
                            log.Error("Update ListItem" + _listItem.SourceChatId);
                            _listItem.ID = listInSP.ID;
                            UpdatelistItems.Add(_listItem);
                        }
                        else
                        {
                            log.Error("Add ListItem" + _listItem.SourceChatId);
                            AddlistItems.Add(_listItem);
                        }
                    }
                    log.Error("Add ListItem" + AddlistItems.Count);
                    log.Error("Add ListItem" + UpdatelistItems.Count);
                    if (AddlistItems.Count > 0)
                    {
                        log.Error("Add ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Creating List...";
                        await CreateListIfNotExist(PrivateChatsInfoFromAllRunningVMs, storage_settings);
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, PrivateChatsInfoFromAllRunningVMs, "Add", StorageGraphSPToken, JsonConvert.SerializeObject(AddlistItems), CommonUtil.migrationStatus);
                    }
                    if (UpdatelistItems.Count > 0)
                    {
                        log.Error("Update ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, PrivateChatsInfoFromAllRunningVMs, "Update", StorageGraphSPToken, JsonConvert.SerializeObject(UpdatelistItems), CommonUtil.migrationStatus);
                    }
                    apps4proMachineSetting.Status = "Completed";
                    apps4proMachineSetting.PrivateChatDetails = JsonConvert.SerializeObject(new { Status = "Completed", LastSyncDateTime = DateTime.Now.ToString() });
                    apps4proMachineSetting.Details = JsonConvert.SerializeObject(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    addOrUpdateSyncData(apps4proMachineSetting);
                }
                // Update list also
            }
            catch (Exception error_syncdet)
            {
                log.Error(error_syncdet,"SyncMigratedDetails");
            }
            CommonUtil.migrationStatus.ProgressMsg = "Process Completed";
            CommonUtil.migrationStatus.Status = "Completed";
            log.Error("SyncPrivateChatMigratedDetails end");

        }
        public static async Task<List<PrivateChatsInfoFromAllRunningVMsWrapper>> GetAlreadyMigratedChatsCounts()
        {
            List<PrivateChatsInfoFromAllRunningVMsWrapper> privateChatSettingsDetails = new List<PrivateChatsInfoFromAllRunningVMsWrapper>();
            try
            {
                string jobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType = 'Private Chat'", TableName.JobSettings, curPath + CommonDBPath);
                List<JobSettings> jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettingsStr);
                if (jobSettings != null && jobSettings.Count > 0)
                {
                    int i = 1;
                    foreach (JobSettings jobSetting in jobSettings)
                    {
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Migrated Chats - JobSettings (" + i +") - Fetching Chat Settings";
                            string pcSettingsStr = await Report_DBManager.GetSPDataFromTable("", TableName.PrivateChatSettings, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db");
                            List<PrivateChatSettings> pcSettings = JsonConvert.DeserializeObject<List<PrivateChatSettings>>(pcSettingsStr);
                            if (pcSettings != null && pcSettings.Count > 0)
                            {
                                int j = 1;
                                foreach (PrivateChatSettings pcSetting in pcSettings)
                                {
                                    try
                                    {
                                        CommonUtil.migrationStatus.ProgressMsg = "Migrated Chats - JobSettings (" + i + ") - Chat Settings ("+j+")";
                                        string chatquery = $"SourceUserId ='{pcSetting.SourceUserId}' AND (StatusCode = '01' OR Details LIKE '%Already Read%')";
                                        CommonUtil.migrationStatus.ProgressMsg = "Migrated Chats - JobSettings (" + i + ") - Chat Settings (" + j + ") - Fetching Chats";
                                        string alreadyMigChatsStr = await Report_DBManager.GetSPDataFromTable(chatquery, TableName.CreateChatThread, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db");
                                        List<CreateChatThreadAction> alreadymigChats = JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(alreadyMigChatsStr);
                                        string msgquery = $"SourceUserId ='{pcSetting.SourceUserId}' AND Details LIKE '%Already Read%'";
                                        string alreadyReadChatsStr = await Report_DBManager.GetSPDataFromTable(msgquery, TableName.FetchingUserChatMessages, curPath + PCJobDBPath + $"\\MigrationJob_{jobSetting.JobId}.db");
                                        List<CreateChatThreadAction> alreadyReadChats = JsonConvert.DeserializeObject<List<CreateChatThreadAction>>(alreadyReadChatsStr);
                                        List<CreateChatThreadAction> results = new List<CreateChatThreadAction>();
                                        results.AddRange(alreadymigChats);
                                        results.AddRange(alreadyReadChats);
                                        if (results != null && results.Count > 0)
                                        {
                                            List<CreateChatThreadAction> filterResults = results.FindAll(res => res.SourceUserId == pcSetting.SourceUserId);
                                            if (filterResults != null && filterResults.Count > 0)
                                            {
                                                int k = 1;
                                                foreach (CreateChatThreadAction filterResult in filterResults)
                                                {
                                                    try
                                                    {
                                                        CommonUtil.migrationStatus.ProgressMsg = "Migrated Chats - JobSettings (" + i + ") - Chat Settings (" + j + ") - Chats (" +k+ ")";
                                                        CamlQuery query = new CamlQuery();
                                                        query.ViewXml = "<View><RowLimit>2000</RowLimit><Query><Where><Eq><FieldRef Name='SourceChatId' /><Value Type='Text'>" + filterResult.SourceChatId + "</Value></Eq></Where></Query></View>";
                                                        string cmsString = await ReportDataSummary.getReportSummaryFromList(siteURL, "ChatMessageSettingsV2", StorageGraphSPToken, query, CommonUtil.migrationStatus);
                                                        List<ChatMessageSettings> cmsOnline = JsonConvert.DeserializeObject<List<ChatMessageSettings>>(cmsString);
                                                        // get details in SP List ChatMessageSettingsV2 SourceChatId: filterResults<Array> SourceChatId

                                                        if (cmsOnline != null && cmsOnline.Count > 0)
                                                        {
                                                            PrivateChatsInfoFromAllRunningVMsWrapper cmsObj = new PrivateChatsInfoFromAllRunningVMsWrapper
                                                            {
                                                                AppInstanceName = cmsOnline[0].AppInstanceName,
                                                                TotalCount = cmsOnline[0].TotalCount,
                                                                MigratedCount = cmsOnline[0].MigratedCount,
                                                                Status = $"Already Read / Migrated from ${ cmsOnline[0].SourceUserId}",
                                                                SourceChatId = cmsOnline[0].SourceChatId,
                                                                JobIds = jobSetting.JobId,
                                                                SourceUserId = pcSetting.SourceUserId,
                                                                JobNames = jobSetting.JobName,
                                                                SourceUserMail = pcSetting.SourceUserMail,
                                                                SourceUserName = pcSetting.SourceUserName,
                                                                TargetUserId = pcSetting.TargetUserId,
                                                                TargetUserMail = pcSetting.TargetUserMail,
                                                                TargetUserName = pcSetting.TargetUserName
                                                            };
                                                            cmsObj.Details = JsonConvert.SerializeObject(cmsObj);
                                                            if (privateChatSettingsDetails.Find(res => res.SourceChatId == cmsObj.SourceChatId && res.SourceUserId == cmsObj.SourceUserId && res.AppInstanceName == cmsObj.AppInstanceName) == null)
                                                            {
                                                                privateChatSettingsDetails.Add(cmsObj);
                                                            }

                                                        }
                                                    }
                                                    catch (Exception error_jobsett)
                                                    {
                                                        log.Error(error_jobsett,"GetAlreadyMigratedChatsCounts chats");
                                                    }
                                                    k++;
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception error_jobsett)
                                    {
                                        log.Error(error_jobsett,"GetAlreadyMigratedChatsCounts pc");
                                    }
                                    j++;
                                }
                            }
                        }
                        catch (Exception error_jobsett)
                        {
                            log.Error(error_jobsett,"GetAlreadyMigratedChatsCounts jobsett");
                        }
                        i++;
                    }
                }

            }
            catch (Exception error_alredychats)
            {
                log.Error(error_alredychats,"GetAlreadyMigratedChatsCounts");
            }
            return privateChatSettingsDetails;
        }

        public static void getProfilePath()
        {
            TokenValidation.CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            sqlCommonDBPath = curPath + CommonDBPath;
            SourceTenantId = TokenValidation.GetTenantId("migrationSrcTenant_token");
            TargetTenantId = TokenValidation.GetTenantId("migrationTrgtTenant_token");
            SummaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{SourceTenantId}_{TargetTenantId}_DB.db";
            sqlSummaryDBPath = curPath + SummaryDBPath;
            var migratedChatsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db" : $"\\AppData\\PrivateChat\\MigratedChatsDetails_{SourceTenantId}_{TargetTenantId}_DB.db";
            sqlMigratedChatsDBPath = curPath + migratedChatsDBPath;
            var cmsDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db" : $"\\AppData\\PrivateChat\\ChatMessageSettings_{SourceTenantId}_DB.db";
            sqlCMSDBPath = curPath + cmsDBPath;
        }

    }
        class TableName
        {
            public const string StreamSettings = "StreamSettings";
            public const string JobSettings = "JobSettings";
            public const string TaskSettings = "TaskSettings";
            public const string StreamChannelSettings = "StreamChannelSettings";
            public const string StreamActionResults = "StreamActionResults";
            public const string StreamVideoResult = "StreamVideoResults";
            public const string StreamUsersMapping = "StreamUsersMapping";
            public const string StreamGroupUserResult = "StreamGroupUserResults";
            public const string MigratedStreamVideosInfo = "MigratedStreamVideosInfo";
            public const string ApplicationUsersMapping = "ApplicationUsersMapping";
            public const string NotRequiredUsersMapping = "NotRequiredUsersMapping";
            public const string PrivateChatSettings = "PrivateChatSettings";
            public const string ChatMessageSettings = "ChatMessageSettings";
            public const string ChatMessageSettingsV2 = "ChatMessageSettingsV2";
            public const string CreateChatThread = "CreateChatThread";
            public const string FetchingUserChatMessages = "FetchingUserChatMessages";
            public const string MigratedChatsDetails = "MigratedChatsDetails";
            public const string MigratedChatsDetailsV2 = "MigratedChatsDetailsV2";
            public const string Apps4ProMigrationManagerRunningVMs = "Apps4ProMigrationManagerRunningVMs";

        }    
}
 