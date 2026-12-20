//using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Serilog;

namespace ReportSummary
{
    public class ReportProvider
    {
        private static readonly ILogger log = Serilog.Log.ForContext<ReportProvider>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(ReportProvider));
        //public static string appdatapath = "JiJicoreSvc\\AppData\\MigrationManagerSummary.db";
        //private static string dbpath = "JiJicoreSvc\\Apps4Pro_Migration_Manager_DB.db";
        //private static string curPath = "C:\\Users\\jijiadmin\\source\\Workspaces\\Migration Manager\\JiJiCoreSvc\\";
        //private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        //private static string dbpath = "\\Apps4Pro_Migration_Manager_DB.db";
        //public static string appdatapath = "\\AppData\\MigrationManagerSummary.db";
        //public static string sqlDbPath = curPath + dbpath;
        //public static string sqlAppDbPath = curPath + appdatapath;
        public static string ProfileId = string.Empty;
        public async Task<dynamic> Method(string input)
        {
            // MigrationStatus statusInfo = new MigrationStatus();
            try
            {
                //log.Error("curPath", new Exception(curPath));
                //log.Error("appdatapath", new Exception(appdatapath));
                //log.Error("sqlAppDbPath", new Exception(sqlAppDbPath));
                //Report_DBManager.GetDBConnection(sqlAppDbPath);
                //Report_DBManager.CreateDatabaseAndTable(sqlAppDbPath);
                Thread t = new Thread(() =>
                {
                    addSummaryData(input);
                });
                t.Start();
                CommonUtil.migrationStatus.Status = "InProgress";
                CommonUtil.migrationStatus.ProgressMsg = "Get Summary Data";
                CommonUtil.migrationStatus.Results = null;

                return JsonConvert.DeserializeObject(JsonConvert.SerializeObject(CommonUtil.migrationStatus));

            } catch(Exception ex)
            {
                log.Error(ex,"Error-main");
                CommonUtil.migrationStatus.Status = "Failed";
                CommonUtil.migrationStatus.Message = ex.Message;
                CommonUtil.migrationStatus.Results = null;
                return JsonConvert.DeserializeObject(JsonConvert.SerializeObject(CommonUtil.migrationStatus));
            }
        }

        public async Task addSummaryData(string input)
        {
            if (input == "OneDriveSummary")
            {
                await OneDriveSummary.GetOneDriveJobSummaryData();
            }
            else if (input == "PrivateChatSummary")
            {
                PrivateChatReportSummary.GetPrivateChatSummaryReport();
            }
            else if (input == "PrivateChatDetailedSummary")
            {
                PrivateChatReportSummary.GetPrivateChatDetailedSummaryReport();
            }
            else if (input == "MigratedChatsDetailsSummaryV1")
            {
                PrivateChatReportSummary.GetMigratedChatsDetailsSummaryReport();
            }
            else if (input == "MigratedUserChatsSummary")
            {
                PrivateChatReportSummary.GetMigratedUserChatsSummaryReport();
            }
            else if (input == "AllVMsPrivateChatDetailedSummary")
            {
                PrivateChatReportSummary.getAllVMsPrivateChatSummaryReport();
            }
            else if (input == "SyncPrivateChatDetails")
            {
                PrivateChatReportSummary.SyncPrivateChatMigratedDetails();
            }
            else if (input == "PlannerSummary")
            {
                await PlannerSummary.GetPlannerSummaryData();
                // await PlannerMigrationSummary.GetPlannerDataFromDB(tableName, sqlDbPath, sqlAppDbPath);
            }
            else if (input == "YammerSummary")
            {
                await YammerSummary.GetYammerJobSummaryData();
            }
            else if (input == "TeamsSummary")
            {
                TeamsSummary teamsSummary = new TeamsSummary();
                await teamsSummary.getTeamsSummaryReport(input);
            }
            else if (input == "TeamsDetailedSummary")
            {
                TeamsSummary teamsSummary = new TeamsSummary();
                await teamsSummary.getTeamsSummaryReport(input);
            }
            else if (input == "SharePointSiteSummary")
            {
                SharePointSummary spSummary = new SharePointSummary();
                await spSummary.getSitesSummaryReport(input);
            }
            else if (input == "SharePointSiteDetailedSummary")
            {
                SharePointSummary spSummary = new SharePointSummary();
                await spSummary.getSitesSummaryReport(input);
            }
            else if (input == "SyncTeamsDetails")
            {
                TeamsSummary teamsSummary = new TeamsSummary();
                teamsSummary.SyncTeamsMigratedDetails();
            }
            else if(input == "AllVMsTeamDetailedSummary")
            {
                TeamsSummary teamsSummary = new TeamsSummary();
                teamsSummary.getAllVMsTeamSummaryReport();
            }
            else if (input == "SyncSharepointDetails")
            {
                SharePointSummary spSummary = new SharePointSummary();
                spSummary.SyncSharepointMigratedDetails();
            }
            else if (input == "AllVMsSiteDetailedSummary")
            {
                SharePointSummary spSummary = new SharePointSummary();
                spSummary.getAllVMsSiteSummaryReport();
            }
            // else
            // {
            //   await getContentFromZip();
            // }

        }

      //  public async Task<MigrationStatus> getContentFromZip()
       // {
       // C: \Users\jijiadmin\source\Workspaces\Migration Manager\JiJiCoreSvc\JiJiCoreSvc\AppData\Yammer\NetworkData\41178652672\2021 - 02 - 12 00 - 00 - 00_2021 - 03 - 14 00 - 00 - 00.zip
       //     string path = "C:\\Users\\jijiadmin\\source\\Workspaces\\Migration Manager\\JiJiCoreSvc\\JiJiCoreSvc\\AppData\\Yammer\\NetworkData\\41178652672\\User.zip";
       //     var result = new Dictionary<string, MemoryStream>();
       //     ZipInputStream zip = new ZipInputStream(File.OpenRead(@path));
       //     ZipEntry item;
       //     while ((item = zip.GetNextEntry()) != null)
       //     {
       //         Console.WriteLine(item.DateTime);
       //     }

       //     CommonUtil.migrationStatus.Status = "Completed";
       //     return CommonUtil.migrationStatus;
      //  }
    }
}