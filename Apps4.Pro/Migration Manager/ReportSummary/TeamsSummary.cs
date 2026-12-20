using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using static System.Data.Entity.Migrations.Model.UpdateDatabaseOperation;
using static System.Net.WebRequestMethods;
using System.Globalization;
using Microsoft.SharePoint.Client;
using SharepointMigration;
using SharepointMigration.common;
using PnP.Core.Model.SharePoint;
using System.Diagnostics;
using System.Reflection;
using Serilog;

namespace ReportSummary
{
    public class TeamsSummary
    {
        private static readonly ILogger log = Serilog.Log.ForContext<TeamsSummary>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(TeamsSummary));
        public static Report_DBManager dbManager;
        private static Dictionary<string, dynamic> migSettingsDictionary = new Dictionary<string, dynamic>();
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        private static string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string StorageGraphToken = "migrationTrgtTenant_token";
        public static string StorageGraphSPToken = "migrationTrgtTenant_sp_token";
        public static string SourceSharePointRestAPIToken = "migrationSrcTenant_sp_token";
        public static string TargetSharePointRestAPIToken = "migrationTrgtTenant_sp_token";
        public static string SourceToken = "migrationSrcTenant_token";
        public static string TargetToken = "migrationTrgtTenant_token";
        public static string siteURL = "";
        public static string configPath = ".\\ReportSummary\\Config.json";
        public static string TeamsInfoFromAllRunningVMs = "TeamsInfoFromAllRunningVMs";
        public string sqlDbPath = string.Empty;
        TeamTokenDetail token_Info = new TeamTokenDetail();
        //token
        public static string sourceTenantId = string.Empty;
        public static string targetTenantId = string.Empty;
        public static string TaskSettingsTableName = string.Empty;
        public static string SummaryDBPath = string.Empty;
        public static string TeamsTaskDBPath = string.Empty;
        public static string SourceAppdataDBPath = string.Empty;
        public static string sumDBPath = string.Empty;
        //NotUsed
        //public static string SummaryDBPath1 = "\\AppData\\MigrationManagerSummary.db";
        //public static string AppDataDBPath = "\\AppData\\ApplicationTenantData_DB.db";
        //public const string TeamsJobDBPath = "\\MigrationManager_DB\\TeamsJob_DB";
        //public const string TeamsTaskDBPath1 = "\\MigrationManager_DB\\TeamsTask_DB";
        //public static string TeamsCommonDBPath = "\\AppData\\SharePoint\\Teams_Common_DB.db";
        public async Task<dynamic> getTeamsSummaryReport(string report)
        {
            try
            {
                dbManager = new Report_DBManager();
                getProfilePath();
                string selectedColumns = "Details";
                TaskSettingsTableName = $"TaskSettings_{sourceTenantId}_{targetTenantId}";
                SummaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db";
                Report_DBManager.GetDBConnection(sumDBPath);
                Report_DBManager.CreateDatabaseAndTable(sumDBPath);
                string requestQuery = $"TaskType = 'Teams' OR TaskType = 'Channels'";
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get Teams Job";
                //string jobSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "JobSettings", sqlDbPath,selectedColumns);
                string taskSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, TaskSettingsTableName, sqlDbPath, selectedColumns);
                //List<JobSettings> JobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(taskSettings);
                List<TaskSettings> TaskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(taskSettings);
                List<TeamSettings> TeamSettings = new List<TeamSettings>();
                List<string> migratedTeams = new List<string>();
                var i = 0;
                foreach (var task in TaskSettings)
                {
                    //requestQuery = $"JobId = '{job.JobId}'";
                    //string sqlJobDbName = $"MigrationJob_{job.JobId}.db";
                    //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath,sqlJobDbName);
                    requestQuery = $"TaskId = '{task.TaskId}'";
                    string sqlJobDbName = $"MigrationTask_{task.TaskId}.db";
                    string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                    CommonUtil.migrationStatus.ProgressMsg = "Get Teams Settings - Job " + ++i + " of " + TaskSettings.Count;
                    string teamSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "TeamSettings", sqlJobDbPath);
                    List<TeamSettings> J_teamSettings = JsonConvert.DeserializeObject<List<TeamSettings>>(teamSettings);
                    if (task.MigrationSettings != null)
                    {
                        if (!migSettingsDictionary.ContainsKey(task.TaskId)) {
                            migSettingsDictionary.Add(task.TaskId, task.MigrationSettings);
                        }
                    }
                    foreach (TeamSettings t_Setting in J_teamSettings)
                    {
                        int index = migratedTeams.FindIndex(team => team.Equals(t_Setting.SourceTeamId));
                        if (index == -1)
                            migratedTeams.Add(t_Setting.SourceTeamId);
                        //t_Setting.JobName = job.JobName;
                        //t_Setting.JobStatus = job.JobStatus;
                        //t_Setting.JobId = job.JobId;
                        t_Setting.TaskStatus = task.TaskStatus;
                        t_Setting.TaskId = task.TaskId;
                        t_Setting.MigrationType = task.MigrationType;
                        t_Setting.TaskType = task.TaskType;
                        TeamSettings.Add(t_Setting);
                    }
                }
                if (report == "TeamsSummary")
                {
                    string teams = await resolveMigratedTeamsReportNew(TeamSettings, migratedTeams);
                    //string teams = await resolveMigratedTeamsReport(TeamSettings, migratedTeams);
                    // return CommonUtil.migrationStatus;
                    // return JsonConvert.DeserializeObject<List<dynamic>>(teams);
                }
                else
                {
                    string teams = await resolveMigratedTeamsDetailedReport(TeamSettings, migratedTeams, TaskSettings);
                    // return CommonUtil.migrationStatus;
                    // return JsonConvert.DeserializeObject<List<dynamic>>(teams);
                }

            }
            catch (Exception ex)
            {
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = ex.Message;
                log.Error(ex,"GetTeamsSummaryReport");
                throw;
            }
            return CommonUtil.migrationStatus;
        }

        public async Task<string> resolveMigratedTeamsReport(List<TeamSettings> TeamSettings, List<string> migratedTeams)
        {
            List<MigratedTeamsInfo> migratedTeamsSummary = new List<MigratedTeamsInfo>();
            try
            {
                Report_DBManager.CreateTables("TeamsSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var team in migratedTeams)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get team settings - team " + ++i + " of " + migratedTeams.Count;
                        MigratedTeamsInfo teamInfo = new MigratedTeamsInfo();
                        List<TeamSettings> settings = TeamSettings.Where(xx => xx.SourceTeamId.Equals(team)).ToList();
                        List<string> tarTeamName = new List<string>();
                        List<string> tarTeamId = new List<string>();
                        List<string> jobName = new List<string>();
                        var j = 0;
                        foreach (var set in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving team settings - team " + i + " of " + migratedTeams.Count + " - team settings " + ++j + " of " + settings.Count;
                            teamInfo.SourceTeamId = set.SourceTeamId;
                            teamInfo.SourceTeamName = set.SourceTeamName;
                            tarTeamId.Add(set.TargetTeamId);
                            tarTeamName.Add(set.TargetTeamName);
                            //jobName.Add(set.JobName);
                        }
                        teamInfo.TargetTeamId = string.Join(",", tarTeamId);
                        teamInfo.TargetTeamName = string.Join(",", tarTeamName);
                        //teamInfo.JobName = string.Join(",", jobName);
                        teamInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'TeamsSummary' WHERE SourceTeamId = '{teamInfo.SourceTeamId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        migratedTeamsSummary.Add(teamInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Updating data to DB - " + i + " of " + migratedTeams.Count;
                        //    await Report_DBManager.UpdateDataInTable("TeamsSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                        //else
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Adding data to DB - " + i + " of " + migratedTeams.Count; ;
                        //    await Report_DBManager.AddDataInTable("TeamsSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                        //CommonUtil.migrationStatus.Status = "Completed";
                    } catch (Exception ex)
                    {
                        log.Error(ex,"Resolve team");
                    }
                }
                if (migratedTeamsSummary.Count > 0)
                {
                    var k = 0;
                    foreach (MigratedTeamsInfo tmSummary in migratedTeamsSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedTeamsSummary.Count + " Team Summary Data";
                        await Report_DBManager.AddDataInTable("TeamsSummary", tmSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedTeamsReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedTeamsSummary);
        }

        public async Task<string> resolveMigratedTeamsDetailedReport(List<TeamSettings> TeamSettings, List<string> migratedTeams, List<TaskSettings> taskSettings)
        {
            List<MigratedTeamsDetailedReportInfo> migratedTeamsDeailedSummary = new List<MigratedTeamsDetailedReportInfo>();
            try
            {
                Report_DBManager.CreateTables("TeamsDetailedSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var team in migratedTeams)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get team settings - team " + ++i + " of " + migratedTeams.Count;
                        MigratedTeamsDetailedReportInfo teamInfo = new MigratedTeamsDetailedReportInfo();
                        List<TeamSettings> settings = TeamSettings.Where(xx => xx.SourceTeamId.Equals(team)).ToList();
                        List<string> tarTeamName = new List<string>();
                        List<string> tarTeamId = new List<string>();
                        List<string> jobName = new List<string>();
                        List<string> migApp = new List<string>();
                        List<dynamic> allTabsSettings = new List<dynamic>();
                        List<dynamic> channelSettings = new List<dynamic>();
                        List<dynamic> migratedChannels = new List<dynamic>();
                        List<dynamic> conversationSettings = new List<dynamic>();
                        List<dynamic> filesSettings = new List<dynamic>();
                        List<dynamic> J_chanSettings = new List<dynamic>();
                        List<dynamic> J_tabSettings = new List<dynamic>();

                        teamInfo.SourceTeamId = settings[0].SourceTeamId;
                        teamInfo.SourceTeamName = settings[0].SourceTeamName;
                        var j = 0;
                        foreach (var set in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving team settings - team " + i + " of " + migratedTeams.Count + " - team settings " + ++j + " of " + settings.Count;
                            //string sqlJobDbName = $"MigrationJob_{set.JobId}.db";
                            //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                            string sqlJobDbName = $"MigrationTask_{set.TaskId}.db";
                            string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                            string requestQuery = $"SourceTeamId = '{set.SourceTeamId}'";

                            //Channels
                            if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                            {
                                string chanSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_ChannelSettings", sqlJobDbPath);
                                J_chanSettings = JsonConvert.DeserializeObject<List<dynamic>>(chanSettings);
                                //channelSettings = channelSettings.Concat(J_chanSettings).ToList();
                            } else
                            {
                                dynamic channels = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels", "migrationSrcTenant_teams_graphtoken");
                                List<dynamic> channelInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(channels.value));
                                if (migSettingsDictionary[set.TaskId] != null)
                                {
                                    MigrationSettings migSet = JsonConvert.DeserializeObject<MigrationSettings>(JsonConvert.SerializeObject(migSettingsDictionary[set.TaskId]));
                                    if (!migSet.IncludePrivateChannels)
                                    {
                                        channelInfo = channelInfo.Where(x => (x.MembershipType == "Standard" || x.MembershipType == "Shared")).ToList();
                                    }
                                }
                                foreach (var chan in channelInfo)
                                {
                                    BasicChannelInfo channel = new BasicChannelInfo();
                                    channel.SourceChannelId = chan.id;
                                    channel.SourceChannelName = chan.displayName;
                                    channel.ChannelPicOption = "NewChannel";
                                    channel.SourceChannelMembershipType = chan.membershipType;
                                    //channel.JobId = set.JobId;
                                    channel.TaskId = set.TaskId;
                                    channel.MigrationType = set.MigrationType;
                                    //channel.JobStatus = set.JobStatus;
                                    channel.TaskStatus = set.TaskStatus;
                                    J_chanSettings.Add(channel);
                                    dynamic tabs = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels/" + channel.SourceChannelId + "/tabs?$expand=teamsApp", "migrationSrcTenant_teams_graphtoken");
                                    List<dynamic> tabInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(tabs.value));
                                    if (tabInfo != null && tabInfo.Count > 0)
                                    {
                                        foreach (var t in tabInfo)
                                        {
                                            BasicTabInfo tab = new BasicTabInfo();
                                            tab.SourceTabName = t.displayName;
                                            tab.SourceTabId = t.id;
                                            tab.Tab = t.teamsApp.displayName;
                                            //tab.JobId = set.JobId;
                                            tab.TaskId = set.TaskId;
                                            tab.MigrationType = set.MigrationType;
                                            //tab.JobStatus = set.JobStatus;
                                            tab.TaskStatus = set.TaskStatus;
                                            J_tabSettings.Add(tab);
                                        }
                                    }
                                }
                            }
                            //tabs
                            if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                            {
                                string tabSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_TabSettings", sqlJobDbPath);
                                J_tabSettings = JsonConvert.DeserializeObject<List<dynamic>>(tabSettings);
                                //allTabsSettings = allTabsSettings.Concat(J_tabSettings).ToList();
                            }

                            foreach (var channel in J_chanSettings)
                            {
                                int index = channelSettings.FindIndex(xx => xx.SourceChannelId == channel.SourceChannelId.ToString());
                                if (index == -1)
                                {
                                    channelSettings.Add(channel);

                                }
                                //else if (channel.ChannelPicOption == "NewChannel" && channelSettings[index].ChannelPicOption == "ExistingChannel")
                                else
                                {
                                    //bool isNew = await getLatestJob(channelSettings[index], channel,JobSettings);
                                    //if (isNew)
                                    //{
                                    channelSettings[index] = channel;
                                    //}
                                }
                                if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("MigrationType") == null)
                                {
                                    requestQuery = $"SourceChannelId = '{channel.SourceChannelId}'";
                                    //Conversation
                                    string conSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "ConversationResult", sqlJobDbPath);
                                    List<dynamic> J_conSettings = JsonConvert.DeserializeObject<List<dynamic>>(conSettings);
                                    conversationSettings = conversationSettings.Concat(J_conSettings).ToList();

                                    //Files
                                    string fileSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "FilesResult", sqlJobDbPath);
                                    List<dynamic> J_fileSettings = JsonConvert.DeserializeObject<List<dynamic>>(fileSettings);
                                    filesSettings = filesSettings.Concat(J_fileSettings).ToList();
                                }
                            }
                            foreach (var tab in J_tabSettings)
                            {
                                int index = allTabsSettings.FindIndex(xx => xx.SourceTabId == tab.SourceTabId.ToString());
                                if (index == -1)
                                {
                                    allTabsSettings.Add(tab);
                                }
                                else
                                {
                                    //bool isNew = await getLatestJob(allTabsSettings[index], tab, JobSettings);
                                    //if (isNew)
                                    //{
                                    allTabsSettings[index] = tab;
                                    //}
                                }
                            }
                            tarTeamId.Add(set.TargetTeamId);
                            //tarTeamName.Add(set.TargetTeamName + "(" + set.JobName + ")");
                            //jobName.Add(set.JobName);
                            //migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + "(" + set.JobName + "))");
                            tarTeamName.Add(set.TargetTeamName);
                            migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + ")");
                        }

                        //channelSettings = channelSettings.GroupBy(x => x.SourceChannelId).Select(group => group.First()).ToList();
                        teamInfo.TotalChannels = channelSettings.Count;
                        foreach (var channel in channelSettings)
                        {
                            if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("JobStatus") == null)
                            {
                                //string sqlJobDbName = $"MigrationJob_{channel.JobId}.db";
                                //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                                string sqlJobDbName = $"MigrationTask_{channel.TaskId}.db";
                                string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                                if (channel.ChannelPicOption == "NewChannel")
                                {
                                    string requestQuery = $"SELECT COUNT(*) FROM 'Channel_ActionResults' WHERE SourceChannelId = '{channel.SourceChannelId}' AND Action = 'AddChannel' AND StatusCode = '0'";
                                    string response = await Report_DBManager.GetDataFromSQLQuery(requestQuery, sqlJobDbPath, "Channel_ActionResults");
                                    Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                    if (count != null && count.COUNT > 0)
                                    {
                                        if (channel.SourceChannelMembershipType == "standard")
                                            teamInfo.TotalMigratedStandardChannels = teamInfo.TotalMigratedStandardChannels + 1;
                                        else if (channel.SourceChannelMembershipType == "private")
                                            teamInfo.TotalMigratedPrivateChannels = teamInfo.TotalMigratedPrivateChannels + 1;
                                        else
                                            teamInfo.TotalMigratedSharedChannels = teamInfo.TotalMigratedSharedChannels + 1;
                                    }

                                }
                                else
                                {
                                    if (channel.SourceChannelMembershipType == "standard")
                                        teamInfo.TotalMigratedStandardChannels = teamInfo.TotalMigratedStandardChannels + 1;
                                    else if (channel.SourceChannelMembershipType == "private")
                                        teamInfo.TotalMigratedPrivateChannels = teamInfo.TotalMigratedPrivateChannels + 1;
                                    else
                                        teamInfo.TotalMigratedSharedChannels = teamInfo.TotalMigratedSharedChannels + 1;
                                }
                            }
                        }
                        teamInfo.TotalMigratedChannels = teamInfo.TotalMigratedStandardChannels + teamInfo.TotalMigratedPrivateChannels + teamInfo.TotalMigratedSharedChannels;
                        //tabs
                        //allTabsSettings = allTabsSettings.GroupBy(x => x.SourceTabId).Select(group => group.First()).ToList();
                        List<dynamic> J_wikiTabSettings = allTabsSettings.Where(xx => xx.Tab == "Wiki").ToList();
                        teamInfo.TotalWikiTabs = J_wikiTabSettings.Count;
                        foreach (var wiki in J_wikiTabSettings)
                        {
                            if (wiki.GetType().GetProperty("MigrationType") == null && wiki.GetType().GetProperty("JobStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{wiki.JobId}.db";
                                string jobDbName = $"MigrationTask_{wiki.TaskId}.db";
                                string query = $"SELECT COUNT(*) FROM 'MigrateWikiTab' WHERE SourceItemId = '{wiki.SourceTabId}' AND Action = 'MigrateWikiTab' AND StatusCode = '0'";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWikiTab");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedWikiTabs = teamInfo.TotalMigratedWikiTabs + 1;
                            }
                        }

                        List<dynamic> J_onenoteTabSettings = allTabsSettings.Where(xx => xx.Tab == "OneNote").ToList();
                        teamInfo.TotalOnenoteTabs = J_onenoteTabSettings.Count;
                        foreach (var note in J_onenoteTabSettings)
                        {
                            if (note.GetType().GetProperty("MigrationType") == null && note.GetType().GetProperty("JobStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{note.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{note.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'TeamOneNoteActionResult' WHERE SourceNoteId = '{note.SourceOneNoteId}' AND Action = 'MigrateOneNoteTab' AND StatusCode = '0'"; string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamOneNoteActionResult");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedOnenoteTabs = teamInfo.TotalMigratedOnenoteTabs + 1;
                            }
                        }

                        List<dynamic> J_plannerTabSettings = allTabsSettings.Where(xx => xx.Tab == "Tasks by Planner and To Do").ToList();
                        teamInfo.TotalPlannerTabs = J_plannerTabSettings.Count;
                        foreach (var plan in J_plannerTabSettings)
                        {
                            if (plan.GetType().GetProperty("MigrationType") == null && plan.GetType().GetProperty("JobStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{plan.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{plan.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'TeamPlannerTabActionResult' WHERE SourcePlanId = '{plan.SourcePlanId}' AND StatusCode = '0'";
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamPlannerTabActionResult");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedPlannerTabs = teamInfo.TotalMigratedPlannerTabs + 1;
                            }
                        }

                        List<dynamic> J_whiteboardTabSettings = allTabsSettings.Where(xx => xx.Tab == "WhiteboardTab").ToList();
                        teamInfo.TotalWhiteboardTabs = J_whiteboardTabSettings.Count;
                        foreach (var board in J_whiteboardTabSettings)
                        {
                            if (board.GetType().GetProperty("MigrationType") == null && board.GetType().GetProperty("JobStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{board.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{board.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'MigrateWhiteBoardTab' WHERE SourceItemId = '{board.SourceTabId}' AND Action = 'MigrateWhiteBoardTab' AND StatusCode = '0'";
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWhiteBoardTab");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedWhiteboardTabs = teamInfo.TotalMigratedWhiteboardTabs + 1;
                            }
                        }

                        //Conversation
                        conversationSettings = conversationSettings.GroupBy(x => x.SourceMessageId).Select(group => group.First()).ToList();
                        teamInfo.TotalConversations = conversationSettings.Count;
                        var migratedConversation = conversationSettings.Where(xx => xx.StatusCode == '0' || xx.StatusCode == "09").ToList();
                        teamInfo.TotalMigratedConversations = migratedConversation.Count;

                        //Files
                        filesSettings = filesSettings.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        teamInfo.TotalFiles = filesSettings.Count;
                        var migratedFiles = filesSettings.Where(xx => xx.StatusCode == '0').ToList();
                        teamInfo.TotalMigratedFiles = migratedFiles.Count;

                        string requestQuery1 = $"TeamId = '{teamInfo.SourceTeamId}'";
                        string tmDetail = await Report_DBManager.GetSPDataFromTable(requestQuery1, "SourceTenantTeams", curPath + SourceAppdataDBPath);
                        if (tmDetail != null)
                        {
                            List<dynamic> TeamDetail = JsonConvert.DeserializeObject<List<dynamic>>(tmDetail);
                            if (TeamDetail.Count > 0)
                                teamInfo.IsArchivedTeam = TeamDetail[0].IsArchived;
                        }
                        teamInfo.TargetTeamId = string.Join(",", tarTeamId);
                        teamInfo.TargetTeamName = string.Join(",", tarTeamName);
                        //teamInfo.JobName = string.Join(",", jobName);
                        teamInfo.MigrationApproach = string.Join(";", migApp);
                        teamInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'TeamsDetailedSummary' WHERE SourceTeamId = '{teamInfo.SourceTeamId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        migratedTeamsDeailedSummary.Add(teamInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Updating data to DB - " + i + " of " + migratedTeams.Count;
                        //    await Report_DBManager.UpdateDataInTable("TeamsDetailedSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                        //else
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Adding data to DB - " + i + " of " + migratedTeams.Count;
                        //    await Report_DBManager.AddDataInTable("TeamsDetailedSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex,"Resolve team detail");
                    }
                }
                if (migratedTeamsDeailedSummary.Count > 0)
                {
                    var k = 0;
                    foreach (MigratedTeamsDetailedReportInfo tmSummary in migratedTeamsDeailedSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedTeamsDeailedSummary.Count + " Team Detail Summary Data";
                        await Report_DBManager.AddDataInTable("TeamsDetailedSummary", tmSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedTeamsDetailedReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedTeamsDeailedSummary);
        }
        public async Task<bool> getLatestJob(dynamic OldResult, dynamic NewResult, List<JobSettings> JobSettings)
        {
            JobSettings OldResultJobSettings = JobSettings.Find(xx => xx.JobId.ToString().Equals(OldResult.JobId.ToString()));
            string OldResultRunTime = OldResultJobSettings.JobLastRunTime != null ? OldResultJobSettings.JobLastRunTime : OldResultJobSettings.JobCreatedTime;
            JobSettings NewResultJobSettings = JobSettings.Find(xx => xx.JobId.ToString().Equals(NewResult.JobId.ToString()));
            string NewResultRunTime = NewResultJobSettings.JobLastRunTime != null ? NewResultJobSettings.JobLastRunTime : NewResultJobSettings.JobCreatedTime;
            DateTime oldTime = Convert.ToDateTime(OldResultRunTime);
            //System.DateTime newTime = Convert.ToDateTime(NewResultRunTime);
            //DateTime OldTime = TimeZoneInfo.ConvertTimeToUtc(OldResultRunTime);
            //DateTime NewTime = TimeZoneInfo.ConvertTimeToUtc(NewResultRunTime);
            //if (Convert.ToDateTime(OldResultRunTime) < Convert.ToDateTime(NewResultRunTime)) {
            //DateTime Old = DateTime.Parse(OldResultRunTime.ToString());
            //DateTime New = DateTime.Parse(NewResultRunTime.ToString());
            //DateTime Old = TimeZoneInfo.ConvertTimeToUtc(DateTime.ParseExact(OldResultRunTime, "ddd MMM dd yyyy HH:mm:ss",null), TimeZoneInfo.Local);
            DateTime New = TimeZoneInfo.ConvertTimeToUtc(DateTime.ParseExact(NewResultRunTime, "ddd MMM dd yyyy HH:mm:ss", CultureInfo.InvariantCulture), TimeZoneInfo.Local);
            if (oldTime < New) {
                return true;
            } else
            {
                return false;
            }
        }
        public async Task<dynamic> getByGraphApi(string url, string tokenKey, string type = null)
        {
            string token = await tokenValidation(tokenKey);
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
            if (type != null && type != "Unified")
                client.DefaultRequestHeaders.Add("ConsistencyLevel", "eventual");
            var resp = await client.GetAsync(url);
            string result = resp.Content.ReadAsStringAsync().Result;
            var obj = JsonConvert.DeserializeObject<dynamic>(result);
            return obj;
        }
        public async Task<string> tokenValidation(string tokenKey, Boolean isRefreshoken = false)
        {
            try
            {
                string clientId = "d5f29bf3-d37c-4dc9-9aaa-d37ec40450a8";
                dynamic tokenInfo = token_Info.migrationSrcTenant_teams_graphtoken;
                if (tokenInfo == null)
                {
                    //string sqlDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc"), "Apps4Pro_Migration_Manager_DB.db");
                    string token = await Report_DBManager.GetDataFromGeneralDB(tokenKey, "General_Settings", sqlDbPath);
                    tokenInfo = JsonConvert.DeserializeObject<TokenDetail>(token);
                    tokenInfo.token = await EncryptDecrypt.DecryptSPToken(tokenInfo.token);
                    tokenInfo.refreshToken = await EncryptDecrypt.DecryptSPToken(tokenInfo.refreshToken);
                }
                string accesToken = tokenInfo.token;
                DateTime tokenValid = DateTime.Parse(tokenInfo.ValidTo).ToUniversalTime();
                DateTime currentTime = DateTime.UtcNow;
                DateTime x5MinsLater = currentTime.AddMinutes(5);
                if (tokenValid <= x5MinsLater || isRefreshoken)
                {
                    string settings = await Report_DBManager.GetDataFromGeneralDB("customAzureAppSettings", "General_Settings", sqlDbPath);
                    if (!string.IsNullOrEmpty(settings))
                    {
                        dynamic azureAppSettings = JsonConvert.DeserializeObject<AzureTokenInfo>(settings);
                        if (tokenKey == "migrationSrcTenant_teams_graphtoken")
                        {
                            if (!string.IsNullOrEmpty(azureAppSettings.SourceDelegatedTokenConfiguration?.ClientId))
                            {
                                clientId = azureAppSettings.SourceDelegatedTokenConfiguration?.ClientId;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(azureAppSettings.TargetDelegatedTokenConfiguration?.ClientId))
                            {
                                clientId = azureAppSettings.TargetDelegatedTokenConfiguration?.ClientId;
                            }
                        }
                    }
                    string scope = "offline_access+ChannelMessage.Read.All+Group.Read.All+TeamSettings.Read.All+ChannelSettings.Read.All+TeamsTab.Read.All+ChannelMember.ReadWrite.All+profile+openid";
                    AuthResult refreshToken = new AuthResult();
                    lock (refreshToken)
                    {
                        refreshToken = AcquireTokenWithRefreshTokenV2Async(tokenInfo.refreshToken, clientId, scope).Result;
                    }
                    if (refreshToken != null)
                    {
                        accesToken = refreshToken.access_token;
                        var jwtToken = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(refreshToken.access_token);
                        tokenInfo.ValidTo = string.Format("{0:yyyy-MM-ddTHH:mm:ss.FFFZ}", jwtToken.ValidTo);
                        tokenInfo.refreshToken = refreshToken.refresh_token;
                        tokenInfo.token = refreshToken.access_token;
                        await updatedEncryptedTokenInfo(JsonConvert.DeserializeObject<TokenDetail>(JsonConvert.SerializeObject(tokenInfo)));
                    }
                }
                token_Info.migrationSrcTenant_teams_graphtoken = tokenInfo;
                return accesToken;
            }
            catch (Exception ex)
            {
                log.Error(ex,"tokenValidation");
                throw;
            }
        }
        public static async Task<AuthResult> AcquireTokenWithRefreshTokenV2Async(string refresh_token, string clientId, string scope)
        {
            //log.Info($"{logPrefix}-AcquireTokenWithRefreshTokenV2Async function initiated...");
            try
            {
                HttpClient client = new HttpClient();

                string payloadString = $"grant_type=refresh_token&client_id={clientId}&refresh_token={refresh_token}&scope={scope}";
                StringContent payload = new StringContent(payloadString, Encoding.UTF8, "application/x-www-form-urlencoded");
                using (var resp = await client.PostAsync("https://login.microsoftonline.com/common/oauth2/v2.0/token", payload))
                {
                    if (resp.IsSuccessStatusCode)
                    {
                        var json = await resp.Content.ReadAsStringAsync();
                        AuthResult result = JsonConvert.DeserializeObject<AuthResult>(json);
                        //log.Info(logPrefix);
                        //log.Info(String.Format("AcquireTokenWithRefreshTokenV2Async - token", result));
                        return result;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                //log.Error($"{logPrefix}-AcquireTokenWithRefreshTokenV2Async", e);
                throw e;
            }
        }
        public async Task updatedEncryptedTokenInfo(TokenDetail tokenInfo)
        {
            //string sqlDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc"), "Apps4Pro_Migration_Manager_DB.db");
            tokenInfo.token = await EncryptDecrypt.EncryptSPToken(tokenInfo.token);
            tokenInfo.refreshToken = await EncryptDecrypt.EncryptSPToken(tokenInfo.refreshToken);
            GraphTokenDetail graphTokenDetail = new GraphTokenDetail
            {
                key_Setting = tokenInfo.key_Setting,
                Value = JsonConvert.SerializeObject(tokenInfo)
            };

            await Report_DBManager.UpdateDataInTable("key_Setting", tokenInfo.key_Setting, graphTokenDetail, "General_Settings", sqlDbPath);
        }
        public async void SyncTeamsMigratedDetails()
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
                    Apps4ProMigrationManagerRunningVMs _apps4proMachineSetting = new Apps4ProMigrationManagerRunningVMs { AppInstanceName = storage_settings.AppInstanceName, Status = "InProgress", TeamDetails = JsonConvert.SerializeObject(new { Status = "InProgress", LastSyncDateTime = DateTime.Now.ToString() }) };
                    _apps4proMachineSetting.Details = JsonConvert.SerializeObject(_apps4proMachineSetting);
                    apps4proMachineSetting = _apps4proMachineSetting;
                    addOrUpdateSyncData(apps4proMachineSetting);
                    await UpdateSyncStatus(apps4proMachineSetting, storage_settings);
                    List<TeamsInfoFromAllRunningVMsWrapper> results = new List<TeamsInfoFromAllRunningVMsWrapper>();
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    PrivateChatsInfoFromAllRunningVMsWrapper privateChatSettingsDetails = new PrivateChatsInfoFromAllRunningVMsWrapper();
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Team Settings";
                    results = await resolveAllVMsTeamsDetail(apps4proMachineSetting);
                    CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Fetching Data From List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string listDataStr = await ReportDataSummary.getReportSummaryFromList(siteURL, TeamsInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    List<TeamsInfoFromAllRunningVMsWrapper> listData = JsonConvert.DeserializeObject<List<TeamsInfoFromAllRunningVMsWrapper>>(listDataStr);
                    List<TeamsInfoFromAllRunningVMsWrapper> AddlistItems = new List<TeamsInfoFromAllRunningVMsWrapper>();
                    List<TeamsInfoFromAllRunningVMsWrapper> UpdatelistItems = new List<TeamsInfoFromAllRunningVMsWrapper>();
                    log.Error("All ListItems" + listData.Count);
                    foreach (TeamsInfoFromAllRunningVMsWrapper _listItem in results)
                    {
                        log.Error("ListItem" + _listItem.SourceTeamId);
                        TeamsInfoFromAllRunningVMsWrapper listInSP = listData.Find(res => res.AppInstanceName == _listItem.AppInstanceName && res.SourceTeamId == _listItem.SourceTeamId);
                        if (listInSP != null)
                        {
                            log.Error("Update ListItem" + _listItem.SourceTeamId);
                            _listItem.ID = listInSP.ID;
                            UpdatelistItems.Add(_listItem);
                        }
                        else
                        {
                            log.Error("Add ListItem" + _listItem.SourceTeamId);
                            AddlistItems.Add(_listItem);
                        }
                    }
                    log.Error("Add ListItem" + AddlistItems.Count);
                    log.Error("Add ListItem" + UpdatelistItems.Count);
                    if (AddlistItems.Count > 0)
                    {
                        log.Error("Add ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data - Creating List...";
                        await CreateListIfNotExist(TeamsInfoFromAllRunningVMs, storage_settings);
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, TeamsInfoFromAllRunningVMs, "Add", StorageGraphSPToken, JsonConvert.SerializeObject(AddlistItems), CommonUtil.migrationStatus);
                    }
                    if (UpdatelistItems.Count > 0)
                    {
                        log.Error("Update ListItem started");
                        CommonUtil.migrationStatus.ProgressMsg = "Updating Sync Data";
                        await ReportDataSummary.updateReportSummaryIntoList(siteURL, TeamsInfoFromAllRunningVMs, "Update", StorageGraphSPToken, JsonConvert.SerializeObject(UpdatelistItems), CommonUtil.migrationStatus);
                    }
                    apps4proMachineSetting.Status = "Completed";
                    apps4proMachineSetting.TeamDetails = JsonConvert.SerializeObject(new { Status = "Completed", LastSyncDateTime = DateTime.Now.ToString() });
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
                    apps4proMachineSetting.TeamDetails = JsonConvert.SerializeObject(new { Status = "Failed", LastSyncDateTime = DateTime.Now.ToString() });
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
                    } else if (listName == TableName.Apps4ProMigrationManagerRunningVMs)
                    {
                        ColumnSett = config.Apps4ProMigrationManagerRunningVMsColumns;
                    }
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
        public async Task<List<TeamsInfoFromAllRunningVMsWrapper>> resolveAllVMsTeamsDetail(Apps4ProMigrationManagerRunningVMs apps4ProMigrationManagerRunningVMs)
        {
            List<TeamsInfoFromAllRunningVMsWrapper> result = new List<TeamsInfoFromAllRunningVMsWrapper>();
            dbManager = new Report_DBManager();
            getProfilePath();
            string selectedColumns = "Details";
            string requestQuery = $"JobType = 'Teams' OR JobType = 'Channels'";
            CommonUtil.migrationStatus.Status = "InProgress";
            CommonUtil.migrationStatus.ProgressMsg = "Get Teams Job";
            //string jobSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "JobSettings", sqlDbPath, selectedColumns);
            string taskSettings = await Report_DBManager.GetSPDataFromTable(null, TaskSettingsTableName, sqlDbPath, selectedColumns);
            //List<JobSettings> JobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(jobSettings);
            List<TaskSettings> TaskSettings = JsonConvert.DeserializeObject<List<TaskSettings>>(taskSettings);
            List<TeamSettings> TeamSettings = new List<TeamSettings>();
            List<string> migratedTeams = new List<string>();
            var i = 0;
            foreach (var task in TaskSettings)
            {
                //requestQuery = $"JobId = '{job.JobId}'";
                //string sqlJobDbName = $"MigrationJob_{job.JobId}.db";
                //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                //CommonUtil.migrationStatus.ProgressMsg = "Get Teams Settings - Job " + ++i + " of " + JobSettings.Count;
                //string teamSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "TeamSettings", sqlJobDbPath);
                //List<TeamSettings> J_teamSettings = JsonConvert.DeserializeObject<List<TeamSettings>>(teamSettings);
                requestQuery = $"TaskId = '{task.TaskId}'";
                string sqlJobDbName = $"MigrationTask_{task.TaskId}.db";
                string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                CommonUtil.migrationStatus.ProgressMsg = "Get Teams Settings - Task " + ++i + " of " + TaskSettings.Count;
                string teamSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "TeamSettings", sqlJobDbPath);
                List<TeamSettings> J_teamSettings = JsonConvert.DeserializeObject<List<TeamSettings>>(teamSettings);
                if (task.MigrationSettings != null)
                {
                    if (!migSettingsDictionary.ContainsKey(task.TaskId))
                    {
                        migSettingsDictionary.Add(task.TaskId, task.MigrationSettings);
                    }
                }
                foreach (TeamSettings t_Setting in J_teamSettings)
                {
                    int index = migratedTeams.FindIndex(team => team.Equals(t_Setting.SourceTeamId));
                    if (index == -1)
                        migratedTeams.Add(t_Setting.SourceTeamId);
                    //t_Setting.JobName = job.JobName;
                    t_Setting.TaskStatus = task.TaskStatus;
                    t_Setting.TaskId = task.TaskId;
                    t_Setting.TaskType = task.TaskType;
                    t_Setting.MigrationType = task.MigrationType;
                    TeamSettings.Add(t_Setting);
                }
            }
            var k = 0;
            foreach (var team in migratedTeams)
            {
                try
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Get team settings - team " + ++k + " of " + migratedTeams.Count;
                    TeamsInfoFromAllRunningVMsWrapper teamInfo = new TeamsInfoFromAllRunningVMsWrapper();
                    MigratedTeamsDetailedReportInfo info = new MigratedTeamsDetailedReportInfo();
                    List<TeamSettings> settings = TeamSettings.Where(xx => xx.SourceTeamId.Equals(team)).ToList();
                    List<string> tarTeamName = new List<string>();
                    List<string> tarTeamId = new List<string>();
                    //List<string> jobName = new List<string>();
                    //List<string> jobType = new List<string>();
                    List<string> taskType = new List<string>();
                    List<string> migApp = new List<string>();
                    List<dynamic> allTabsSettings = new List<dynamic>();
                    List<dynamic> channelSettings = new List<dynamic>();
                    List<dynamic> migratedChannels = new List<dynamic>();
                    List<dynamic> conversationSettings = new List<dynamic>();
                    List<dynamic> filesSettings = new List<dynamic>();
                    List<dynamic> J_chanSettings = new List<dynamic>();
                    List<dynamic> J_tabSettings = new List<dynamic>();
                    List<string> TeamsMigrationTableColumns = new List<string> {
                       "Team_ActionResults",
                       "Channel_ActionResults",
                       "MigrateWikiTab",
                       "TeamOneNoteActionResult",
                       "TeamPlannerTabActionResult",
                       "ClassAssignmentActionResults",
                       "MigrateOfficeTabs",
                       "MigrateWhiteBoardTab"
                    };
                    int errorCount = 0;

                    teamInfo.SourceTeamId = settings[0].SourceTeamId;
                    teamInfo.SourceTeamName = settings[0].SourceTeamName;
                    var j = 0;
                    foreach (var set in settings)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Resolving team settings - team " + k + " of " + migratedTeams.Count + " - team settings " + ++j + " of " + settings.Count;
                        //string sqlJobDbName = $"MigrationJob_{set.JobId}.db";
                        //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                        string sqlJobDbName = $"MigrationTask_{set.TaskId}.db";
                        string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                        requestQuery = $"SourceTeamId = '{set.SourceTeamId}'";
                        //Channels
                        foreach (var table in TeamsMigrationTableColumns)
                        {
                            string query = $"SELECT COUNT(*) FROM '{table}' WHERE SourceTeamId = '{set.SourceTeamId}' AND StatusCode = '0' AND StatusCode != '01' AND StatusCode != '02' AND StatusCode != '037' AND StatusCode != '04' AND StatusCode != '011'";
                            string res = await Report_DBManager.GetDataFromSQLQuery(query, sqlJobDbPath, table);
                            Count count = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                            if (count != null && count.COUNT > 0)
                                teamInfo.ErrorCount = errorCount + count.COUNT;
                        }
                        if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                        {
                            string chanSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_ChannelSettings", sqlJobDbPath);
                            J_chanSettings = JsonConvert.DeserializeObject<List<dynamic>>(chanSettings);
                            //channelSettings = channelSettings.Concat(J_chanSettings).ToList();
                        }
                        else
                        {
                            dynamic channels = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels", "migrationSrcTenant_teams_graphtoken");
                            List<dynamic> channelInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(channels.value));
                            if (migSettingsDictionary[set.TaskId] != null)
                            {
                                MigrationSettings migSet = JsonConvert.DeserializeObject<MigrationSettings>(JsonConvert.SerializeObject(migSettingsDictionary[set.TaskId]));
                                if (!migSet.IncludePrivateChannels)
                                {
                                    channelInfo = channelInfo.Where(x => (x.MembershipType == "Standard" || x.MembershipType == "Shared")).ToList();
                                }
                            }
                            foreach (var chan in channelInfo)
                            {
                                BasicChannelInfo channel = new BasicChannelInfo();
                                channel.SourceChannelId = chan.id;
                                channel.SourceChannelName = chan.displayName;
                                channel.ChannelPicOption = "NewChannel";
                                channel.SourceChannelMembershipType = chan.membershipType;
                                //channel.JobId = set.JobId;
                                channel.TaskId = set.TaskId;
                                channel.MigrationType = set.MigrationType;
                                channel.TaskStatus = set.TaskStatus;
                                J_chanSettings.Add(channel);
                                dynamic tabs = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels/" + channel.SourceChannelId + "/tabs?$expand=teamsApp", "migrationSrcTenant_teams_graphtoken");
                                List<dynamic> tabInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(tabs.value));
                                if (tabInfo != null && tabInfo.Count > 0)
                                {
                                    foreach (var t in tabInfo)
                                    {
                                        BasicTabInfo tab = new BasicTabInfo();
                                        tab.SourceTabName = t.displayName;
                                        tab.SourceTabId = t.id;
                                        tab.Tab = t.teamsApp.displayName;
                                        tab.TaskId = set.TaskId;
                                        tab.MigrationType = set.MigrationType;
                                        tab.TaskStatus = set.TaskStatus;
                                        J_tabSettings.Add(tab);
                                    }
                                }
                            }
                        }
                        //tabs
                        if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                        {
                            string tabSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_TabSettings", sqlJobDbPath);
                            J_tabSettings = JsonConvert.DeserializeObject<List<dynamic>>(tabSettings);
                            //allTabsSettings = allTabsSettings.Concat(J_tabSettings).ToList();
                        }

                        foreach (var channel in J_chanSettings)
                        {
                            int index = channelSettings.FindIndex(xx => xx.SourceChannelId == channel.SourceChannelId.ToString());
                            if (index == -1)
                            {
                                channelSettings.Add(channel);

                            }
                            //else if (channel.ChannelPicOption == "NewChannel" && channelSettings[index].ChannelPicOption == "ExistingChannel")
                            else
                            {
                                //bool isNew = await getLatestJob(channelSettings[index], channel,JobSettings);
                                //if (isNew)
                                //{
                                channelSettings[index] = channel;
                                //}
                            }
                            if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("MigrationType") == null)
                            {
                                requestQuery = $"SourceChannelId = '{channel.SourceChannelId}'";
                                //Conversation
                                string conSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "ConversationResult", sqlJobDbPath);
                                List<dynamic> J_conSettings = JsonConvert.DeserializeObject<List<dynamic>>(conSettings);
                                conversationSettings = conversationSettings.Concat(J_conSettings).ToList();

                                //Files
                                string fileSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "FilesResult", sqlJobDbPath);
                                List<dynamic> J_fileSettings = JsonConvert.DeserializeObject<List<dynamic>>(fileSettings);
                                filesSettings = filesSettings.Concat(J_fileSettings).ToList();
                            }
                        }
                        foreach (var tab in J_tabSettings)
                        {
                            int index = allTabsSettings.FindIndex(xx => xx.SourceTabId == tab.SourceTabId.ToString());
                            if (index == -1)
                            {
                                allTabsSettings.Add(tab);
                            }
                            else
                            {
                                //bool isNew = await getLatestJob(allTabsSettings[index], tab, JobSettings);
                                //if (isNew)
                                //{
                                allTabsSettings[index] = tab;
                                //}
                            }
                        }
                        tarTeamId.Add(set.TargetTeamId);
                        //tarTeamName.Add(set.TargetTeamName + "(" + set.JobName + ")");
                        tarTeamName.Add(set.TargetTeamName);
                        //jobName.Add(set.JobName);
                        if ((taskType.Count == 0) || (taskType.Count > 0 && !taskType.Contains(set.TaskType)))
                        {
                            taskType.Add(set.TaskType);
                        }
                        //migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + "(" + set.JobName + "))");
                        migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + ")");
                    }

                    //channelSettings = channelSettings.GroupBy(x => x.SourceChannelId).Select(group => group.First()).ToList();
                    teamInfo.TotalSourceChannel = channelSettings.Count;
                    foreach (var channel in channelSettings)
                    {
                        if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("TaskStatus") == null)
                        {
                            //string sqlJobDbName = $"MigrationJob_{channel.JobId}.db";
                            //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                            string sqlJobDbName = $"MigrationTask_{channel.TaskId}.db";
                            string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                            if (channel.ChannelPicOption == "NewChannel")
                            {
                                requestQuery = $"SELECT COUNT(*) FROM 'Channel_ActionResults' WHERE SourceChannelId = '{channel.SourceChannelId}' AND Action = 'AddChannel' AND StatusCode = '0'";
                                string response = await Report_DBManager.GetDataFromSQLQuery(requestQuery, sqlJobDbPath, "Channel_ActionResults");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                {
                                    if (channel.SourceChannelMembershipType == "standard")
                                        info.TotalMigratedStandardChannels = info.TotalMigratedStandardChannels + 1;
                                    else if (channel.SourceChannelMembershipType == "private")
                                        info.TotalMigratedPrivateChannels = info.TotalMigratedPrivateChannels + 1;
                                    else
                                        info.TotalMigratedSharedChannels = info.TotalMigratedSharedChannels + 1;
                                }

                            }
                            else
                            {
                                if (channel.SourceChannelMembershipType == "standard")
                                    info.TotalMigratedStandardChannels = info.TotalMigratedStandardChannels + 1;
                                else if (channel.SourceChannelMembershipType == "private")
                                    info.TotalMigratedPrivateChannels = info.TotalMigratedPrivateChannels + 1;
                                else
                                    info.TotalMigratedSharedChannels = info.TotalMigratedSharedChannels + 1;
                            }
                        }
                    }
                    teamInfo.TotalMigratedChannel = info.TotalMigratedStandardChannels + info.TotalMigratedPrivateChannels + info.TotalMigratedSharedChannels;
                    //tabs
                    //allTabsSettings = allTabsSettings.GroupBy(x => x.SourceTabId).Select(group => group.First()).ToList();
                    List<dynamic> J_wikiTabSettings = allTabsSettings.Where(xx => xx.Tab == "Wiki").ToList();
                    teamInfo.TotalWikiTab = J_wikiTabSettings.Count;
                    foreach (var wiki in J_wikiTabSettings)
                    {
                        if (wiki.GetType().GetProperty("MigrationType") == null && wiki.GetType().GetProperty("JobStatus") == null)
                        {
                            //string jobDbName = $"MigrationJob_{wiki.JobId}.db";
                            string jobDbName = $"MigrationTask_{wiki.TaskId}.db";
                            string query = $"SELECT COUNT(*) FROM 'MigrateWikiTab' WHERE SourceItemId = '{wiki.SourceTabId}' AND Action = 'MigrateWikiTab' AND StatusCode = '0'";
                            //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                            string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                            string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWikiTab");
                            Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                            if (count != null && count.COUNT > 0)
                                teamInfo.TotalMigratedWikiTab = info.TotalMigratedWikiTabs + 1;
                        }
                    }

                    List<dynamic> J_onenoteTabSettings = allTabsSettings.Where(xx => xx.Tab == "OneNote").ToList();
                    teamInfo.TotalOnenoteTab = J_onenoteTabSettings.Count;
                    foreach (var note in J_onenoteTabSettings)
                    {
                        if (note.GetType().GetProperty("MigrationType") == null && note.GetType().GetProperty("JobStatus") == null)
                        {
                            //string jobDbName = $"MigrationJob_{note.JobId}.db";
                            //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                            string jobDbName = $"MigrationTask_{note.TaskId}.db";
                            string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                            //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                            string query = $"SELECT COUNT(*) FROM 'TeamOneNoteActionResult' WHERE SourceNoteId = '{note.SourceOneNoteId}' AND Action = 'MigrateOneNoteTab' AND StatusCode = '0'"; string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamOneNoteActionResult");
                            Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                            if (count != null && count.COUNT > 0)
                                teamInfo.TotalMigratedOnenoteTab = info.TotalMigratedOnenoteTabs + 1;
                        }
                    }

                    List<dynamic> J_plannerTabSettings = allTabsSettings.Where(xx => xx.Tab == "Tasks by Planner and To Do").ToList();
                    teamInfo.TotalPlannerTab = J_plannerTabSettings.Count;
                    foreach (var plan in J_plannerTabSettings)
                    {
                        if (plan.GetType().GetProperty("MigrationType") == null && plan.GetType().GetProperty("JobStatus") == null)
                        {
                            //string jobDbName = $"MigrationJob_{plan.JobId}.db";
                            //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                            string jobDbName = $"MigrationTask_{plan.TaskId}.db";
                            string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                            //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                            string query = $"SELECT COUNT(*) FROM 'TeamPlannerTabActionResult' WHERE SourcePlanId = '{plan.SourcePlanId}' AND StatusCode = '0'";
                            string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamPlannerTabActionResult");
                            Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                            if (count != null && count.COUNT > 0)
                                teamInfo.TotalMigratedPlannerTab = info.TotalMigratedPlannerTabs + 1;
                        }
                    }

                    List<dynamic> J_whiteboardTabSettings = allTabsSettings.Where(xx => xx.Tab == "WhiteboardTab").ToList();
                    teamInfo.TotalWhiteboardTab = J_whiteboardTabSettings.Count;
                    foreach (var board in J_whiteboardTabSettings)
                    {
                        if (board.GetType().GetProperty("MigrationType") == null && board.GetType().GetProperty("JobStatus") == null)
                        {
                            //string jobDbName = $"MigrationJob_{board.JobId}.db";
                            //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                            string jobDbName = $"MigrationTask_{board.TaskId}.db";
                            string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                            //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                            string query = $"SELECT COUNT(*) FROM 'MigrateWhiteBoardTab' WHERE SourceItemId = '{board.SourceTabId}' AND Action = 'MigrateWhiteBoardTab' AND StatusCode = '0'";
                            string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWhiteBoardTab");
                            Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                            if (count != null && count.COUNT > 0)
                                teamInfo.TotalMigratedWhiteboardTab = info.TotalMigratedWhiteboardTabs + 1;
                        }
                    }

                    //Conversation
                    conversationSettings = conversationSettings.GroupBy(x => x.SourceMessageId).Select(group => group.First()).ToList();
                    teamInfo.TotalConversation = conversationSettings.Count;
                    var migratedConversation = conversationSettings.Where(xx => xx.StatusCode == '0' || xx.StatusCode == "09").ToList();
                    teamInfo.TotalMigratedConversation = migratedConversation.Count;

                    //Files
                    filesSettings = filesSettings.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                    teamInfo.TotalFiles = filesSettings.Count;
                    var migratedFiles = filesSettings.Where(xx => xx.StatusCode == '0').ToList();
                    teamInfo.TotalMigratedFiles = migratedFiles.Count;

                    string requestQuery1 = $"TeamId = '{teamInfo.SourceTeamId}'";
                    string tmDetail = await Report_DBManager.GetSPDataFromTable(requestQuery1, "SourceTenantTeams", curPath + SourceAppdataDBPath);
                    //if (tmDetail != null)
                    //{
                    //    List<dynamic> TeamDetail = JsonConvert.DeserializeObject<List<dynamic>>(tmDetail);
                    //    if (TeamDetail.Count > 0)
                    //        teamInfo.IsArchivedTeam = TeamDetail[0].IsArchived;
                    //}
                    teamInfo.TargetTeamId = string.Join(",", tarTeamId);
                    teamInfo.TargetTeamName = string.Join(",", tarTeamName);
                    //teamInfo.JobName = string.Join(",", jobName);
                    teamInfo.MigrationApproach = string.Join(";", migApp);
                    teamInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                    teamInfo.TaskType = string.Join(",", taskType);
                    teamInfo.AppInstanceName = apps4ProMigrationManagerRunningVMs.AppInstanceName;
                    result.Add(teamInfo);
                }
                catch (Exception ex)
                {
                    log.Error(ex,"Resolve team detail");
                }
            }
            return result;
        }
        public async void getAllVMsTeamSummaryReport()
        {
            try
            {
                CommonUtil.migrationStatus.ProgressMsg = "Process Started";
                getProfilePath();
                log.Error("AllVMsTeamDetailedSummary started");
                StorageSettingsWrapper storage_settings = await StorageSettings.GetStorageSettingsFromDB(curPath + CommonDBPath);
                if (storage_settings != null && storage_settings.CommonSettings != null && storage_settings.CommonSettings.location == "Office 365 Group" && storage_settings.CommonSettings.locationId != null)
                {
                    StorageGraphSPToken = storage_settings.AccountInfo == "source" ? SourceSharePointRestAPIToken : TargetSharePointRestAPIToken;
                    StorageGraphToken = storage_settings.AccountInfo == "source" ? SourceToken : TargetToken;
                    if (string.IsNullOrEmpty(siteURL))
                        siteURL = await StorageSettings.GetSiteURL(StorageGraphToken, storage_settings.CommonSettings.locationId);
                    Report_DBManager.CreateTables("AllVMsTeamDetailedSummary", curPath + SummaryDBPath);
                    List<BatchRequestdata> BatchRequestdatas = new List<BatchRequestdata>();
                    CommonUtil.migrationStatus.ProgressMsg = "Fetching Teams Settings From SharePoint List";
                    CamlQuery query = new CamlQuery();
                    query.ViewXml = "<View><RowLimit>2000</RowLimit></View>";
                    ListItemCollectionPosition collection = new ListItemCollectionPosition();
                    collection.PagingInfo = "Paged=TRUE&p_ID=0";
                    query.ListItemCollectionPosition = collection;
                    string resultStr = await ReportDataSummary.getReportSummaryFromList(siteURL, TeamsInfoFromAllRunningVMs, StorageGraphSPToken, query, CommonUtil.migrationStatus);
                    //await GetAllChatsSettingsFromList(storage_settings);
                    List<TeamsInfoFromAllRunningVMsWrapper> teamSettingsDetails = JsonConvert.DeserializeObject<List<TeamsInfoFromAllRunningVMsWrapper>>(resultStr, new JsonSerializerSettings
                    {
                        MissingMemberHandling = MissingMemberHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore
                    });
                    List<TeamDetailedSummary> teamDetailedSummaries = new List<TeamDetailedSummary>();
                    int i = 1;
                    foreach (TeamsInfoFromAllRunningVMsWrapper _teamSettingsDetail in teamSettingsDetails)
                    {
                        TeamDetailedSummary teamDetailedSummary = new TeamDetailedSummary();
                        try
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving Team Settings " + i + " of " + teamSettingsDetails.Count;
                            int index = teamDetailedSummaries.FindIndex(pc => (pc.SourceTeamId == _teamSettingsDetail.SourceTeamId && pc.AppInstanceName == _teamSettingsDetail.AppInstanceName));
                            if (index > -1)
                            {
                                teamDetailedSummaries[index].TotalSourceChannel += _teamSettingsDetail.TotalSourceChannel;
                                teamDetailedSummaries[index].TotalMigratedChannel += _teamSettingsDetail.TotalMigratedChannel;
                                teamDetailedSummaries[index].TotalFiles += _teamSettingsDetail.TotalFiles;
                                teamDetailedSummaries[index].TotalMigratedFiles += _teamSettingsDetail.TotalMigratedFiles;
                                teamDetailedSummaries[index].TotalConversation += _teamSettingsDetail.TotalConversation;
                                teamDetailedSummaries[index].TotalMigratedConversation += _teamSettingsDetail.TotalMigratedConversation;
                                teamDetailedSummaries[index].TotalWikiTab += _teamSettingsDetail.TotalWikiTab;
                                teamDetailedSummaries[index].TotalMigratedWikiTab += _teamSettingsDetail.TotalMigratedWikiTab;
                                teamDetailedSummaries[index].TotalOnenoteTab += _teamSettingsDetail.TotalOnenoteTab;
                                teamDetailedSummaries[index].TotalMigratedOnenoteTab += _teamSettingsDetail.TotalMigratedOnenoteTab;
                                teamDetailedSummaries[index].TotalPlannerTab += _teamSettingsDetail.TotalPlannerTab;
                                teamDetailedSummaries[index].TotalMigratedPlannerTab += _teamSettingsDetail.TotalMigratedPlannerTab;
                                teamDetailedSummaries[index].TotalWhiteboardTab += _teamSettingsDetail.TotalWhiteboardTab;
                                teamDetailedSummaries[index].TotalMigratedWhiteboardTab += _teamSettingsDetail.TotalMigratedWhiteboardTab;
                                teamDetailedSummaries[index].ErrorCount += _teamSettingsDetail.ErrorCount;
                                teamDetailedSummary.SourceTeamName = _teamSettingsDetail.SourceTeamName;
                                teamDetailedSummary.SourceTeamId = _teamSettingsDetail.SourceTeamId;
                                teamDetailedSummary.TargetTeamName = _teamSettingsDetail.TargetTeamName;
                                teamDetailedSummary.TargetTeamId = _teamSettingsDetail.TargetTeamId;
                                teamDetailedSummary.MigrationApproach = _teamSettingsDetail.MigrationApproach;
                                teamDetailedSummary.MigrationStatus = _teamSettingsDetail.MigrationStatus;
                                teamDetailedSummary.AppInstanceName = _teamSettingsDetail.AppInstanceName;
                                //teamDetailedSummary.JobName = _teamSettingsDetail.JobName;
                                //teamDetailedSummary.JobType = _teamSettingsDetail.JobType;
                                teamDetailedSummary.TaskType = _teamSettingsDetail.TaskType;
                            }
                            else
                            {
                                teamDetailedSummary.SourceTeamName = _teamSettingsDetail.SourceTeamName;
                                teamDetailedSummary.SourceTeamId = _teamSettingsDetail.SourceTeamId;
                                teamDetailedSummary.TargetTeamName = _teamSettingsDetail.TargetTeamName;
                                teamDetailedSummary.TargetTeamId = _teamSettingsDetail.TargetTeamId;
                                teamDetailedSummary.MigrationApproach = _teamSettingsDetail.MigrationApproach;
                                teamDetailedSummary.TotalSourceChannel = _teamSettingsDetail.TotalSourceChannel;
                                teamDetailedSummary.TotalMigratedChannel = _teamSettingsDetail.TotalMigratedChannel;
                                teamDetailedSummary.TotalFiles = _teamSettingsDetail.TotalFiles;
                                teamDetailedSummary.TotalMigratedFiles = _teamSettingsDetail.TotalMigratedFiles;
                                teamDetailedSummary.TotalConversation = _teamSettingsDetail.TotalConversation;
                                teamDetailedSummary.TotalMigratedConversation = _teamSettingsDetail.TotalMigratedConversation;
                                teamDetailedSummary.TotalWikiTab = _teamSettingsDetail.TotalWikiTab;
                                teamDetailedSummary.TotalMigratedWikiTab = _teamSettingsDetail.TotalMigratedWikiTab;
                                teamDetailedSummary.TotalOnenoteTab = _teamSettingsDetail.TotalOnenoteTab;
                                teamDetailedSummary.TotalMigratedOnenoteTab = _teamSettingsDetail.TotalMigratedOnenoteTab;
                                teamDetailedSummary.TotalPlannerTab = _teamSettingsDetail.TotalPlannerTab;
                                teamDetailedSummary.TotalMigratedPlannerTab = _teamSettingsDetail.TotalMigratedPlannerTab;
                                teamDetailedSummary.TotalWhiteboardTab = _teamSettingsDetail.TotalWhiteboardTab;
                                teamDetailedSummary.TotalMigratedWhiteboardTab = _teamSettingsDetail.TotalMigratedWhiteboardTab;
                                teamDetailedSummary.MigrationStatus = _teamSettingsDetail.MigrationStatus;
                                teamDetailedSummary.AppInstanceName = _teamSettingsDetail.AppInstanceName;
                                teamDetailedSummary.ErrorCount = _teamSettingsDetail.ErrorCount;
                                //teamDetailedSummary.JobName = _teamSettingsDetail.JobName;
                                //teamDetailedSummary.JobType = _teamSettingsDetail.JobType;
                                teamDetailedSummary.TaskType = _teamSettingsDetail.TaskType;
                                teamDetailedSummaries.Add(teamDetailedSummary);
                            }

                        }
                        catch (Exception error_data)
                        {
                            log.Error(error_data,"MMTeamDetailedSummary");
                        }
                    }
                    if (teamDetailedSummaries != null && teamDetailedSummaries.Count > 0)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Adding Report Data to DB";
                        var res = await Report_DBManager.RemoveAllDataFromDB("AllVMsTeamDetailedSummary", curPath + SummaryDBPath);
                        await Report_DBManager.AddRecordsUsingTransaction("AllVMsTeamDetailedSummary", teamDetailedSummaries, curPath + SummaryDBPath);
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
        public async Task<string> resolveMigratedTeamsReportNew(List<TeamSettings> TeamSettings, List<string> migratedTeams) {
            List<MigratedTeamsInfoNew> migratedTeamsSummary = new List<MigratedTeamsInfoNew>();
            try
            {
                Report_DBManager.CreateTables("TeamsSummary", curPath + SummaryDBPath);
                var i = 0;
                foreach (var team in migratedTeams)
                {
                    try
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Get team settings - team " + ++i + " of " + migratedTeams.Count;
                        MigratedTeamsInfoNew teamInfo = new MigratedTeamsInfoNew();
                        List<TeamSettings> settings = TeamSettings.Where(xx => xx.SourceTeamId.Equals(team)).ToList();
                        List<string> tarTeamName = new List<string>();
                        List<string> tarTeamId = new List<string>();
                        List<string> jobName = new List<string>();
                        List<string> migApp = new List<string>();
                        List<string> type = new List<string>();
                        List<dynamic> allTabsSettings = new List<dynamic>();
                        List<dynamic> channelSettings = new List<dynamic>();
                        List<dynamic> migratedChannels = new List<dynamic>();
                        List<dynamic> conversationSettings = new List<dynamic>();
                        List<dynamic> filesSettings = new List<dynamic>();
                        List<dynamic> J_chanSettings = new List<dynamic>();
                        List<dynamic> J_tabSettings = new List<dynamic>();
                        List<string> TeamsMigrationTableColumns = new List<string> {
                       "Team_ActionResults",
                       "Channel_ActionResults",
                       "MigrateWikiTab",
                       "TeamOneNoteActionResult",
                       "TeamPlannerTabActionResult",
                       "ClassAssignmentActionResults",
                       "MigrateOfficeTabs",
                       "MigrateWhiteBoardTab"
                        };
                        int errorCount = 0;
                        teamInfo.SourceTeamId = settings[0].SourceTeamId;
                        teamInfo.SourceTeamName = settings[0].SourceTeamName;
                        var j = 0;
                        foreach (var set in settings)
                        {
                            CommonUtil.migrationStatus.ProgressMsg = "Resolving team settings - team " + i + " of " + migratedTeams.Count + " - team settings " + ++j + " of " + settings.Count;
                            //string sqlJobDbName = $"MigrationJob_{set.JobId}.db";
                            //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                            string sqlJobDbName = $"MigrationTask_{set.TaskId}.db";
                            string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                            string requestQuery = $"SourceTeamId = '{set.SourceTeamId}'";
                            foreach (var table in TeamsMigrationTableColumns)
                            {
                                string query = $"SELECT COUNT(*) FROM '{table}' WHERE SourceTeamId = '{set.SourceTeamId}' AND StatusCode = '0' AND StatusCode != '01' AND StatusCode != '02' AND StatusCode != '037' AND StatusCode != '04' AND StatusCode != '011'";
                                string res1 = await Report_DBManager.GetDataFromSQLQuery(query, sqlJobDbPath, table);
                                Count count = res1 != null ? JsonConvert.DeserializeObject<List<Count>>(res1)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.ErrorCount = errorCount + count.COUNT;
                            }
                            //Channels
                            if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                            {
                                string chanSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_ChannelSettings", sqlJobDbPath);
                                J_chanSettings = JsonConvert.DeserializeObject<List<dynamic>>(chanSettings);
                                //channelSettings = channelSettings.Concat(J_chanSettings).ToList();
                            }
                            else
                            {
                                dynamic channels = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels", "migrationSrcTenant_teams_graphtoken");
                                List<dynamic> channelInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(channels.value));
                                if (migSettingsDictionary[set.TaskId] != null)
                                {
                                    MigrationSettings migSet = JsonConvert.DeserializeObject<MigrationSettings>(JsonConvert.SerializeObject(migSettingsDictionary[set.TaskId]));
                                    if (!migSet.IncludePrivateChannels)
                                    {
                                        channelInfo = channelInfo.Where(x => (x.MembershipType == "Standard" || x.MembershipType == "Shared")).ToList();
                                    }
                                }
                                foreach (var chan in channelInfo)
                                {
                                    BasicChannelInfo channel = new BasicChannelInfo();
                                    channel.SourceChannelId = chan.id;
                                    channel.SourceChannelName = chan.displayName;
                                    channel.ChannelPicOption = "NewChannel";
                                    channel.SourceChannelMembershipType = chan.membershipType;
                                    //channel.JobId = set.JobId;
                                    channel.TaskId = set.TaskId;
                                    channel.MigrationType = set.MigrationType;
                                    //channel.JobStatus = set.JobStatus;
                                    channel.TaskStatus = set.TaskStatus;
                                    J_chanSettings.Add(channel);
                                    dynamic tabs = await getByGraphApi("https://graph.microsoft.com/v1.0/teams/" + set.SourceTeamId + "/channels/" + channel.SourceChannelId + "/tabs?$expand=teamsApp", "migrationSrcTenant_teams_graphtoken");
                                    List<dynamic> tabInfo = JsonConvert.DeserializeObject<List<dynamic>>(JsonConvert.SerializeObject(tabs.value));
                                    if (tabInfo != null && tabInfo.Count > 0)
                                    {
                                        foreach (var t in tabInfo)
                                        {
                                            BasicTabInfo tab = new BasicTabInfo();
                                            tab.SourceTabName = t.displayName;
                                            tab.SourceTabId = t.id;
                                            tab.Tab = t.teamsApp.displayName;
                                            //tab.JobId = set.JobId;
                                            tab.TaskId = set.TaskId;
                                            tab.MigrationType = set.MigrationType;
                                            //tab.JobStatus = set.JobStatus;
                                            tab.TaskStatus = set.TaskStatus;
                                            J_tabSettings.Add(tab);
                                        }
                                    }
                                }
                            }
                            //tabs
                            if (set.MigrationType == "Advanced" || (set.MigrationType == "Basic" && set.TaskStatus != "NotStarted"))
                            {
                                string tabSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "Team_TabSettings", sqlJobDbPath);
                                J_tabSettings = JsonConvert.DeserializeObject<List<dynamic>>(tabSettings);
                                //allTabsSettings = allTabsSettings.Concat(J_tabSettings).ToList();
                            }

                            foreach (var channel in J_chanSettings)
                            {
                                int index = channelSettings.FindIndex(xx => xx.SourceChannelId == channel.SourceChannelId.ToString());
                                if (index == -1)
                                {
                                    channelSettings.Add(channel);

                                }
                                //else if (channel.ChannelPicOption == "NewChannel" && channelSettings[index].ChannelPicOption == "ExistingChannel")
                                else
                                {
                                    //bool isNew = await getLatestJob(channelSettings[index], channel,JobSettings);
                                    //if (isNew)
                                    //{
                                    channelSettings[index] = channel;
                                    //}
                                }
                                if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("MigrationType") == null)
                                {
                                    requestQuery = $"SourceChannelId = '{channel.SourceChannelId}'";
                                    //Conversation
                                    string conSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "ConversationResult", sqlJobDbPath);
                                    List<dynamic> J_conSettings = JsonConvert.DeserializeObject<List<dynamic>>(conSettings);
                                    conversationSettings = conversationSettings.Concat(J_conSettings).ToList();

                                    //Files
                                    string fileSettings = await Report_DBManager.GetSPDataFromTable(requestQuery, "FilesResult", sqlJobDbPath);
                                    List<dynamic> J_fileSettings = JsonConvert.DeserializeObject<List<dynamic>>(fileSettings);
                                    filesSettings = filesSettings.Concat(J_fileSettings).ToList();
                                }
                            }
                            foreach (var tab in J_tabSettings)
                            {
                                int index = allTabsSettings.FindIndex(xx => xx.SourceTabId == tab.SourceTabId.ToString());
                                if (index == -1)
                                {
                                    allTabsSettings.Add(tab);
                                }
                                else
                                {
                                    //bool isNew = await getLatestJob(allTabsSettings[index], tab, JobSettings);
                                    //if (isNew)
                                    //{
                                    allTabsSettings[index] = tab;
                                    //}
                                }
                            }
                            tarTeamId.Add(set.TargetTeamId);
                            //tarTeamName.Add(set.TargetTeamName + "(" + set.JobName + ")");
                            //jobName.Add(set.JobName);
                            //migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + "(" + set.JobName + "))");
                            tarTeamName.Add(set.TargetTeamName);
                            type.Add(set.TaskType);
                            migApp.Add(set.TeamPicOption + "(" + set.TargetTeamName + ")");
                        }

                        //channelSettings = channelSettings.GroupBy(x => x.SourceChannelId).Select(group => group.First()).ToList();
                        teamInfo.TotalChannels = channelSettings.Count;
                        foreach (var channel in channelSettings)
                        {
                            if (channel.SourceChannelMembershipType == "standard")
                                teamInfo.TotalStandardChannels = teamInfo.TotalStandardChannels + 1;
                            else if (channel.SourceChannelMembershipType == "private")
                                teamInfo.TotalPrivateChannels = teamInfo.TotalPrivateChannels + 1;
                            else
                                teamInfo.TotalSharedChannels = teamInfo.TotalSharedChannels + 1;
                            if (channel.GetType().GetProperty("MigrationType") == null && channel.GetType().GetProperty("JobStatus") == null)
                            {
                                //string sqlJobDbName = $"MigrationJob_{channel.JobId}.db";
                                //string sqlJobDbPath = Path.Combine(curPath + TeamsJobDBPath, sqlJobDbName);
                                string sqlJobDbName = $"MigrationTask_{channel.TaskId}.db";
                                string sqlJobDbPath = Path.Combine(curPath + TeamsTaskDBPath, sqlJobDbName);
                                if (channel.ChannelPicOption == "NewChannel")
                                {
                                    string requestQuery = $"SELECT COUNT(*) FROM 'Channel_ActionResults' WHERE SourceChannelId = '{channel.SourceChannelId}' AND Action = 'AddChannel' AND StatusCode = '0'";
                                    string response = await Report_DBManager.GetDataFromSQLQuery(requestQuery, sqlJobDbPath, "Channel_ActionResults");
                                    Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                    if (count != null && count.COUNT > 0)
                                    {
                                        if (channel.SourceChannelMembershipType == "standard")
                                            teamInfo.TotalMigratedStandardChannels = teamInfo.TotalMigratedStandardChannels + 1;
                                        else if (channel.SourceChannelMembershipType == "private")
                                            teamInfo.TotalMigratedPrivateChannels = teamInfo.TotalMigratedPrivateChannels + 1;
                                        else
                                            teamInfo.TotalMigratedSharedChannels = teamInfo.TotalMigratedSharedChannels + 1;
                                    }

                                }
                                else
                                {
                                    if (channel.SourceChannelMembershipType == "standard")
                                        teamInfo.TotalMigratedStandardChannels = teamInfo.TotalMigratedStandardChannels + 1;
                                    else if (channel.SourceChannelMembershipType == "private")
                                        teamInfo.TotalMigratedPrivateChannels = teamInfo.TotalMigratedPrivateChannels + 1;
                                    else
                                        teamInfo.TotalMigratedSharedChannels = teamInfo.TotalMigratedSharedChannels + 1;
                                }
                            }
                        }
                        teamInfo.TotalMigratedChannels = teamInfo.TotalMigratedStandardChannels + teamInfo.TotalMigratedPrivateChannels + teamInfo.TotalMigratedSharedChannels;
                        //tabs
                        //allTabsSettings = allTabsSettings.GroupBy(x => x.SourceTabId).Select(group => group.First()).ToList();
                        List<dynamic> J_wikiTabSettings = allTabsSettings.Where(xx => xx.Tab == "Wiki").ToList();
                        teamInfo.TotalWikiTabs = J_wikiTabSettings.Count;
                        foreach (var wiki in J_wikiTabSettings)
                        {
                            if (wiki.GetType().GetProperty("MigrationType") == null && wiki.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{wiki.JobId}.db";
                                string jobDbName = $"MigrationTask_{wiki.TaskId}.db";
                                string query = $"SELECT COUNT(*) FROM 'MigrateWikiTab' WHERE SourceItemId = '{wiki.SourceTabId}' AND Action = 'MigrateWikiTab' AND StatusCode = '0'";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWikiTab");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedWikiTabs = teamInfo.TotalMigratedWikiTabs + 1;
                            }
                        }

                        List<dynamic> J_onenoteTabSettings = allTabsSettings.Where(xx => xx.Tab == "OneNote").ToList();
                        teamInfo.TotalOnenoteTabs = J_onenoteTabSettings.Count;
                        foreach (var note in J_onenoteTabSettings)
                        {
                            if (note.GetType().GetProperty("MigrationType") == null && note.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{note.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{note.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'TeamOneNoteActionResult' WHERE SourceNoteId = '{note.SourceOneNoteId}' AND Action = 'MigrateOneNoteTab' AND StatusCode = '0'"; string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamOneNoteActionResult");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedOnenoteTabs = teamInfo.TotalMigratedOnenoteTabs + 1;
                            }
                        }

                        List<dynamic> J_plannerTabSettings = allTabsSettings.Where(xx => xx.Tab == "Tasks by Planner and To Do").ToList();
                        teamInfo.TotalPlannerTabs = J_plannerTabSettings.Count;
                        foreach (var plan in J_plannerTabSettings)
                        {
                            if (plan.GetType().GetProperty("MigrationType") == null && plan.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{plan.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{plan.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'TeamPlannerTabActionResult' WHERE SourcePlanId = '{plan.SourcePlanId}' AND StatusCode = '0'";
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "TeamPlannerTabActionResult");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedPlannerTabs = teamInfo.TotalMigratedPlannerTabs + 1;
                            }
                        }

                        List<dynamic> J_whiteboardTabSettings = allTabsSettings.Where(xx => xx.Tab == "WhiteboardTab").ToList();
                        teamInfo.TotalWhiteboardTabs = J_whiteboardTabSettings.Count;
                        foreach (var board in J_whiteboardTabSettings)
                        {
                            if (board.GetType().GetProperty("MigrationType") == null && board.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{board.JobId}.db";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbName = $"MigrationTask_{board.TaskId}.db";
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                //string jobDbPath = Path.Combine(Path.GetFullPath("C:\\Users\\jijiadmin\\Documents\\TFS\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\MigrationManager_DB\\TeamsJob_DB"), jobDbName);
                                string query = $"SELECT COUNT(*) FROM 'MigrateWhiteBoardTab' WHERE SourceItemId = '{board.SourceTabId}' AND Action = 'MigrateWhiteBoardTab' AND StatusCode = '0'";
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateWhiteBoardTab");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedWhiteboardTabs = teamInfo.TotalMigratedWhiteboardTabs + 1;
                            }
                        }
                        //OfficeTabs
                        List<dynamic> J_officeTabSettings = allTabsSettings.Where(xx => (xx.Tab == "Excel" || xx.Tab == "Word" || xx.Tab == "PowerPoint" || xx.Tab == "PDF")).ToList();
                        teamInfo.TotalOfficeTabs = J_officeTabSettings.Count;
                        foreach (var office in J_officeTabSettings)
                        {
                            if (office.GetType().GetProperty("MigrationType") == null && office.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{wiki.JobId}.db";
                                string jobDbName = $"MigrationTask_{office.TaskId}.db";
                                string query = $"SELECT COUNT(*) FROM 'MigrateOfficeTabs' WHERE SourceItemId = '{office.SourceTabId}' AND (StatusCode = '04' OR StatusCode = '0')";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateOfficeTabs");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedOfficeTabs = teamInfo.TotalMigratedOfficeTabs + 1;
                            }
                        }
                        //WebsiteTabs
                        List<dynamic> J_websiteTabSettings = allTabsSettings.Where(xx => xx.Tab == "Website").ToList();
                        teamInfo.TotalWebsiteTabs = J_websiteTabSettings.Count;
                        foreach (var web in J_websiteTabSettings)
                        {
                            if (web.GetType().GetProperty("MigrationType") == null && web.GetType().GetProperty("TaskStatus") == null)
                            {
                                //string jobDbName = $"MigrationJob_{wiki.JobId}.db";
                                string jobDbName = $"MigrationTask_{web.TaskId}.db";
                                string query = $"SELECT COUNT(*) FROM 'MigrateOfficeTabs' WHERE SourceItemId = '{web.SourceTabId}' AND StatusCode = '0'";
                                //string jobDbPath = Path.Combine(curPath + TeamsJobDBPath, jobDbName);
                                string jobDbPath = Path.Combine(curPath + TeamsTaskDBPath, jobDbName);
                                string response = await Report_DBManager.GetDataFromSQLQuery(query, jobDbPath, "MigrateOfficeTabs");
                                Count count = response != null ? JsonConvert.DeserializeObject<List<Count>>(response)[0] : null;
                                if (count != null && count.COUNT > 0)
                                    teamInfo.TotalMigratedWebsiteTabs = teamInfo.TotalMigratedWebsiteTabs + 1;
                            }
                        }
                        //Conversation
                        conversationSettings = conversationSettings.GroupBy(x => x.SourceMessageId).Select(group => group.First()).ToList();
                        teamInfo.TotalConversations = conversationSettings.Count;
                        var migratedConversation = conversationSettings.Where(xx => xx.StatusCode == '0' || xx.StatusCode == "09").ToList();
                        teamInfo.TotalMigratedConversations = migratedConversation.Count;

                        //Files
                        filesSettings = filesSettings.GroupBy(x => x.SourceFileId).Select(group => group.First()).ToList();
                        teamInfo.TotalFiles = filesSettings.Count;
                        var migratedFiles = filesSettings.Where(xx => xx.StatusCode == '0').ToList();
                        teamInfo.TotalMigratedFiles = migratedFiles.Count;

                        string requestQuery1 = $"TeamId = '{teamInfo.SourceTeamId}'";
                        string tmDetail = await Report_DBManager.GetSPDataFromTable(requestQuery1, "Teams_" + sourceTenantId, curPath + SourceAppdataDBPath);
                        if (tmDetail != null)
                        {
                            List<dynamic> TeamDetail = JsonConvert.DeserializeObject<List<dynamic>>(tmDetail);
                            if (TeamDetail.Count > 0)
                                teamInfo.IsArchivedTeam = TeamDetail[0].IsArchived;
                        }
                        teamInfo.TargetTeamId = string.Join(",", tarTeamId);
                        teamInfo.TargetTeamName = string.Join(",", tarTeamName);
                        //teamInfo.JobName = string.Join(",", jobName);
                        teamInfo.TaskType = string.Join(",", type);
                        teamInfo.MigrationApproach = string.Join(";", migApp);
                        //teamInfo.MigrationStatus = settings.FindIndex(xx => xx.TaskStatus.Equals("InProgress")) != -1 ? "InProgress" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed with Errors")) != -1 ? "Completed with Errors" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed with Warnings")) != -1 ? "Completed with Warnings" : settings.FindIndex(xx => xx.TaskStatus.Equals("Completed")) != -1 ? "Completed" : "NotStarted";
                        teamInfo.MigrationStatus = settings[0].TaskStatus;
                        string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM 'TeamsSummary' WHERE SourceTeamId = '{teamInfo.SourceTeamId}'", curPath + SummaryDBPath);
                        Count data = res != null ? JsonConvert.DeserializeObject<List<Count>>(res)[0] : null;
                        teamInfo.Details = JsonConvert.SerializeObject(teamInfo);
                        migratedTeamsSummary.Add(teamInfo);
                        //if (data != null && data.COUNT > 0)
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Updating data to DB - " + i + " of " + migratedTeams.Count;
                        //    await Report_DBManager.UpdateDataInTable("TeamsDetailedSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                        //else
                        //{
                        //    CommonUtil.migrationStatus.ProgressMsg = "Adding data to DB - " + i + " of " + migratedTeams.Count;
                        //    await Report_DBManager.AddDataInTable("TeamsDetailedSummary", teamInfo, curPath + SummaryDBPath);
                        //    CommonUtil.migrationStatus.Status = "Completed";
                        //}
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex,"Resolve team detail");
                    }
                }
                if (migratedTeamsSummary.Count > 0)
                {
                    var k = 0;
                    //migratedTeamsSummary.Reverse();
                    //migratedTeamsSummary.Add(allTaskInfo);
                    //migratedTeamsSummary.Reverse();
                    foreach (MigratedTeamsInfoNew tmSummary in migratedTeamsSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + ++k + "of " + migratedTeamsSummary.Count + " Team Summary Data";
                        await Report_DBManager.AddDataInTable("TeamsSummary", tmSummary, curPath + SummaryDBPath);

                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception ex)
            {
                log.Error(ex,"ResolveMigratedTeamsReport");
                throw;
            }
            return JsonConvert.SerializeObject(migratedTeamsSummary);
        }
        public async void getProfilePath()
        {
            TokenValidation.CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            sourceTenantId = TokenValidation.GetTenantId("migrationSrcTenant_token");
            targetTenantId = TokenValidation.GetTenantId("migrationTrgtTenant_token");
            SummaryDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db";
            sumDBPath = curPath + SummaryDBPath;
            TeamsTaskDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\TeamsTask_{sourceTenantId}_{targetTenantId}_DB" : $"\\MigrationManager_DB\\TeamsTask_{sourceTenantId}_{targetTenantId}_DB";
            SourceAppdataDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\Teams_{sourceTenantId}_DB.db" : $"\\AppData\\Teams_{sourceTenantId}_DB.db";
            sqlDbPath = curPath + CommonDBPath;
            TokenValidation.sqlDbPath = curPath + TokenValidation.CommonDBPath;
        }
    }

}
