using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Linq;
using ICSharpCode.SharpZipLib.Zip;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace ReportSummary
{
    public class YammerSummary
    {
        private static readonly ILogger log = Serilog.Log.ForContext<YammerSummary>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(YammerSummary));
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        public static string sourceTenantId = string.Empty;
        public static string targetTenantId = string.Empty;
        public static string appdatapath = "\\AppData\\MigrationManagerSummary.db";
        // public static string appdatapath = "\\JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
        // private static string CommonDBPath = "\\JiJicoreSvc\\Apps4Pro_Migration_Manager_DB.db";
        public static string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string YammerJobPath = curPath + "\\MigrationManager_DB\\YammerJob_DB\\YammerJobs.db";
        // public static string YammerJobPath = curPath + "\\MigrationManager_DB\\YammerJob_DB\\MigrationJob_";
        public static string sqlCommonDBPath = curPath + CommonDBPath;
        public static string sqlAppDataPath = curPath + appdatapath;
        public static List<groupMessages> grpMessages = new List<groupMessages>();
        private static string jobDbPath;
       
        public static async Task<dynamic> GetYammerJobSummaryData()
        {
            try
            {
                //System.Diagnostics.Debugger.Launch();
                getProfilePath();
                jobDbPath = YammerJobPath;
                List<YammerColumnDetails> YammerSummary = new List<YammerColumnDetails>();
                Report_DBManager.CreateTables("YammerSummary", sqlAppDataPath);
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get Yammer Jobs";
                string JobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType ='Yammer'", YammerTables.JobSettings, sqlCommonDBPath);
                List<JobSettings> _jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(JobSettingsStr);
                var j = 0;
                foreach (JobSettings jobSetting in _jobSettings)
                {
                    try
                    {
                        Console.WriteLine(jobSetting.JobName);
                        if (jobSetting.IsYammerGroupMigration == "YammerGroupMigration")
                        {
                           jobDbPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? curPath + $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\YammerJob_DB\\YammerJobs_{jobSetting.JobId}.db" : curPath + $"\\MigrationManager_DB\\YammerJob_DB\\YammerJobs_{jobSetting.JobId}.db";
                           // jobDbPath = curPath + $"\\MigrationManager_DB\\YammerJob_DB\\YammerJobs_{jobSetting.JobId}";
                           // groupSettings = await Report_DBManager.GetSPDataFromTable(reqQuery, YammerTables.YammerGroupSettings, jobDbPath);
                        } else
                        {
                            jobDbPath = YammerJobPath;
                        }
                        CommonUtil.migrationStatus.ProgressMsg = "Processing Yammer Jobs " + j++ + " of " + _jobSettings.Count;
                       // var summary = new YammerColumnDetails();
                        DataTable dataTable = new DataTable();
                        string reqQuery = "JobId = '" + jobSetting.JobId + "'";
                        string groupSettings = await Report_DBManager.GetSPDataFromTable(reqQuery, YammerTables.YammerGroupSettings, jobDbPath);
                        List<dynamic> _GroupSettings = JsonConvert.DeserializeObject<List<dynamic>>(groupSettings);
                        string reqQuery2 = "JobId = '" + jobSetting.JobId + "' AND Type = 'All'";
                        grpMessages.Clear();
                        if (jobSetting.IsYammerGroupMigration != "YammerGroupMigration" && jobSetting.YammerMigrationType == "YammerImport")
                        {
                            await getMessageFilesCount(reqQuery2);
                        }                        
                        foreach (dynamic _GroupSetting in _GroupSettings)
                        {
                            try
                            {
                                var summary = new YammerColumnDetails();
                                int index = YammerSummary.FindIndex(data => data.SourceGroupId == _GroupSetting.SourceGroupId.ToString());
                                if (index > -1)
                                {
                                    YammerSummary[index].JobNames = YammerSummary[index].JobNames + "," + jobSetting.JobName;
                                    YammerSummary[index].JobIds = YammerSummary[index].JobIds + "," + jobSetting.JobId;
                                    YammerSummary[index].TargetNetworkName = YammerSummary[index].TargetNetworkName + "," + jobSetting.JobName + "-" + _GroupSetting.TargetNetworkName;
                                    YammerSummary[index].TargetGroupName = YammerSummary[index].TargetGroupName + "," + jobSetting.JobName + "-" + _GroupSetting.TargetGroupName;
                                    YammerSummary[index].GroupCreationApproach = YammerSummary[index].GroupCreationApproach + "," + jobSetting.JobName + "-" + _GroupSetting.GroupPicOption;
                                    YammerSummary[index].MigrationStatus = YammerSummary[index].MigrationStatus + "," + jobSetting.JobName + "-" + jobSetting.JobStatus;
                                }
                                else
                                {
                                    summary.JobIds = jobSetting.JobId;
                                    summary.JobNames = jobSetting.JobName;
                                    // summary.JobLastRunTime = jobSetting.JobLastRunTime;
                                    summary.MigrationStatus = jobSetting.JobName + "-" + jobSetting.JobStatus;
                                    summary.SourceNetworkId = _GroupSetting.SourceNetworkId;
                                    summary.SourceNetworkName = _GroupSetting.SourceNetworkName;
                                    summary.TargetNetworkId = _GroupSetting.TargetNetworkId;
                                    summary.TargetNetworkName = jobSetting.JobName + "-" + _GroupSetting.TargetNetworkName;
                                    summary.SourceGroupId = _GroupSetting.SourceGroupId;
                                    summary.SourceGroupName = _GroupSetting.SourceGroupName;
                                    summary.SourceGroupMail = _GroupSetting.SourceGroupEMail;
                                    summary.TargetGroupId = _GroupSetting.TargetGroupId;
                                    summary.TargetGroupName = jobSetting.JobName + "-" + _GroupSetting.TargetGroupName;
                                    //   summary.TargetGroupMail = _GroupSetting.TargetGroupEMail;
                                    summary.TargetGroupMail = (_GroupSetting.GroupPicOption == "NewGroup") ? _GroupSetting.NewGroupSetting.NewGroupMail : _GroupSetting.TargetGroupEMail;
                                    summary.SourceGroupPrivacy = _GroupSetting.SourceGroupPrivacy;
                                    // summary.TargetGroupPrivacy = _GroupSetting.TargetGroupPrivacy;
                                    summary.TargetGroupPrivacy = (_GroupSetting.GroupPicOption == "NewGroup") ? _GroupSetting.NewGroupSetting.NewGroupPrivacy : _GroupSetting.TargetGroupPrivacy;
                                    // summary.NewGroupPrivacy = _GroupSetting.NewGroupPrivacy;
                                    summary.GroupCreationApproach = jobSetting.JobName + "-" + _GroupSetting.GroupPicOption;
                                    if (jobSetting.IsYammerGroupMigration != "YammerGroupMigration")
                                    {
                                    string msgResult = await Report_DBManager.GetSPDataFromTable("", YammerTables.YammerMessageResult, YammerJobPath);
                                    List<dynamic> msgResults = JsonConvert.DeserializeObject<List<dynamic>>(msgResult);
                                    var grpMsgFilesCount = grpMessages.Find(item => item.groupId == _GroupSetting.SourceGroupId);
                                    summary.TotalSourceGroupConversationsCount = (grpMsgFilesCount != null) ? $"{grpMsgFilesCount.messagesCount}" : "0";
                                    summary.TotalMigratedGroupConversationsCount = msgResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.Action == "ExportMessageVersion" && item.JobId == jobSetting.JobId).Count().ToString();
                                    string filesQuery = "JobId = '" + _GroupSetting.JobId + "'";
                                    string vivaFileResult1 = await Report_DBManager.GetSPDataFromTable(filesQuery, YammerTables.YammerVivaFilesResult, YammerJobPath);
                                    List<dynamic> vivaFileResults1 = JsonConvert.DeserializeObject<List<dynamic>>(vivaFileResult1);
                                    if(vivaFileResults1.Count > 0)
                                    {
                                    summary.TotalSourceGroupFilesCount = (vivaFileResults1.Count > 0) ? vivaFileResults1.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId).Count().ToString() : "0";
                                    summary.TotalMigratedGroupFilesCount = (vivaFileResults1.Count > 0) ? vivaFileResults1.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.StatusCode == 0).Count().ToString() : "0";
                                   // summary.TotalSourceGroupFilesCount = (vivaFileResults1 != null) ? $"{vivaFileResults1.Count().ToString()}" : "0";
                                   // summary.TotalMigratedGroupFilesCount = vivaFileResults1.Where(item => item.StatusCode == 0).Count().ToString();
                                    }
                                    else
                                    {
                                    string fileResult = await Report_DBManager.GetSPDataFromTable("", YammerTables.YammerFilesResult, YammerJobPath);
                                    List<dynamic> fileResults = JsonConvert.DeserializeObject<List<dynamic>>(fileResult);
                                    summary.TotalSourceGroupFilesCount = (grpMsgFilesCount != null) ? $"{grpMsgFilesCount.FilesCount}" : "0";
                                    summary.TotalMigratedGroupFilesCount = fileResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.Action == "UploadFile" && item.JobId == jobSetting.JobId && item.StatusCode == 0).Count().ToString();
                                    }
                                    }
                                    else
                                    {
                                        string reqQuery3 = $"SourceGroupId = '{_GroupSetting.SourceGroupId}' AND Action = 'ExportMessageVersion'";
                                        string groupMessage = await Report_DBManager.GetSPDataFromTable(reqQuery3, YammerTables.MigrateYammerGroupMessages, jobDbPath);
                                        List<dynamic> groupMessages = JsonConvert.DeserializeObject<List<dynamic>>(groupMessage);
                                        string reqQuery4 = "JobId = '" + _GroupSetting.JobId + "' AND SourceGroupId = '" + _GroupSetting.SourceGroupId + "' AND Action = 'ExportMessageVersion' AND StatusCode = '0'";
                                        string groupMsgResult = await Report_DBManager.GetSPDataFromTable(reqQuery4, YammerTables.MigrateYammerGroupMessages, jobDbPath);
                                        List<dynamic> groupMsgResults = JsonConvert.DeserializeObject<List<dynamic>>(groupMsgResult);
                                        string reqQuery5 = "JobId = '" + _GroupSetting.JobId + "'";
                                        string vivaFileResult = await Report_DBManager.GetSPDataFromTable(reqQuery5, YammerTables.YammerVivaFilesResult, jobDbPath);
                                        List<dynamic> vivaJobFileResults = JsonConvert.DeserializeObject<List<dynamic>>(vivaFileResult);
                                        if(vivaJobFileResults.Count > 0)
                                        {
                                            summary.TotalSourceGroupFilesCount = (vivaJobFileResults.Count > 0) ? vivaJobFileResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId).Count().ToString() : "0";
                                            summary.TotalMigratedGroupFilesCount = (vivaJobFileResults.Count > 0) ? vivaJobFileResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.StatusCode == 0).Count().ToString() : "0";
                                        }
                                        else
                                        {
                                            string attachmentFileResult = await Report_DBManager.GetSPDataFromTable("", YammerTables.YammerFilesResult, jobDbPath);
                                            List<dynamic> attachmentFileResults = JsonConvert.DeserializeObject<List<dynamic>>(attachmentFileResult);
                                            summary.TotalSourceGroupFilesCount = attachmentFileResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.Action == "UploadFile" && item.JobId == jobSetting.JobId).Count().ToString();
                                            summary.TotalMigratedGroupFilesCount = attachmentFileResults.Where(item => item.SourceGroupId == _GroupSetting.SourceGroupId && item.Action == "UploadFile" && item.JobId == jobSetting.JobId && item.StatusCode == 0).Count().ToString();
                                        }
                                        summary.TotalSourceGroupConversationsCount = (groupMessages != null) ? $"{groupMessages.Count().ToString()}" : "0";
                                        summary.TotalMigratedGroupConversationsCount = (groupMsgResults != null) ? $"{groupMsgResults.Count().ToString()}" : "0";
                                       // summary.TotalSourceGroupFilesCount = (vivaFileResults != null) ? $"{vivaFileResults.Count().ToString()}" : "0";
                                       // summary.TotalMigratedGroupFilesCount = vivaFileResults.Where(item => item.StatusCode == 0).Count().ToString();
                                    }
                                    YammerSummary.Add(summary);
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex,"Error in Add Yammer settings Data ");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex,"Error in Add Yammer Job Data ");
                    }
                }
                if (YammerSummary.Count > 0)
                {
                    var i = 0;
                    foreach (YammerColumnDetails oneSummary in YammerSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add " + i++ + " of " + YammerSummary.Count + "Yammer Summary Data";
                        await Report_DBManager.AddDataInTable("YammerSummary", oneSummary, sqlAppDataPath);
                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
            }
            catch (Exception error_yamsumaryre)
            {
                log.Error(error_yamsumaryre,"Error in Get Yammer Data");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_yamsumaryre.Message;
                throw error_yamsumaryre;
            }
            return CommonUtil.migrationStatus;
        }

        public static async Task<dynamic> getMessageFilesCount(string query)
        {
            string exportResults = await Report_DBManager.GetSPDataFromTable(query, YammerTables.YammerExportResult, YammerJobPath);
            List<dynamic> _grpexportResults = JsonConvert.DeserializeObject<List<dynamic>>(exportResults);
            foreach (dynamic _exportResult in _grpexportResults)
            {
                try
                {
                    string path = _exportResult.ExtractedPath;
                    dynamic result = _exportResult;
                    if (path != null)
                    {
                        await getContentFromZip(path);
                    }
                }
                catch (Exception err_msg)
                {
                    log.Error(err_msg,"Error in getMessageFilesCount");
                }
            }
            return "Success";
        }

        public static async Task<dynamic> getContentFromZip(string path)
        {
            try
            {
                List<dynamic> myList = new List<dynamic>();
                List<dynamic> groupListDetails = new List<dynamic>();
                path = path + ".zip";
                //path = "C:\\Users\\jijiuser\\Documents\\Tfs\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\NodeLib\\library\\yammer\\NetworkData\\42431987712\\2021-04-04 00-00-00_2021-05-04 00-00-00.zip";
                ZipInputStream zip = new ZipInputStream(System.IO.File.OpenRead(@path));
                var filestream = new FileStream(path, FileMode.Open, FileAccess.Read);
                ZipFile zipfile = new ICSharpCode.SharpZipLib.Zip.ZipFile(filestream);
                ZipEntry item;
                string json = string.Empty;
                string csv = string.Empty;
                while ((item = zip.GetNextEntry()) != null)
                {
                    Console.WriteLine(item.Name);
                    if (item.Name == "Messages.csv" || item.Name == "Files.csv")
                    {
                        var itemName = (item.Name == "Messages.csv") ? "Messages" : "Files";
                        using (StreamReader s = new StreamReader(zipfile.GetInputStream(item)))
                        {
                            csv = s.ReadToEnd();
                            string[] lines = csv.Split(new string[] { "\"\n" }, System.StringSplitOptions.None);

                            if (lines.Length > 1)
                            {
                                // parse headers
                                string[] headers = lines[0].Split(',');
                                List<dynamic> duplicateAuthors = new List<dynamic>();
                                for (int i = 1; i < lines.Length; i++)
                                {
                                    if (string.IsNullOrWhiteSpace(lines[i])) continue;
                                    if (string.IsNullOrEmpty(lines[i])) continue;
                                    string[] data = lines[i].Split(',');
                                    if (data.Length > 0)
                                    {
                                        var anonymousObject = new { };
                                        var obj = JObject.FromObject(anonymousObject);
                                        for (int h = 0; h < headers.Length; h++)
                                        {
                                            obj[headers[h].Replace("\"", "")] = data[h].Replace("\"", "");
                                        }
                                        duplicateAuthors.Add(obj);
                                    }
                                }
                                var filc = duplicateAuthors.Count;
                                foreach (dynamic groups in duplicateAuthors)
                                {
                                    var groupId = groups.group_id;
                                    groupListDetails.Add(groupId);
                                }
                                Console.WriteLine(groupListDetails);
                                myList = groupListDetails.Distinct().ToList();
                                Console.WriteLine(myList);
                                foreach (var GroupId in myList)
                                {
                                    int index = grpMessages.FindIndex(x => x.groupId == GroupId.ToString());
                                    if (index > -1)
                                    {
                                        List<dynamic> tempList = duplicateAuthors.Where(x => x.group_id == GroupId.ToString()).ToList();
                                        if (itemName == "Messages")
                                        {
                                            grpMessages[index].messagesCount = grpMessages[index].messagesCount + tempList.Count;
                                        }
                                        else
                                        {
                                            grpMessages[index].FilesCount = grpMessages[index].FilesCount + tempList.Count;
                                        }
                                    }
                                    else
                                    {
                                        List<dynamic> tempList = duplicateAuthors.Where(x => x.group_id == GroupId.ToString()).ToList();
                                        var obj1 = new groupMessages();
                                        obj1.groupId = tempList[0].group_id;
                                        obj1.groupName = tempList[0].group_name;
                                        obj1.messagesCount = itemName == "Messages" ? tempList.Count : 0;
                                        obj1.FilesCount = itemName == "Files" ? tempList.Count : 0;
                                        grpMessages.Add(obj1);
                                    }
                                }
                            //    Console.WriteLine(grpMessages);
                            }
                        }
                    }
                }
            }
            catch (Exception err_con)
            {
                log.Error(err_con,"Error in getContentFromZip");
            }
            return "new";
        }

        public static void getProfilePath()
        {
            TokenValidation.CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            sourceTenantId = TokenValidation.GetTenantId("migrationSrcTenant_token");
            targetTenantId = TokenValidation.GetTenantId("migrationTrgtTenant_token");
            appdatapath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db";
            sqlAppDataPath = curPath + appdatapath;
            sqlCommonDBPath = curPath + CommonDBPath;
            TokenValidation.sqlDbPath = curPath + TokenValidation.CommonDBPath;
            YammerJobPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? curPath + $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\YammerJob_DB\\YammerJobs.db" : curPath + "\\MigrationManager_DB\\YammerJob_DB\\YammerJobs.db";
        }


        class YammerTables
        {
            public const string YammerNetworkSettings = "YammerNetworkSettings";
            public const string JobSettings = "JobSettings";
            public const string YammerGroupSettings = "YammerGroupSettings";
            public const string Yammer_ActionResults = "Yammer_ActionResults";
            public const string YammerMessageResult = "YammerMessageResult";
            public const string YammerFilesResult = "YammerFilesResult";
            public const string YammerExportResult = "YammerExportResult";
            public const string YammerGroupMessages = "YammerGroupMessages";
            public const string MigrateYammerGroupMessages = "MigrateYammerGroupMessages";
            public const string YammerVivaFilesResult = "YammerVivaFilesResult";
        }
    }
}
