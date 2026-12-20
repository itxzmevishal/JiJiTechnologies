using Common;
using Common.Modals;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using SharepointMigration;
using SharepointMigration.common;
using SharepointMigration.ListMigration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ReportSummary
{
    public class SharePointSummary
    {
        private static readonly ILogger log = Serilog.Log.ForContext<SharePointSummary>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(SharePointSummary));
        public static Report_DBManager dbManager;
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        public static string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string StorageGraphToken = "migrationTrgtTenant_token";
        public static string StorageGraphSPToken = "migrationTrgtTenant_sp_token";
        public static string SourceSharePointRestAPIToken = "migrationSrcTenant_sp_token";
        public static string TargetSharePointRestAPIToken = "migrationTrgtTenant_sp_token";
        public static string SourceToken = "migrationSrcTenant_token";
        public static string TargetToken = "migrationTrgtTenant_token";
        public static string siteURL = "";
        public static string SharePointInfoFromAllRunningVMs = "SharePointInfoFromAllRunningVMs";
        public string sourceSPToken = "migrationSrcTenant_sharePoint_token";
        public string targetSPToken = "migrationTrgtTenant_sharePoint_token";
        public SharePointTokenDetail SPTokenInfo = new SharePointTokenDetail();
        public static string configPath = ".\\ReportSummary\\Config.json";
        public string sqlDbPath = string.Empty;
        //token
        public static string sourceTenantId = string.Empty;
        public static string targetTenantId = string.Empty;
        public static string TaskSettingsTableName = string.Empty;
        public static string SummaryDBPath = string.Empty;
        public static string SPTaskDBPath = string.Empty;
        public static string sumDBPath = string.Empty;
        //NotUsed
        //public static string SummaryDBPath1 = "\\AppData\\MigrationManagerSummary.db";
        //public static string AppDataDBPath = "\\AppData\\ApplicationTenantData.db";
        //public const string SPTaskDBPath1 = "\\MigrationManager_DB\\SharePointTask_DB";
        //public static string SPCommonDBPath = "\\AppData\\SharePoint\\SharePoint_Common_DB.db";

        public async Task<dynamic> getSitesSummaryReport(string report)
        {
            try
            {
                dbManager = new Report_DBManager();
                getProfilePath();
                TaskSettingsTableName = $"TaskSettings_{sourceTenantId}_{targetTenantId}";
                Report_DBManager.GetDBConnection(sumDBPath);
                Report_DBManager.CreateDatabaseAndTable(sumDBPath);
                string requestQuery = $"TaskType = 'SharePoint'";
                string selectedColumns = "Details";
                //string jobSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "JobSettings", sqlDbPath, selectedColumns);
                string taskSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, TaskSettingsTableName, sqlDbPath, selectedColumns);
                //List<JobSettings> JobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettings);
                List<TaskSettings> TaskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(taskSettings);
                List<SiteInfo> SiteSettings = new List<SiteInfo>();
                List<string> migratedSites = new List<string>();
                foreach (var task in TaskSettings)
                {
                    //requestQuery = $"JobId = '{job.JobId}'";
                    //string sqlJobDbName = $"MigrationJob_{job.JobId}.db";
                    //string sqlJobDbPath = Path.Combine(curPath + SPJobDBPath, sqlJobDbName);
                    requestQuery = $"TaskId = '{task.TaskId}'";
                    string sqlJobDbName = $"MigrationTask_{task.TaskId}.db";
                    string sqlJobDbPath = Path.Combine(curPath + SPTaskDBPath, sqlJobDbName);
                    CommonUtil.migrationStatus.Status = "InProgress";
                    CommonUtil.migrationStatus.ProgressMsg = "Get SharePoint Job";
                    string siteSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePointSiteSettings", sqlJobDbPath);
                    List<SiteInfo> J_siteSettings = JsonConvert.DeserializeObject<List<SiteInfo>>(siteSettings);
                    foreach (SiteInfo s_Setting in J_siteSettings)
                    {
                        int index = migratedSites.FindIndex(team => team.Equals(s_Setting.SourceSiteId));
                        if (index == -1 && !s_Setting.IsSubSite)
                            migratedSites.Add(s_Setting.SourceSiteId);
                        //s_Setting.JobName = job.JobName;
                        //s_Setting.JobStatus = job.JobStatus;
                        s_Setting.TaskStatus = task.TaskStatus;
                        SiteSettings.Add(s_Setting);
                    }
                }
                if(report == "SharePointSiteSummary")
                {
                    string sites = await resolveMigratedSiteReportNew(SiteSettings, migratedSites);
                    //string sites = await resolveMigratedSiteReport(SiteSettings, migratedSites);
                    CommonUtil.migrationStatus.Status = "Completed";
                    // return JsonConvert.DeserializeObject<List<dynamic>>(sites);
                }
                else
                {
                    string sites = await resolveMigratedSiteDetailedReport(SiteSettings, migratedSites);
                    CommonUtil.migrationStatus.Status = "Completed";
                    // return JsonConvert.DeserializeObject<List<dynamic>>(sites);
                }

            }
            catch (Exception ex)
            {
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = ex.Message;
                log.Error(ex, "GetSitesSummaryReport");
                throw;
            }
            return CommonUtil.migrationStatus;
        }

        public async Task<string> resolveMigratedSiteReport(List<SiteInfo> SiteSettings, List<string> migratedSites)
        {
            List<MigratedSitesInfo> migratedSitesSummary = new List<MigratedSitesInfo>();
            try
            {
                Report_DBManager.CreateTables("SharePointSiteSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var site in migratedSites)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get site settings - site " + ++i + " of " +  migratedSites.Count;
                        MigratedSitesInfo siteInfo = new MigratedSitesInfo();
                        List<SiteInfo> settings = SiteSettings.Where(xx => xx.SourceSiteId.Equals(site)).ToList();
                        siteInfo.SourceSiteName = settings[0].SourceSiteName;
                        siteInfo.SourceSiteId = settings[0].SourceSiteId;
                        siteInfo.SourceSiteUrl = settings[0].SourceSiteUrl;
                        List<string> tarSiteName = new List<string>();
                        List<string> tarSiteUrl = new List<string>();
                        List<string> tarSiteId = new List<string>();
                        //List<string> jobName = new List<string>();
                        var j = 0;
                        foreach (var xx in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving site settings - site " + i + " of " + migratedSites.Count + " - site settings " + ++j + " of " + settings.Count;
                            //jobName.Add(xx.JobName);
                            if (xx.SitePicOption == "NewSite")
                            {
                                tarSiteName.Add(xx.NewSiteSetting.SiteTitle);
                            }
                            else
                            {
                                tarSiteName.Add(xx.TargetSiteName);
                            }
                            if (!string.IsNullOrEmpty(xx.TargetSiteUrl))
                            {
                                tarSiteId.Add(xx.TargetSiteId);
                                tarSiteUrl.Add(xx.TargetSiteUrl);
                            }
                        }
                        siteInfo.TargetSiteName = String.Join(";", tarSiteName);
                        siteInfo.TargetSiteId = String.Join(";", tarSiteId);
                        siteInfo.TargetSiteUrl = String.Join(";", tarSiteUrl);
                        //siteInfo.JobName = String.Join(";", jobName);
                        siteInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'SharePointSiteSummary' WHERE SourceSiteId = '{siteInfo.SourceSiteId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        migratedSitesSummary.Add(siteInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    await Report_DBManager.UpdateDataInTable("SharePointSiteSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                        //else
                        //{
                        //    await Report_DBManager.AddDataInTable("SharePointSiteSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                    } catch(Exception ex)
                    {
                        log.Error(ex,"resolveSite");
                    }
                }
                if (migratedSitesSummary.Count > 0)
                {
                    var k = 0;
                    foreach (MigratedSitesInfo siteSummary in migratedSitesSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedSitesSummary.Count + " Site Summary Data";
                        await Report_DBManager.AddDataInTable("SharePointSiteSummary", siteSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedSiteReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedSitesSummary);
        }

        public async Task<string> resolveMigratedSiteDetailedReport(List<SiteInfo> SiteSettings, List<string> migratedSites)
        {
            List<MigratedSitesDetailedInfo> migratedSitesDeailedSummary = new List<MigratedSitesDetailedInfo>();
            try
            {
                Report_DBManager.CreateTables("SharePointSiteDetailedSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var site in migratedSites)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get site settings - site " + ++i + " of " + migratedSites.Count;
                        MigratedSitesDetailedInfo siteInfo = new MigratedSitesDetailedInfo();
                        List<SiteInfo> settings = SiteSettings.Where(xx => xx.SourceSiteId.Equals(site)).ToList();
                        siteInfo.SourceSiteName = settings[0].SourceSiteName;
                        siteInfo.SourceSiteId = settings[0].SourceSiteId;
                        siteInfo.SourceSiteUrl = settings[0].SourceSiteUrl;
                        siteInfo.SourceSiteType = settings[0].SourceSiteType;
                        List<string> tarSiteName = new List<string>();
                        List<string> tarSiteUrl = new List<string>();
                        List<string> tarSiteId = new List<string>();
                        List<string> tarSiteType = new List<string>();
                        List<string> jobName = new List<string>();
                        List<string> migrationApproach = new List<string>();
                        List<dynamic> LibrarySettings = new List<dynamic>();
                        List<dynamic> ListSettings = new List<dynamic>();
                        List<dynamic> migratedLists = new List<dynamic>();
                        List<dynamic> migratedLibrary = new List<dynamic>();
                        List<SiteInfo> total_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                        List<SiteInfo> migrated_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                        total_subSites = total_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        migrated_subSites = migrated_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        List<SiteInfo> migrated_associatedSites = SiteSettings.Where(ss => !ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.SourceHubSiteId) && ss.SourceHubSiteId.Equals($"{settings[0].SourceSiteId}")).ToList();
                        migrated_associatedSites = migrated_associatedSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        siteInfo.TotalSubsites = total_subSites.Count;
                        siteInfo.MigratedSubsites = migrated_subSites.Count;
                        siteInfo.MigratedAssociatedSites = migrated_associatedSites.Count;
                        var j = 0;
                        foreach (var xx in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving site settings - site " + i + " of " + migratedSites.Count + " - site settings " + ++j + " of " + settings.Count;
                            //jobName.Add(xx.JobName);
                            if (xx.SitePicOption == "NewSite")
                            {
                                //tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle} ({ xx.JobName})");
                                tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle}");
                                tarSiteType.Add(xx.NewSiteSetting.SiteType);
                                migrationApproach.Add($"{xx.SitePicOption}({xx.NewSiteSetting.SiteTitle})");
                            }
                            else
                            {
                                //tarSiteName.Add($"{xx.TargetSiteName}({ xx.JobName})");
                                tarSiteName.Add($"{xx.TargetSiteName}");
                                tarSiteType.Add(xx.TargetSiteType);
                                migrationApproach.Add($"{xx.SitePicOption}({xx.TargetSiteName})");
                            }
                            if (!string.IsNullOrEmpty(xx.TargetSiteUrl))
                            {
                                tarSiteId.Add(xx.TargetSiteId);
                                tarSiteUrl.Add(xx.TargetSiteUrl);
                            }
                            string requestQuery = $"SourceSiteId = '{xx.SourceSiteId}'";
                            //string sqlJobDbName = $"MigrationJob_{xx.JobId}.db";
                            //string sqlJobDbPath = Path.Combine(curPath + SPJobDBPath, sqlJobDbName);
                            string sqlJobDbName = $"MigrationTask_{xx.TaskId}.db";
                            string sqlJobDbPath = Path.Combine(curPath + SPTaskDBPath, sqlJobDbName);

                            //Total
                            string librarySettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_LibrarySettings", sqlJobDbPath);
                            List<dynamic> J_librarySettings = JsonConvert.DeserializeObject<List<dynamic>>(librarySettings);
                            LibrarySettings = LibrarySettings.Concat(J_librarySettings).ToList();
                            string listSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_ListSettings", sqlJobDbPath);
                            List<dynamic> J_listSettings = JsonConvert.DeserializeObject<List<dynamic>>(listSettings);
                            ListSettings = ListSettings.Concat(J_listSettings).ToList();

                            //Migrated
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateDocumentLibrary' AND (StatusCode = '0' OR StatusCode ='05')";
                            string library = await Report_DBManager.GetSPDataFromTable(requestQuery, "Library_ActionResults", sqlJobDbPath);
                            List<dynamic> J_library = JsonConvert.DeserializeObject<List<dynamic>>(library);
                            migratedLibrary = migratedLibrary.Concat(J_library).ToList();
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateGenericList' AND (StatusCode = '0' OR StatusCode ='05')";
                            string list = await Report_DBManager.GetSPDataFromTable(requestQuery, "List_ActionResults", sqlJobDbPath);
                            List<dynamic> J_list = JsonConvert.DeserializeObject<List<dynamic>>(list);
                            migratedLists = migratedLists.Concat(J_list).ToList();
                        }
                        LibrarySettings = LibrarySettings.GroupBy(x => x.SourceLibraryId).Select(group => group.First()).ToList();
                        ListSettings = ListSettings.GroupBy(x => x.SourceListId).Select(group => group.First()).ToList();
                        migratedLibrary = migratedLibrary.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        migratedLists = migratedLists.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        siteInfo.TotalLists = ListSettings.Count;
                        siteInfo.MigratedLists = migratedLists.Count;
                        siteInfo.TotalDocumentLibraries = LibrarySettings.Count;
                        siteInfo.MigratedDocumentLibraries = migratedLibrary.Count;
                        siteInfo.TargetSiteName = String.Join(";", tarSiteName);
                        siteInfo.TargetSiteId = String.Join(";", tarSiteId);
                        siteInfo.TargetSiteUrl = String.Join(";", tarSiteUrl);
                        siteInfo.TargetSiteType = String.Join(";", tarSiteType);
                        //siteInfo.JobName = String.Join(";", jobName);
                        siteInfo.MigrationApproach = String.Join(";", migrationApproach);
                        siteInfo.IsHubSite = settings.FindIndex(xx => xx.IsSourceHubSite == true) == -1 ? false : true;
                        siteInfo.MigrateExternalUserPermission = settings.FindIndex(xx => xx.IsMigrateExternalUser == true) == -1 ? false : true;
                        siteInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'SharePointSiteDetailedSummary' WHERE SourceSiteId = '{siteInfo.SourceSiteId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        migratedSitesDeailedSummary.Add(siteInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    await Report_DBManager.UpdateDataInTable("SharePointSiteDetailedSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                        //else
                        //{
                        //    await Report_DBManager.AddDataInTable("SharePointSiteDetailedSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex,"resolveSiteDetails");
                    }
                }
                if (migratedSitesDeailedSummary.Count > 0)
                {
                    var k = 0;
                    foreach (MigratedSitesDetailedInfo siteSummary in migratedSitesDeailedSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedSitesDeailedSummary.Count + " Site Detail Summary Data";
                        await Report_DBManager.AddDataInTable("SharePointSiteDetailedSummary", siteSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedSiteDetailedReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedSitesDeailedSummary);
        }
        public async void SyncSharepointMigratedDetails()
        {
            log.Error("SyncTeamsMigratedDetails started");
            CommonUtil.migrationStatus.ProgressMsg = "Process Started";
            Apps4ProMigrationManagerRunningVMs apps4proMachineSetting = null;
            StorageSettingsWrapper storage_settings = null;
            try
            {
                storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Update Sync Settings";
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    Apps4ProMigrationManagerRunningVMs _apps4proMachineSetting = new Apps4ProMigrationManagerRunningVMs { AppInstanceName = storage_settings.AppInstanceName, Status = "InProgress", SharePointDetails = JsonConvert.SerializeObject(new { Status = "InProgress", LastSyncDateTime = DateTime.Now.ToString() }) };
                    _apps4proMachineSetting.Details = JsonConvert.SerializeObject(_apps4proMachineSetting);
                    apps4proMachineSetting = _apps4proMachineSetting;
                    addOrUpdateSyncData(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    List<SharePointInfoFromAllRunningVMsWrapper> results = new List<SharePointInfoFromAllRunningVMsWrapper>();
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Sharepoint Settings";
                    results = await resolveAllVMsSharepointDetail(apps4proMachineSetting);
                    CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Fetching Data From List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string listDataStr = await ReportDataSummary.getReportSummaryFromList(siteURL, SharePointInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    List<SharePointInfoFromAllRunningVMsWrapper> listData = JsonConvert.DeserializeObject<List<SharePointInfoFromAllRunningVMsWrapper>>(listDataStr);
                    List<SharePointInfoFromAllRunningVMsWrapper> AddlistItems = new List<SharePointInfoFromAllRunningVMsWrapper>();
                    List<SharePointInfoFromAllRunningVMsWrapper> UpdatelistItems = new List<SharePointInfoFromAllRunningVMsWrapper>();
                    log.Error("All ListItems" + listData.Count);
                    foreach (SharePointInfoFromAllRunningVMsWrapper _listItem in results)
                    {
                        log.Error("ListItem" + _listItem.SourceSiteId);
                        SharePointInfoFromAllRunningVMsWrapper listInSP = listData.Find(res => res.AppInstanceName == _listItem.AppInstanceName && res.SourceSiteId == _listItem.SourceSiteId);
                        if (listInSP != null)
                        {
                            log.Error("Update ListItem" + _listItem.SourceSiteId);
                            _listItem.ID = listInSP.ID;
                            UpdatelistItems.Add(_listItem);
                        }
                        else
                        {
                            log.Error("Add ListItem" + _listItem.SourceSiteId);
                            AddlistItems.Add(_listItem);
                        }
                    }
                    log.Error("Add ListItem" + AddlistItems.Count);
                    log.Error("Add ListItem" + UpdatelistItems.Count);
                    if (AddlistItems.Count > 0)
                    {
                        log.Error("Add ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Creating List...";
                        await CreateListIfNotExist(SharePointInfoFromAllRunningVMs, storage_settings);
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, SharePointInfoFromAllRunningVMs, "Add", StorageGraphSPToken, JsonConvert.SerializeObject(AddlistItems), CommonUtil.migrationStatus);
                    }
                    if (UpdatelistItems.Count > 0)
                    {
                        log.Error("Update ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, SharePointInfoFromAllRunningVMs, "Update", StorageGraphSPToken, JsonConvert.SerializeObject(UpdatelistItems), CommonUtil.migrationStatus);
                    }
                    apps4proMachineSetting.Status = "Completed";
                    apps4proMachineSetting.SharePointDetails = JsonConvert.SerializeObject(new { Status = "Completed", LastSyncDateTime = DateTime.Now.ToString() });
                    apps4proMachineSetting.Details = JsonConvert.SerializeObject(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    addOrUpdateSyncData(apps4proMachineSetting);

                }
            }
            catch (Exception error_syncdet)
            {
                log.Error(error_syncdet,"SyncMigratedDetails");
                if (apps4proMachineSetting != null && storage_settings != null)
                {
                    apps4proMachineSetting.SharePointDetails = JsonConvert.SerializeObject(new { Status = "Failed", LastSyncDateTime = DateTime.Now.ToString() });
                    apps4proMachineSetting.Details = JsonConvert.SerializeObject(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    addOrUpdateSyncData(apps4proMachineSetting);
                }
            }
            CommonUtil.migrationStatus.ProgressMsg = "Process Completed";
            CommonUtil.migrationStatus.Status = "Completed";
            log.Error("SyncTeamsMigratedDetails end");

        }
        public static async void addOrUpdateSyncData(Apps4ProMigrationManagerRunningVMs apps4ProMigrationManagerRunningVMs)
        {
            try
            {
                Report_DBManager.CreateDatabaseAndTable(curPath + CommonDBPath);
                string resultStr = await Report_DBManager.GetSPDataFromTable($"AppInstanceName = '{apps4ProMigrationManagerRunningVMs.AppInstanceName}'", TableName.Apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                List<Apps4ProMigrationManagerRunningVMs> result = JsonConvert.DeserializeObject<List<Apps4ProMigrationManagerRunningVMs>>(resultStr);
                if (result != null && result.Count == 0)
                {
                    await Report_DBManager.AddDataInTable(TableName.Apps4ProMigrationManagerRunningVMs, apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                }
                else
                {
                    await Report_DBManager.UpdateDataInTable(TableName.Apps4ProMigrationManagerRunningVMs, apps4ProMigrationManagerRunningVMs, curPath + CommonDBPath);
                }
            }
            catch (Exception error_addorupdate)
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
            }
            catch (Exception error_updatesyncstatus)
            {
                log.Error(error_updatesyncstatus,"UpdateSyncStatus");
            }
            return true;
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
                List<ColumnSettings> ColumnSett = new List<ColumnSettings>();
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
                    if (listName == "TeamsInfoFromAllRunningVMs")
                    {
                        ColumnSett = config.AllVMsTeamDetailedSummaryColumns;
                    }
                    else if (listName == "SharePointInfoFromAllRunningVMs")
                    {
                        ColumnSett = config.AllVMsSiteDetailedSummaryColumns;
                    }
                    else if (listName == TableName.Apps4ProMigrationManagerRunningVMs)
                    {
                        ColumnSett = config.Apps4ProMigrationManagerRunningVMsColumns;
                    }
                    foreach (ColumnSettings columnSettings in ColumnSett)
                    {
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Adding List Fields...";
                            int fileKindType = 2;
                            if (columnSettings.ColumnName == "Details" || columnSettings.ColumnName == "TargetSiteName" || columnSettings.ColumnName == "TargetSiteUrl" || columnSettings.ColumnName == "TargetSiteId")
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
        public async Task<List<SharePointInfoFromAllRunningVMsWrapper>> resolveAllVMsSharepointDetail(Apps4ProMigrationManagerRunningVMs apps4ProMigrationManagerRunningVMs)
        {
            List<SharePointInfoFromAllRunningVMsWrapper> result = new List<SharePointInfoFromAllRunningVMsWrapper>();
            dbManager = new Report_DBManager();
            getProfilePath();
            string selectedColumns = "Details";
            TaskSettingsTableName = $"TaskSettings_{sourceTenantId}_{targetTenantId}";
            //string requestQuery = $"JobType = 'SharePoint'";
            string requestQuery = $"TaskType = 'SharePoint'";
            CommonUtil.migrationStatus.Status = "InProgress";
            CommonUtil.migrationStatus.ProgressMsg = "Get SharePoint Job";
            //string jobSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "JobSettings", sqlDbPath, selectedColumns);
            string taskSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, TaskSettingsTableName, sqlDbPath, selectedColumns);
            //List<JobSettings> JobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettings);
            List<TaskSettings> TaskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(taskSettings);
            List<SiteInfo> SiteSettings = new List<SiteInfo>();
            List<string> migratedSites = new List<string>();
            foreach (var task in TaskSettings)
            {
                //requestQuery = $"JobId = '{job.JobId}'";
                //string sqlJobDbName = $"MigrationJob_{job.JobId}.db";
                //string sqlJobDbPath = Path.Combine(curPath + SPJobDBPath, sqlJobDbName);
                requestQuery = $"TaskId = '{task.TaskId}'";
                string sqlJobDbName = $"MigrationTask_{task.TaskId}.db";
                string sqlJobDbPath = Path.Combine(curPath + SPTaskDBPath, sqlJobDbName);
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get SharePoint Job";
                string siteSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePointSiteSettings", sqlJobDbPath);
                List<SiteInfo> J_siteSettings = JsonConvert.DeserializeObject<List<SiteInfo>>(siteSettings);
                foreach (SiteInfo s_Setting in J_siteSettings)
                {
                    int index = migratedSites.FindIndex(team => team.Equals(s_Setting.SourceSiteId));
                    if (index == -1 && !s_Setting.IsSubSite)
                        migratedSites.Add(s_Setting.SourceSiteId);
                    //s_Setting.JobName = job.JobName;
                    //s_Setting.JobStatus = job.JobStatus
                    s_Setting.TaskStatus = task.TaskStatus;
                    SiteSettings.Add(s_Setting);
                }
            }
            var i = 0;
            foreach (var site in migratedSites)
            {
                try
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Get site settings - site " + ++i + " of " + migratedSites.Count;
                    SharePointInfoFromAllRunningVMsWrapper siteInfo = new SharePointInfoFromAllRunningVMsWrapper();
                    List<SiteInfo> settings = SiteSettings.Where(xx => xx.SourceSiteId.Equals(site)).ToList();
                    siteInfo.SourceSiteName = settings[0].SourceSiteName;
                    siteInfo.SourceSiteId = settings[0].SourceSiteId;
                    siteInfo.SourceSiteUrl = settings[0].SourceSiteUrl;
                    siteInfo.SourceSiteType = settings[0].SourceSiteType;
                    List<string> tarSiteName = new List<string>();
                    List<string> tarSiteUrl = new List<string>();
                    List<string> tarSiteId = new List<string>();
                    List<string> tarSiteType = new List<string>();
                    List<string> jobName = new List<string>();
                    List<string> migrationApproach = new List<string>();
                    List<dynamic> LibrarySettings = new List<dynamic>();
                    List<dynamic> ListSettings = new List<dynamic>();
                    List<dynamic> migratedLists = new List<dynamic>();
                    List<dynamic> migratedLibrary = new List<dynamic>();
                    List<dynamic> ListItems = new List<dynamic>();
                    List<dynamic> LibraryFiles = new List<dynamic>();
                    List<dynamic> LibraryFolders = new List<dynamic>();
                    List<dynamic> migratedListItems = new List<dynamic>();
                    List<dynamic> migratedLibraryFiles = new List<dynamic>();
                    List<dynamic> migratedLibraryFolders = new List<dynamic>();
                    List<string> tarSiteSize = new List<string>();
                    List<SiteInfo> total_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                    List<SiteInfo> migrated_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                    total_subSites = total_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                    migrated_subSites = migrated_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                    List<SiteInfo> migrated_associatedSites = SiteSettings.Where(ss => !ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.SourceHubSiteId) && ss.SourceHubSiteId.Equals($"{settings[0].SourceSiteId}")).ToList();
                    migrated_associatedSites = migrated_associatedSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                    siteInfo.TotalSubsitesCount = total_subSites.Count;
                    siteInfo.TotalMigratedSubsitesCount = migrated_subSites.Count;
                    siteInfo.MigratedAssociatedSites = migrated_associatedSites.Count;
                    long size = await getSiteSize(siteInfo.SourceSiteUrl,sourceSPToken);
                    siteInfo.SourceSiteSize = size.ToString();

                    var j = 0;
                    foreach (var xx in settings)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Resolving site settings - site " + i + " of " + migratedSites.Count + " - site settings " + ++j + " of " + settings.Count;
                        jobName.Add(xx.JobName);
                        if (xx.SitePicOption == "NewSite")
                        {
                            //tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle} ({xx.JobName})");
                            tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle}");
                            tarSiteType.Add(xx.NewSiteSetting.SiteType);
                            migrationApproach.Add($"{xx.SitePicOption}({xx.NewSiteSetting.SiteTitle})");
                        }
                        else
                        {
                            //tarSiteName.Add($"{xx.TargetSiteName}({xx.JobName})");
                            tarSiteName.Add($"{xx.TargetSiteName}");
                            tarSiteType.Add(xx.TargetSiteType);
                            migrationApproach.Add($"{xx.SitePicOption}({xx.TargetSiteName})");
                        }
                        if (!string.IsNullOrEmpty(xx.TargetSiteUrl))
                        {
                            tarSiteId.Add(xx.TargetSiteId);
                            tarSiteUrl.Add(xx.TargetSiteUrl);
                            long siteSize = await getSiteSize(xx.TargetSiteUrl,targetSPToken);
                            tarSiteSize.Add(siteSize.ToString());
                        }
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}'";
                        //string sqlJobDbName = $"MigrationJob_{xx.JobId}.db";
                        string sqlJobDbName = $"MigrationTask_{xx.TaskId}.db";
                        string sqlJobDbPath = Path.Combine(curPath + SPTaskDBPath, sqlJobDbName);

                        //Total
                        string librarySettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_LibrarySettings", sqlJobDbPath);
                        List<dynamic> J_librarySettings = JsonConvert.DeserializeObject<List<dynamic>>(librarySettings);
                        LibrarySettings = LibrarySettings.Concat(J_librarySettings).ToList();
                        string listSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_ListSettings", sqlJobDbPath);
                        List<dynamic> J_listSettings = JsonConvert.DeserializeObject<List<dynamic>>(listSettings);
                        ListSettings = ListSettings.Concat(J_listSettings).ToList();
                        string listItems = await Report_DBManager.GetSPDataFromTable(requestQuery, "ListItemResult", sqlJobDbPath);
                        List<dynamic> J_listItems = JsonConvert.DeserializeObject<List<dynamic>>(listItems);
                        ListItems = ListItems.Concat(J_listItems).ToList();
                        string libraryFiles = await Report_DBManager.GetSPDataFromTable($"{requestQuery} AND Action = 'MigrateFile'", "LibraryFilesResult", sqlJobDbPath);
                        List<dynamic> J_libraryFiles = JsonConvert.DeserializeObject<List<dynamic>>(libraryFiles);
                        LibraryFiles = LibraryFiles.Concat(J_libraryFiles).ToList();
                        string libraryFolders = await Report_DBManager.GetSPDataFromTable($"{requestQuery} AND Action = 'MigrateFolder'", "LibraryFilesResult", sqlJobDbPath);
                        List<dynamic> J_libraryFolders = JsonConvert.DeserializeObject<List<dynamic>>(libraryFolders);
                        LibraryFolders = LibraryFolders.Concat(J_libraryFolders).ToList();

                        //Migrated
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateDocumentLibrary' AND StatusCode = '0'";
                        string library = await Report_DBManager.GetSPDataFromTable(requestQuery, "Library_ActionResults", sqlJobDbPath);
                        List<dynamic> J_library = JsonConvert.DeserializeObject<List<dynamic>>(library);
                        migratedLibrary = migratedLibrary.Concat(J_library).ToList();
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateGenericList' AND StatusCode = '0'";
                        string list = await Report_DBManager.GetSPDataFromTable(requestQuery, "List_ActionResults", sqlJobDbPath);
                        List<dynamic> J_list = JsonConvert.DeserializeObject<List<dynamic>>(list);
                        migratedLists = migratedLists.Concat(J_list).ToList();
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011')";
                        string listItem = await Report_DBManager.GetSPDataFromTable(requestQuery, "ListItemResult", sqlJobDbPath);
                        List<dynamic> J_listItem = JsonConvert.DeserializeObject<List<dynamic>>(listItem);
                        migratedListItems = migratedListItems.Concat(J_listItem).ToList();
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateFile' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011' OR StatusCode ='242' OR StatusCode ='249')";
                        string libraryFile = await Report_DBManager.GetSPDataFromTable(requestQuery, "LibraryFilesResult", sqlJobDbPath);
                        List<dynamic> J_libraryFile = JsonConvert.DeserializeObject<List<dynamic>>(libraryFile);
                        migratedLibraryFiles = migratedLibraryFiles.Concat(J_libraryFile).ToList();
                        requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateFolder' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011' OR StatusCode ='242' OR StatusCode ='249')";
                        string libraryFolder = await Report_DBManager.GetSPDataFromTable(requestQuery, "LibraryFilesResult", sqlJobDbPath);
                        List<dynamic> J_libraryFolder = JsonConvert.DeserializeObject<List<dynamic>>(libraryFolder);
                        migratedLibraryFolders = migratedLibraryFolders.Concat(J_libraryFolder).ToList();
                    }
                    LibrarySettings = LibrarySettings.GroupBy(x => x.SourceLibraryId).Select(group => group.First()).ToList();
                    ListSettings = ListSettings.GroupBy(x => x.SourceListId).Select(group => group.First()).ToList();
                    migratedLibrary = migratedLibrary.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                    migratedLists = migratedLists.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                    ListItems = ListItems.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                    LibraryFiles = LibraryFiles.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                    migratedListItems = migratedListItems.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                    migratedLibraryFiles = migratedLibraryFiles.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                    siteInfo.TotalListsCount = ListSettings.Count;
                    siteInfo.TotalMigratedListsCount = migratedLists.Count;
                    siteInfo.TotalDocumentLibraries = LibrarySettings.Count;
                    siteInfo.TotalMigratedDocumentLibraries = migratedLibrary.Count;
                    siteInfo.TotalListItemCount = ListItems.Count;
                    siteInfo.TotalMigratedListItemCount = migratedListItems.Count;
                    siteInfo.TotalFileCount = LibraryFiles.Count;
                    siteInfo.TotalMigratedFileCount = migratedLibraryFiles.Count;
                    siteInfo.TargetSiteName = String.Join(";", tarSiteName);
                    siteInfo.TargetSiteId = String.Join(";", tarSiteId);
                    siteInfo.TargetSiteUrl = String.Join(";", tarSiteUrl);
                    siteInfo.TargetSiteType = String.Join(";", tarSiteType);
                    siteInfo.TargetSiteSize = String.Join(";", tarSiteSize);
                    //siteInfo.JobName = String.Join(";", jobName);
                    siteInfo.MigrationApproach = String.Join(";", migrationApproach);
                    siteInfo.IsHubsite = settings.FindIndex(xx => xx.IsSourceHubSite == true) == -1 ? false : true;
                    siteInfo.IsMigratedExternalUserPermission = settings.FindIndex(xx => xx.IsMigrateExternalUser == true) == -1 ? false : true;
                    siteInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                    siteInfo.AppInstanceName = apps4ProMigrationManagerRunningVMs.AppInstanceName;
                    result.Add(siteInfo);
                }
                catch (Exception ex)
                {
                    log.Error(ex,"resolveSiteDetails");
                }
            }
            return result;
        }
        public async void getAllVMsSiteSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                getProfilePath();
                log.Error("AllVMsSiteDetailedSummary started");
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    Report_DBManager.CreateTables("AllVMsSiteDetailedSummary", curPath + SummaryDBPath);
                    List<BatchRequestdata> BatchRequestdatas = new List<BatchRequestdata>();
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Teams Settings From SharePoint List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string resultStr = await ReportDataSummary.getReportSummaryFromList(siteURL, SharePointInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    //await GetAllChatsSettingsFromList(storage_settings);
                    List<SharePointInfoFromAllRunningVMsWrapper> siteSettingsDetails = JsonConvert.DeserializeObject<List<SharePointInfoFromAllRunningVMsWrapper>>(resultStr, new JsonSerializerSettings
                    {
                        MissingMemberHandling = MissingMemberHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore
                    });
                    List<SiteDetailedSummary> siteDetailedSummaries = new List<SiteDetailedSummary>();
                    int i = 1;
                    foreach (SharePointInfoFromAllRunningVMsWrapper _siteSettingsDetail in siteSettingsDetails)
                    {
                        SiteDetailedSummary siteDetailedSummary = new SiteDetailedSummary();
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving Team Settings " + i + " of " + siteSettingsDetails.Count;
                            int index = siteDetailedSummaries.FindIndex(pc => (pc.SourceSiteId == _siteSettingsDetail.SourceSiteId && pc.AppInstanceName == _siteSettingsDetail.AppInstanceName));
                            if (index > -1)
                            {
                                siteDetailedSummaries[index].TotalFileCount += _siteSettingsDetail.TotalFileCount;
                                siteDetailedSummaries[index].TotalMigratedFileCount += _siteSettingsDetail.TotalMigratedFileCount;
                                //siteDetailedSummaries[index].TotalFolderCount += _siteSettingsDetail.TotalFolderCount;
                                //siteDetailedSummaries[index].TotalMigratedFolderCount += _siteSettingsDetail.TotalMigratedFolderCount;
                                siteDetailedSummaries[index].TotalListItemCount += _siteSettingsDetail.TotalListItemCount;
                                siteDetailedSummaries[index].TotalMigratedListItemCount += _siteSettingsDetail.TotalMigratedListItemCount;
                                siteDetailedSummaries[index].TotalDocumentLibraries += _siteSettingsDetail.TotalDocumentLibraries;
                                siteDetailedSummaries[index].TotalMigratedDocumentLibraries += _siteSettingsDetail.TotalMigratedDocumentLibraries;
                                siteDetailedSummaries[index].TotalListsCount += _siteSettingsDetail.TotalListsCount;
                                siteDetailedSummaries[index].TotalMigratedListsCount += _siteSettingsDetail.TotalMigratedListsCount;
                                siteDetailedSummaries[index].TotalSubsitesCount += _siteSettingsDetail.TotalSubsitesCount;
                                siteDetailedSummaries[index].TotalMigratedSubsitesCount += _siteSettingsDetail.TotalMigratedSubsitesCount;
                                siteDetailedSummaries[index].MigratedAssociatedSites += _siteSettingsDetail.MigratedAssociatedSites;
                                siteDetailedSummary.SourceSiteName = _siteSettingsDetail.SourceSiteName;
                                siteDetailedSummary.SourceSiteId = _siteSettingsDetail.SourceSiteId;
                                siteDetailedSummary.SourceSiteType = _siteSettingsDetail.SourceSiteType;
                                siteDetailedSummary.SourceSiteUrl = _siteSettingsDetail.SourceSiteUrl;
                                siteDetailedSummary.TargetSiteName = _siteSettingsDetail.TargetSiteName;
                                siteDetailedSummary.TargetSiteId = _siteSettingsDetail.TargetSiteId;
                                siteDetailedSummary.TargetSiteType = _siteSettingsDetail.TargetSiteType;
                                siteDetailedSummary.TargetSiteUrl = _siteSettingsDetail.TargetSiteUrl;
                                siteDetailedSummary.SourceSiteSize = _siteSettingsDetail.SourceSiteSize;
                                siteDetailedSummary.TargetSiteSize = _siteSettingsDetail.TargetSiteSize;
                                siteDetailedSummary.MigrationApproach = _siteSettingsDetail.MigrationApproach;
                                siteDetailedSummary.IsHubsite = _siteSettingsDetail.IsHubsite;
                                siteDetailedSummary.IsMigratedExternalUserPermission = _siteSettingsDetail.IsMigratedExternalUserPermission;
                                siteDetailedSummary.MigrationStatus =  _siteSettingsDetail.MigrationStatus;
                                siteDetailedSummary.AppInstanceName =  _siteSettingsDetail.AppInstanceName;
                                //siteDetailedSummary.JobName =  _siteSettingsDetail.JobName;


                            }
                            else
                            {
                                siteDetailedSummary.SourceSiteName = _siteSettingsDetail.SourceSiteName;
                                siteDetailedSummary.SourceSiteId = _siteSettingsDetail.SourceSiteId;
                                siteDetailedSummary.SourceSiteUrl = _siteSettingsDetail.SourceSiteUrl;
                                siteDetailedSummary.SourceSiteType = _siteSettingsDetail.SourceSiteType;
                                siteDetailedSummary.MigrationApproach = _siteSettingsDetail.MigrationApproach;
                                siteDetailedSummary.TargetSiteName = _siteSettingsDetail.TargetSiteName;
                                siteDetailedSummary.TargetSiteId = _siteSettingsDetail.TargetSiteId;
                                siteDetailedSummary.TargetSiteUrl = _siteSettingsDetail.TargetSiteUrl;
                                siteDetailedSummary.TargetSiteType = _siteSettingsDetail.TargetSiteType;
                                siteDetailedSummary.MigrationApproach = _siteSettingsDetail.MigrationApproach;
                                siteDetailedSummary.SourceSiteSize = _siteSettingsDetail.SourceSiteSize;
                                siteDetailedSummary.TargetSiteSize = _siteSettingsDetail.TargetSiteSize;
                                siteDetailedSummary.TotalFileCount = _siteSettingsDetail.TotalFileCount;
                                siteDetailedSummary.TotalMigratedFileCount = _siteSettingsDetail.TotalMigratedFileCount;
                                //siteDetailedSummary.TotalFolderCount = _siteSettingsDetail.TotalFolderCount;
                                //siteDetailedSummary.TotalMigratedFolderCount = _siteSettingsDetail.TotalMigratedFolderCount;
                                siteDetailedSummary.TotalListItemCount = _siteSettingsDetail.TotalListItemCount;
                                siteDetailedSummary.TotalMigratedListItemCount = _siteSettingsDetail.TotalMigratedListItemCount;
                                siteDetailedSummary.TotalDocumentLibraries = _siteSettingsDetail.TotalDocumentLibraries;
                                siteDetailedSummary.TotalMigratedDocumentLibraries = _siteSettingsDetail.TotalMigratedDocumentLibraries;
                                siteDetailedSummary.TotalListsCount = _siteSettingsDetail.TotalListsCount;
                                siteDetailedSummary.TotalMigratedListsCount = _siteSettingsDetail.TotalMigratedListsCount;
                                siteDetailedSummary.TotalSubsitesCount = _siteSettingsDetail.TotalSubsitesCount;
                                siteDetailedSummary.TotalMigratedSubsitesCount = _siteSettingsDetail.TotalMigratedSubsitesCount;
                                siteDetailedSummary.MigratedAssociatedSites = _siteSettingsDetail.MigratedAssociatedSites;
                                siteDetailedSummary.IsHubsite = _siteSettingsDetail.IsHubsite;
                                siteDetailedSummary.IsMigratedExternalUserPermission = _siteSettingsDetail.IsMigratedExternalUserPermission;
                                siteDetailedSummary.MigrationStatus = _siteSettingsDetail.MigrationStatus;
                                siteDetailedSummary.AppInstanceName = _siteSettingsDetail.AppInstanceName;
                                //siteDetailedSummary.JobName = _siteSettingsDetail.JobName;
                                siteDetailedSummaries.Add(siteDetailedSummary);
                            }

                        }
                        catch (Exception error_data)
                        {
                            log.Error(error_data,"MMSiteDetailedSummary");
                        }
                    }
                    if (siteDetailedSummaries != null && siteDetailedSummaries.Count > 0)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to DB";
                        var res = await Report_DBManager.RemoveAllDataFromDB("AllVMsSiteDetailedSummary", curPath + SummaryDBPath);
                        await Report_DBManager.AddRecordsUsingTransaction("AllVMsSiteDetailedSummary", siteDetailedSummaries, curPath + SummaryDBPath);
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
        public async Task<dynamic> getSiteSize(string siteUrl,string tokenKey)
        {
            PsRunSpace psRunSpace = new PsRunSpace();
            await TokenValidation.connectPnpOnline(siteUrl, tokenKey, psRunSpace, "admin");
            var res = psRunSpace.GetSiteStorage(siteUrl,true);
            if(res != null)
            {
                return res.StorageUsageCurrent;
            } 
            else
            {
                return null;
            }
        }
        public async Task<string> resolveMigratedSiteReportNew(List<SiteInfo> SiteSettings, List<string> migratedSites)
        {
            List<MigratedSitesInfoNew> migratedSitesSummary = new List<MigratedSitesInfoNew>();
            try
            {
                Report_DBManager.CreateTables("SharePointSiteSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var site in migratedSites)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get site settings - site " + ++i + " of " + migratedSites.Count;
                        MigratedSitesInfoNew siteInfo = new MigratedSitesInfoNew();
                        List<SiteInfo> settings = SiteSettings.Where(xx => xx.SourceSiteId.Equals(site)).ToList();
                        siteInfo.SourceSiteName = settings[0].SourceSiteName;
                        siteInfo.SourceSiteId = settings[0].SourceSiteId;
                        siteInfo.SourceSiteUrl = settings[0].SourceSiteUrl;
                        siteInfo.SourceSiteType = settings[0].SourceSiteType;
                        List<string> tarSiteName = new List<string>();
                        List<string> tarSiteUrl = new List<string>();
                        List<string> tarSiteId = new List<string>();
                        List<string> tarSiteType = new List<string>();
                        List<string> jobName = new List<string>();
                        List<string> migrationApproach = new List<string>();
                        List<dynamic> LibrarySettings = new List<dynamic>();
                        List<dynamic> ListSettings = new List<dynamic>();
                        List<dynamic> migratedLists = new List<dynamic>();
                        List<dynamic> migratedLibrary = new List<dynamic>();
                        List<dynamic> ListItems = new List<dynamic>();
                        List<dynamic> LibraryFiles = new List<dynamic>();
                        List<dynamic> LibraryFolders = new List<dynamic>();
                        List<dynamic> migratedListItems = new List<dynamic>();
                        List<dynamic> migratedLibraryFiles = new List<dynamic>();
                        List<dynamic> migratedLibraryFolders = new List<dynamic>();
                        List<string> tarSiteSize = new List<string>();
                        List<SiteInfo> total_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                        List<SiteInfo> migrated_subSites = SiteSettings.Where(ss => ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.ParentWebUrl) && ss.SourceSiteUrl.Contains($"{settings[0].SourceSiteUrl}/")).ToList();
                        total_subSites = total_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        migrated_subSites = migrated_subSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        List<SiteInfo> migrated_associatedSites = SiteSettings.Where(ss => !ss.IsSubSite && !string.IsNullOrEmpty(ss.Status) && ss.Status == "Completed" && !string.IsNullOrEmpty(ss.SourceHubSiteId) && ss.SourceHubSiteId.Equals($"{settings[0].SourceSiteId}")).ToList();
                        migrated_associatedSites = migrated_associatedSites.GroupBy(x => x.SourceSiteId).Select(group => group.First()).ToList();
                        siteInfo.TotalSubsites = total_subSites.Count;
                        siteInfo.MigratedSubsites = migrated_subSites.Count;
                        siteInfo.MigratedAssociatedSites = migrated_associatedSites.Count;
                        siteInfo.SourceSiteSize = await getSiteSize(siteInfo.SourceSiteUrl, sourceSPToken);
                        var j = 0;
                        foreach (var xx in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving site settings - site " + i + " of " + migratedSites.Count + " - site settings " + ++j + " of " + settings.Count;
                            //jobName.Add(xx.JobName);
                            if (xx.SitePicOption == "NewSite")
                            {
                                //tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle} ({ xx.JobName})");
                                tarSiteName.Add($"{xx.NewSiteSetting.SiteTitle}");
                                tarSiteType.Add(xx.NewSiteSetting.SiteType);
                                migrationApproach.Add($"{xx.SitePicOption}({xx.NewSiteSetting.SiteTitle})");
                            }
                            else
                            {
                                //tarSiteName.Add($"{xx.TargetSiteName}({ xx.JobName})");
                                tarSiteName.Add($"{xx.TargetSiteName}");
                                tarSiteType.Add(xx.TargetSiteType);
                                migrationApproach.Add($"{xx.SitePicOption}({xx.TargetSiteName})");
                            }
                            if (!string.IsNullOrEmpty(xx.TargetSiteUrl))
                            {
                                tarSiteId.Add(xx.TargetSiteId);
                                tarSiteUrl.Add(xx.TargetSiteUrl);
                                siteInfo.TargetSiteSize = await getSiteSize(xx.TargetSiteUrl, targetSPToken);
                            }
                            string requestQuery = $"SourceSiteId = '{xx.SourceSiteId}'";
                            //string sqlJobDbName = $"MigrationJob_{xx.JobId}.db";
                            //string sqlJobDbPath = Path.Combine(curPath + SPJobDBPath, sqlJobDbName);
                            string sqlJobDbName = $"MigrationTask_{xx.TaskId}.db";
                            string sqlJobDbPath = Path.Combine(curPath + SPTaskDBPath, sqlJobDbName);

                            //Total
                            string librarySettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_LibrarySettings", sqlJobDbPath);
                            List<dynamic> J_librarySettings = JsonConvert.DeserializeObject<List<dynamic>>(librarySettings);
                            LibrarySettings = LibrarySettings.Concat(J_librarySettings).ToList();
                            string listSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "SharePoint_ListSettings", sqlJobDbPath);
                            List<dynamic> J_listSettings = JsonConvert.DeserializeObject<List<dynamic>>(listSettings);
                            ListSettings = ListSettings.Concat(J_listSettings).ToList();
                            string listItems = await Report_DBManager.GetSPDataFromTable(requestQuery, "ListItemResult", sqlJobDbPath);
                            List<dynamic> J_listItems = JsonConvert.DeserializeObject<List<dynamic>>(listItems);
                            ListItems = ListItems.Concat(J_listItems).ToList();
                            string libraryFiles = await Report_DBManager.GetSPDataFromTable($"{requestQuery} AND Action = 'MigrateFile'", "LibraryFilesResult", sqlJobDbPath);
                            List<dynamic> J_libraryFiles = JsonConvert.DeserializeObject<List<dynamic>>(libraryFiles);
                            LibraryFiles = LibraryFiles.Concat(J_libraryFiles).ToList();
                            string libraryFolders = await Report_DBManager.GetSPDataFromTable($"{requestQuery} AND Action = 'MigrateFolder'", "LibraryFilesResult", sqlJobDbPath);
                            List<dynamic> J_libraryFolders = JsonConvert.DeserializeObject<List<dynamic>>(libraryFolders);
                            LibraryFolders = LibraryFolders.Concat(J_libraryFolders).ToList();

                            //Migrated
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateDocumentLibrary' AND (StatusCode = '0' OR StatusCode ='05')";
                            string library = await Report_DBManager.GetSPDataFromTable(requestQuery, "Library_ActionResults", sqlJobDbPath);
                            List<dynamic> J_library = JsonConvert.DeserializeObject<List<dynamic>>(library);
                            migratedLibrary = migratedLibrary.Concat(J_library).ToList();
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateGenericList' AND (StatusCode = '0' OR StatusCode ='05')";
                            string list = await Report_DBManager.GetSPDataFromTable(requestQuery, "List_ActionResults", sqlJobDbPath);
                            List<dynamic> J_list = JsonConvert.DeserializeObject<List<dynamic>>(list);
                            migratedLists = migratedLists.Concat(J_list).ToList();
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011')";
                            string listItem = await Report_DBManager.GetSPDataFromTable(requestQuery, "ListItemResult", sqlJobDbPath);
                            List<dynamic> J_listItem = JsonConvert.DeserializeObject<List<dynamic>>(listItem);
                            migratedListItems = migratedListItems.Concat(J_listItem).ToList();
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateFile' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011' OR StatusCode ='242' OR StatusCode ='249')";
                            string libraryFile = await Report_DBManager.GetSPDataFromTable(requestQuery, "LibraryFilesResult", sqlJobDbPath);
                            List<dynamic> J_libraryFile = JsonConvert.DeserializeObject<List<dynamic>>(libraryFile);
                            migratedLibraryFiles = migratedLibraryFiles.Concat(J_libraryFile).ToList();
                            requestQuery = $"SourceSiteId = '{xx.SourceSiteId}' AND Action = 'MigrateFolder' AND (StatusCode = '0' OR StatusCode ='01' OR StatusCode ='02' OR StatusCode ='05' OR StatusCode ='011' OR StatusCode ='242' OR StatusCode ='249')";
                            string libraryFolder = await Report_DBManager.GetSPDataFromTable(requestQuery, "LibraryFilesResult", sqlJobDbPath);
                            List<dynamic> J_libraryFolder = JsonConvert.DeserializeObject<List<dynamic>>(libraryFolder);
                            migratedLibraryFolders = migratedLibraryFolders.Concat(J_libraryFolder).ToList();
                        }
                        LibrarySettings = LibrarySettings.GroupBy(x => x.SourceLibraryId).Select(group => group.First()).ToList();
                        ListSettings = ListSettings.GroupBy(x => x.SourceListId).Select(group => group.First()).ToList();
                        migratedLibrary = migratedLibrary.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        migratedLists = migratedLists.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        ListItems = ListItems.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        LibraryFiles = LibraryFiles.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        LibraryFolders = LibraryFolders.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        migratedListItems = migratedListItems.GroupBy(x => x.SourceItemId).Select(group => group.First()).ToList();
                        migratedLibraryFiles = migratedLibraryFiles.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        migratedLibraryFolders = migratedLibraryFolders.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        siteInfo.TotalLists = ListSettings.Count;
                        siteInfo.MigratedLists = migratedLists.Count;
                        siteInfo.TotalDocumentLibraries = LibrarySettings.Count;
                        siteInfo.MigratedDocumentLibraries = migratedLibrary.Count;
                        siteInfo.TotalListItemCount = ListItems.Count;
                        siteInfo.TotalMigratedListItemCount = migratedListItems.Count;
                        siteInfo.TotalFileCount = LibraryFiles.Count;
                        siteInfo.TotalMigratedFileCount = migratedLibraryFiles.Count;
                        siteInfo.TotalFolderCount = LibraryFolders.Count;
                        siteInfo.TotalMigratedFolderCount = migratedLibraryFolders.Count;
                        siteInfo.TargetSiteName = String.Join(";", tarSiteName);
                        siteInfo.TargetSiteId = String.Join(";", tarSiteId);
                        siteInfo.TargetSiteUrl = String.Join(";", tarSiteUrl);
                        siteInfo.TargetSiteType = String.Join(";", tarSiteType);
                        //siteInfo.JobName = String.Join(";", jobName);
                        siteInfo.MigrationApproach = String.Join(";", migrationApproach);
                        siteInfo.IsHubSite = settings.FindIndex(xx => xx.IsSourceHubSite == true) == -1 ? false : true;
                        siteInfo.MigrateExternalUserPermission = settings.FindIndex(xx => xx.IsMigrateExternalUser == true) == -1 ? false : true;
                        //siteInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed With Errors")) != -1 ? "Completed With Errors" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed With Warnings")) != -1 ? "Completed With Warnings" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        siteInfo.MigrationStatus = settings[0].TaskStatus;
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'SharePointSiteSummary' WHERE SourceSiteId = '{siteInfo.SourceSiteId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        siteInfo.Details = JsonConvert.SerializeObject(siteInfo);
                        migratedSitesSummary.Add(siteInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    await Report_DBManager.UpdateDataInTable("SharePointSiteDetailedSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                        //else
                        //{
                        //    await Report_DBManager.AddDataInTable("SharePointSiteDetailedSummary", siteInfo, curPath + SummaryDBPath);
                        //}
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex,"resolveSiteDetails");
                    }
                }
                if (migratedSitesSummary.Count > 0)
                {
                    var k = 0;
                    migratedSitesSummary.Reverse();
                    //migratedSitesSummary.Add(allTaskInfo);
                    migratedSitesSummary.Reverse();
                    foreach (MigratedSitesInfoNew siteSummary in migratedSitesSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedSitesSummary.Count + " Site Detail Summary Data";
                        await Report_DBManager.AddDataInTable("SharePointSiteSummary", siteSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedSiteReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedSitesSummary);
        }
        public async void  getProfilePath()
        {
            TokenValidation.CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            sourceTenantId = TokenValidation.GetTenantId("migrationSrcTenant_token");
            targetTenantId = TokenValidation.GetTenantId("migrationTrgtTenant_token");
            SummaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db";
            sumDBPath = curPath + SummaryDBPath;
            SPTaskDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\SharePointTask_{sourceTenantId}_{targetTenantId}_DB" : $"\\MigrationManager_DB\\SharePointTask_{sourceTenantId}_{targetTenantId}_DB";
            sqlDbPath = curPath + CommonDBPath;
            TokenValidation.sqlDbPath = curPath + TokenValidation.CommonDBPath;
        }

    }
}
