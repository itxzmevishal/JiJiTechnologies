using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Text;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Net.NetworkInformation;
using System.Linq;
using System.Threading.Tasks;
using Serilog;

namespace ReportSummary
{
    public class OneDriveSummary
    {
        private static readonly ILogger log = Serilog.Log.ForContext<OneDriveSummary>();
        //private static string curPath = "C:\\Users\\jijiadmin\\source\\Workspaces\\Migration Manager\\JiJiCoreSvc\\";
        /* private static string dbpath = "JiJicoreSvc\\Apps4Pro_Migration_Manager_DB.db";
         public static string sqlDbPath = curPath + dbpath;
         public static string appdatapath = "JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
         public static string OneDriveJobPath = "JiJicoreSvc\\MigrationManager_DB\\OneDriveJob_DB\\MigrationJob_";*/
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        private static string dbpath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string sqlDbPath = curPath + dbpath;
        public static string appdatapath = "\\AppData\\MigrationManagerSummary.db";
        public static string OneDriveJobPath = "\\MigrationManager_DB\\OneDriveJob_DB\\MigrationJob_";
        public static string sqlAppDbPath = curPath + appdatapath;
        public static Report_DBManager sqlliteDb = new Report_DBManager();
        public static SQLiteConnection GetDBConnection(string dbPath)
        {
            SQLiteConnection conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;BusyTimeout=3000;");
            return conn;
        }

        public static async Task<dynamic> GetOneDriveJobSummaryData()
        {
            try
            {
                List<OneDriveColumnDetails> OneDriveSummary = new List<OneDriveColumnDetails>();
                Report_DBManager.CreateTables("OneDriveSummary", curPath + appdatapath);
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get OneDrive Job";
                string JobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType ='OneDrive'", OneDriveTables.JobSettings, sqlDbPath);
                List<JobSettings> _jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(JobSettingsStr);
                var m = 1;
                foreach (JobSettings jobSetting in _jobSettings)
                {
                    CommonUtil.migrationStatus.ProgressMsg = "Processing -" + jobSetting.JobName;
                    try
                    {
                        var summary = new OneDriveColumnDetails();
                        DataTable dataTable = new DataTable();
                        string OnedriveJobDBPath = curPath + OneDriveJobPath + jobSetting.JobId + ".db";
                        CommonUtil.migrationStatus.ProgressMsg = "Get OneDriveSettings";
                        string OnedriveSettingsStr = await Report_DBManager.GetSPDataFromTable("", OneDriveTables.OneDriveSettings, OnedriveJobDBPath);
                        List<OneDriveSettings> _OnedriveSettings = JsonConvert.DeserializeObject<List<OneDriveSettings>>(OnedriveSettingsStr);
                        var n = 0;
                        foreach (OneDriveSettings _OneDriveSetting in _OnedriveSettings)
                        {
                            try
                            {
                                CommonUtil.migrationStatus.ProgressMsg = "Job(" + jobSetting.JobName + ") " + m + " of " + _jobSettings.Count + " - resolve onedrivesettings " + n++ + " of " + _OnedriveSettings.Count;
                                var filesInfo = new OneDriveFilesInfo();
                                int index = OneDriveSummary.FindIndex(data => data.SourceUserId == _OneDriveSetting.SourceUserId);
                                if (index > -1)
                                {
                                    OneDriveSummary[index].JobNames = OneDriveSummary[index].JobNames + ", " + jobSetting.JobName;
                                    OneDriveSummary[index].JobIds = OneDriveSummary[index].JobIds + ", " + jobSetting.JobId;
                                    OneDriveSummary[index].TargetUserName = OneDriveSummary[index].TargetUserName + ", " + _OneDriveSetting.TargetUserName;
                                    filesInfo = await getOneDriveActionResults(_OneDriveSetting.SourceUserId, jobSetting.JobId, OnedriveJobDBPath);
                                    OneDriveSummary[index].TotalMigratedFilesCount = OneDriveSummary[index].TotalMigratedFilesCount + filesInfo.MigratedFilesCount;
                                    OneDriveSummary[index].OneNoteFilesCount = OneDriveSummary[index].OneNoteFilesCount + filesInfo.OneNoteFilesCount;
                                    OneDriveSummary[index].WhiteboardFilesCount = OneDriveSummary[index].WhiteboardFilesCount + filesInfo.WhiteboardFilesCount;
                                    OneDriveSummary[index].MigrationStatus = OneDriveSummary[index].MigrationStatus + ", " + $"{filesInfo.MigrationStatus}({jobSetting.JobName})";

                                    //int jobLastRunDateTime = DateTime.Compare(Convert.ToDateTime(OneDriveSummary[index].JobLastRunTime), Convert.ToDateTime(jobSetting.JobLastRunTime));
                                    /*if ((Convert.ToDateTime(OneDriveSummary[index].JobLastRunTime)) < (Convert.ToDateTime(jobSetting.JobLastRunTime)))
                                    {
                                        OneDriveSummary[index].MigrationStatus = filesInfo.MigrationStatus;
                                    }*/
                                }
                                else
                                {
                                    summary.JobIds = jobSetting.JobId;
                                    summary.JobNames = jobSetting.JobName;
                                    summary.JobLastRunTime = jobSetting.JobLastRunTime;
                                    summary.MigrationStatus = jobSetting.JobStatus;
                                    summary.SourceUserId = _OneDriveSetting.SourceUserId;
                                    summary.SourceUserMail = _OneDriveSetting.SourceUserMail;
                                    summary.SourceUserName = _OneDriveSetting.SourceUserName;
                                    summary.TargetUserId = _OneDriveSetting.TargetUserId;
                                    summary.TargetUserMail = _OneDriveSetting.TargetUserMail;
                                    summary.TargetUserName = _OneDriveSetting.TargetUserName;
                                    filesInfo = await getOneDriveActionResults(_OneDriveSetting.SourceUserId, jobSetting.JobId, OnedriveJobDBPath);
                                    summary.MigrationStatus = $"{filesInfo.MigrationStatus}({jobSetting.JobName})";
                                    summary.TotalFilesCount = filesInfo.TotalFilesCount;
                                    summary.TotalMigratedFilesCount = filesInfo.MigratedFilesCount;
                                    summary.OneNoteFilesCount = filesInfo.OneNoteFilesCount;
                                    summary.WhiteboardFilesCount = filesInfo.WhiteboardFilesCount;
                                    Console.WriteLine(summary.TotalFilesCount);
                                    OneDriveSummary.Add(summary);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error in Add OneDrive settings Data " + ex);
                            }
                        }
                        m++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error in Add OneDrive Job Data " + ex);
                    }
                    //OneDriveSummary.Add(summary);
                }
                if (OneDriveSummary.Count > 0)
                {
                    var i = 0;
                    foreach (OneDriveColumnDetails oneSummary in OneDriveSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add OneDrive Summary Data " + i++ + " of " + OneDriveSummary.Count;
                        await Report_DBManager.AddDataInTable("OneDriveSummary", oneSummary, curPath + appdatapath);
                       
                    }
                }
                CommonUtil.migrationStatus.Status = "Completed"; 
            }
            catch (Exception error_chatsumaryre)
            {
                log.Error(error_chatsumaryre, "Error in Get OneDrive Data");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_chatsumaryre.Message;
                throw error_chatsumaryre;
            }
            return CommonUtil.migrationStatus;
        }

        public static async Task<dynamic> getOneDriveActionResults(string UserId, string JobId, string dbPath)
        {
            var ActionInfo = new OneDriveActionResultInfo();
            var returnVal = new OneDriveFilesInfo();
            try
            {
                string reqQuery = "SourceUserId = '" + UserId + "' AND Action = 'MigrateOneDriveFiles' AND JobId = '" + JobId + "'";
                string onedriveActionRes = await Report_DBManager.GetSPDataFromTable(reqQuery, OneDriveTables.OneDriveActionResults, dbPath);
                List<OneDriveActionResultInfo> onedrivedriveRes = JsonConvert.DeserializeObject<List<OneDriveActionResultInfo>>(onedriveActionRes);
                returnVal.MigrationStatus = (onedrivedriveRes.Count > 0) ? ((onedrivedriveRes[0].StatusCode == "0") ? "Success" : (onedrivedriveRes[0].StatusCode == "25") ? "Stopped" : "Failed") : "Success";
                returnVal.TotalFilesCount = (onedrivedriveRes.Count > 0) ? onedrivedriveRes[0].TotalFiles : 0;
                string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{OneDriveTables.OneDriveFilesResults}' WHERE SourceUserId = '" + UserId + "' AND JobId = '" + JobId + "' AND Action = 'UploadFile'", dbPath);
                Count resObj = JsonConvert.DeserializeObject<List<Count>>(res)[0];
                returnVal.MigratedFilesCount = resObj.COUNT;
                string res1 = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{OneDriveTables.MigrateOneNoteDriveFile}' WHERE SourceUserId = '" + UserId + "' AND Action = 'MigrateOneNoteDriveFile' AND JobId = '" + JobId + "'", dbPath);
                Count resOb1 = JsonConvert.DeserializeObject<List<Count>>(res1)[0];
                returnVal.OneNoteFilesCount = resOb1.COUNT;
                string res2 = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{OneDriveTables.WhiteBoardsFilesResults}' WHERE SourceUserId = '" + UserId + "' AND Action = 'CreateWhiteBoard File' AND JobId = '" + JobId + "'", dbPath);
                Count resObj2 = JsonConvert.DeserializeObject<List<Count>>(res2)[0];
                returnVal.WhiteboardFilesCount = resObj2.COUNT;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in getOneDriveActionResults" + ex);
            }
            return returnVal;
        }

        class OneDriveTables
        {
            public const string OneDriveSettings = "OneDriveSettings";
            public const string JobSettings = "JobSettings";
            public const string OneDriveActionResults = "OneDriveActionResults";
            public const string OneDriveFilesResults = "OneDriveFilesResults";
            public const string MigrateOneNoteDriveFile = "MigrateOneNoteDriveFile";
            public const string WhiteBoardsFilesResults = "WhiteBoardsFilesResults";
        }
    }
}