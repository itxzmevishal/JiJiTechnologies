using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Threading.Tasks;
using Serilog;

namespace ReportSummary
{
    public class PlannerSummary
    {
        private static readonly ILogger log = Serilog.Log.ForContext<PlannerSummary>();
        //  private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        //  private static string dbpath = "JiJicoreSvc\\Apps4Pro_Migration_Manager_DB.db";
        //  public static string sqlDbPath = curPath + dbpath;
        //  public static string appdatapath = "JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        // private static string dbpath = "JiJicoreSvc\\Apps4Pro_Migration_Manager_DB.db";
        private static string dbpath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string sqlDbPath = curPath + dbpath;
        // public static string appdatapath = "JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
        public static string appdatapath = "\\AppData\\MigrationManagerSummary.db";
        public static string planJobPath = "\\MigrationManager_DB\\GroupsAndPlansJob_DB\\MigrationJob_";
        public static string sqlAppDbPath = curPath + appdatapath;
        public static string sourceTenantId = string.Empty;
        public static string targetTenantId = string.Empty;

        public static Report_DBManager sqlliteDb = new Report_DBManager();

        public static SQLiteConnection GetDBConnection(string dbPath)
        {
            SQLiteConnection conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;BusyTimeout=3000;");
            return conn;
        }


        public static async Task<dynamic> GetPlannerSummaryData()
        {
            try
            {
                Console.WriteLine("Enter GetPlannerSummaryData");
                getProfilePath();
                List<PlannerColumnDetails> PlanSummary = new List<PlannerColumnDetails>();
                Report_DBManager.CreateTables("PlannerSummary", curPath + appdatapath);
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get Group/Planner Job";
                string JobSettingsStr = await Report_DBManager.GetSPDataFromTable("JobType ='Groups' OR JobType ='Plans'", PlanTables.JobSettings, sqlDbPath);
                List<JobSettings> _jobSettings = JsonConvert.DeserializeObject<List<JobSettings>>(JobSettingsStr);
                var m = 1;
                foreach (JobSettings jobSetting in _jobSettings)
                {
                    try
                    {
                        string planJobDBPath = planJobPath + jobSetting.JobId + ".db";
                        string GroupSettingsStr = await Report_DBManager.GetSPDataFromTable("", PlanTables.GroupSettings, planJobDBPath);
                        List<PlanSettings> _GrpSettingsStr = JsonConvert.DeserializeObject<List<PlanSettings>>(GroupSettingsStr);
                        foreach (PlanSettings _grpSetting in _GrpSettingsStr)
                        {
                            string PlanSettingsStr = await Report_DBManager.GetSPDataFromTable("SourceGroupId = '" + _grpSetting.SourceGroupId + "'", PlanTables.Group_PlanSettings, planJobDBPath);
                            List<PlanSettings> _PlanSettingsStr = JsonConvert.DeserializeObject<List<PlanSettings>>(PlanSettingsStr);
                            var n = 0;
                            if (_PlanSettingsStr.Count > 0)
                            {
                                foreach (PlanSettings _PlanSetting in _PlanSettingsStr)
                                {
                                    CommonUtil.migrationStatus.ProgressMsg = "Job(" + jobSetting.JobName + ") " + m + " of " + _jobSettings.Count + " - resolve plansettings " + n++ + " of " + _PlanSettingsStr.Count;
                                    Console.WriteLine("_PlanSetting", JsonConvert.SerializeObject(_PlanSetting));
                                    var summary = new PlannerColumnDetails();
                                    try
                                    {
                                        var actionInfo = new PlanActionInfo();
                                        int index = PlanSummary.FindIndex(data => data.SourcePlanId == _PlanSetting.SourcePlanId);
                                        if (index > -1)
                                        {
                                            PlanSummary[index].JobNames = PlanSummary[index].JobNames + ", " + jobSetting.JobName;
                                            PlanSummary[index].JobIds = PlanSummary[index].JobIds + ", " + jobSetting.JobId;
                                            PlanSummary[index].TargetPlanName = PlanSummary[index].TargetPlanName + ", " + _PlanSetting.TargetPlanName;
                                            actionInfo = await getPlanActionResultsInfo(_PlanSetting, jobSetting.JobId, planJobDBPath);
                                            if (actionInfo.SourceGroup != "")
                                            {
                                                PlanSummary[index].TargetGroupName = PlanSummary[index].TargetGroupName + ", " + actionInfo.TargetGroup;
                                                PlanSummary[index].MigrationStatus = PlanSummary[index].MigrationStatus + ", " + $"{actionInfo.Status}({jobSetting.JobName})";
                                            }
                                                
                                        }
                                        else
                                        {
                                            summary.JobIds = jobSetting.JobId;
                                            summary.JobNames = jobSetting.JobName;
                                            summary.SourceGroupId = _PlanSetting.SourceGroupId;
                                            summary.SourcePlanId = _PlanSetting.SourcePlanId;
                                            summary.SourcePlanName = _PlanSetting.SourcePlanName;
                                            summary.TargetPlanName = _PlanSetting.TargetPlanName;
                                            summary.GroupCreationApproach = _grpSetting.GroupPicOption;
                                            actionInfo = await getPlanActionResultsInfo(_PlanSetting, jobSetting.JobId, planJobDBPath);
                                            if (actionInfo.SourceGroup != "")
                                            {
                                                summary.SourceGroupName = actionInfo.SourceGroup;
                                                summary.TargetGroupName = actionInfo.TargetGroup;
                                                summary.TargetGroupId = actionInfo.TargetGroupId;
                                                summary.TargetPlanId = actionInfo.TargetPlanId;
                                                summary.TotalNoOfTasksinSource = actionInfo.TotalTasks;
                                                summary.TotalNumberofTasksMigrated = actionInfo.TotalMigratedTasks;
                                                summary.ErrorCount = actionInfo.FailedTasks;
                                                summary.IsTeamsAssociatedinSource = false;
                                                summary.IsTeamsAssociatedinTarget = false;
                                                summary.MigrationStatus = $"{actionInfo.Status}({jobSetting.JobName})";
                                                Console.WriteLine(summary.TotalNoOfTasksinSource);
                                                PlanSummary.Add(summary);
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Error in Add Plans Info " + ex);
                                    }
                                }
                            }
                        }
                        m++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error in Add Plans Job Data " + ex);
                    }
                    //OneDriveSummary.Add(summary);
                }
                if (PlanSummary.Count > 0)
                {
                    var i = 0;
                    foreach (PlannerColumnDetails plnSummary in PlanSummary)
                    {
                        CommonUtil.migrationStatus.ProgressMsg = "Add Plan Summary Data " + i++ + " of " + PlanSummary.Count;
                        await Report_DBManager.AddDataInTable("PlannerSummary", plnSummary, sqlAppDbPath);
                    }
                }
                CommonUtil.migrationStatus.Status = "Completed";
               //  return PlanSummary;
            }
            catch (Exception error_plansumaryre)
            {
                log.Error(error_plansumaryre, "Error in Get Planner Data");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = error_plansumaryre.Message;
                throw error_plansumaryre;
            }
            return CommonUtil.migrationStatus;
        }

        public static async Task<dynamic> getPlanActionResultsInfo(PlanSettings planSettings, string JobId, string pjobbPath)
        {
            var ActionInfo = new PlanActionInfo();
            var returnVal = new PlanActionInfo();
            try
            {
                getProfilePath();
                // string planJobDBPath = planJobPath + jobSetting.JobId + ".db";
                string reqQuery = "SourcePlanId = '" + planSettings.SourcePlanId + "' AND SourceGroupId = '" + planSettings.SourceGroupId + "' AND Action = 'MigratePlan' AND JobId = '" + JobId + "'";
                string planActionRes = await Report_DBManager.GetSPDataFromTable(reqQuery, PlanTables.MigratePlannerAndTab, pjobbPath);
                List<PlanActionInfo> planRes = JsonConvert.DeserializeObject<List<PlanActionInfo>>(planActionRes);
                returnVal.Status = (planRes.Count > 0) ? (planRes[0].StatusCode == "0") ? "Success" : (planRes[0].StatusCode == "25") ? "Stopped" : "Failed" : "Success";
                returnVal.TotalTasks = (planRes.Count > 0) ? planRes[0].TotalTasks : 0;
                returnVal.SourceGroup = (planRes.Count > 0) ? planRes[0].SourceGroup : "";
                returnVal.TargetGroup = (planRes.Count > 0) ? planRes[0].TargetGroup : "";
                returnVal.TargetGroupId = (planRes.Count > 0) ? planRes[0].TargetGroupId : "";
                returnVal.TargetPlanId = (planRes.Count > 0) ? planRes[0].TargetPlanId : "";
                string res = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{PlanTables.PlannerResults}' WHERE SourcePlanId = '" + planSettings.SourcePlanId + "' AND StatusCode = '0' AND JobId = '" + JobId + "'", pjobbPath);
                Count resObj = JsonConvert.DeserializeObject<List<Count>>(res)[0];
                returnVal.TotalMigratedTasks = resObj.COUNT;
                string res1 = await Report_DBManager.GetDataFromSQLQuery($"SELECT COUNT(*) FROM '{PlanTables.PlannerResults}' WHERE SourcePlanId = '" + planSettings.SourcePlanId + "' AND StatusCode != '0' AND JobId = '" + JobId + "'", pjobbPath);
                Count resObj1 = JsonConvert.DeserializeObject<List<Count>>(res1)[0];
                returnVal.FailedTasks = resObj1.COUNT;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in getPlanActionResultsInfo" + ex);
            }
            return returnVal;
        }

        public static void getProfilePath()
        {
            TokenValidation.CommonDBPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            dbpath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\Apps4Pro_Migration_Manager_DB.db" : "\\Apps4Pro_Migration_Manager_DB.db";
            sourceTenantId = TokenValidation.GetTenantId("migrationSrcTenant_token");
            targetTenantId = TokenValidation.GetTenantId("migrationTrgtTenant_token");
            appdatapath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? $"\\{ReportProvider.ProfileId}\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db" : $"\\AppData\\MigrationManagerSummary_{sourceTenantId}_{targetTenantId}_DB.db";
            sqlAppDbPath = curPath + appdatapath;
            sqlDbPath = curPath + dbpath;
            TokenValidation.sqlDbPath = curPath + TokenValidation.CommonDBPath;
            planJobPath = !string.IsNullOrEmpty(ReportProvider.ProfileId) ? curPath + $"\\{ReportProvider.ProfileId}\\MigrationManager_DB\\GroupsAndPlansJob_DB\\MigrationJob_" : curPath + "\\MigrationManager_DB\\GroupsAndPlansJob_DB\\MigrationJob_";
        }
        class PlanTables
        {
            public const string JobSettings = "JobSettings";
            public const string Group_PlanSettings = "Group_PlanSettings";
            public const string GroupSettings = "GroupSettings";
            public const string MigratePlannerAndTab = "MigratePlannerAndTab";
            public const string PlannerResults = "PlannerResults";
        }
    }
}
