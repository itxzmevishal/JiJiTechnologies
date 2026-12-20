using Common;
using Newtonsoft.Json;
using System;
using System.IO;
using Common.Modals;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace JiJiCoreSvc.AppLib
{
    public class AppMigration
    {
        private static string GeneralDBPath = "./";
        private static string AppDataDBPath = "./AppData";
        private static string TeamsCommonDBPath = "./AppData/Teams";
        private static string PlansCommonDBPath = "./AppData/Plans";
        private static string SharePointCommonDBPath = "./AppData/SharePoint";
        private static string TaskDBPath = "./MigrationManager_DB";
        private static string ConfigFilePath = "./Database";
        //private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly ILogger log = Serilog.Log.ForContext<Startup>();
        public static void StartMultiTenantSupportCompatabilityMigraiton()
        {
            try
            {
                string sql_GeneralDBPath =  Path.Combine(Path.GetFullPath(GeneralDBPath), "Apps4Pro_Migration_Manager_DB.db");
                string settingsInfo = SQLDBManager.GetDataFromGeneralDB("CompatabilitySettingsForV2", "General_Settings", sql_GeneralDBPath);
                CompatabilitySetttingsInfo compatabilitySettingsInfo = (settingsInfo != null) ? JsonConvert.DeserializeObject<CompatabilitySetttingsInfo>(settingsInfo) : null;
                if(compatabilitySettingsInfo == null)
                {
                    CompatabilitySetttings compatabilitySetting = new CompatabilitySetttings();
                    compatabilitySettingsInfo = new CompatabilitySetttingsInfo();
                    compatabilitySettingsInfo.Version = "1.0";
                    compatabilitySettingsInfo.IsUpdated = false;
                    string sourceTokenInfo = SQLDBManager.GetDataFromGeneralDB("migrationSrcTenant_token", "General_Settings", sql_GeneralDBPath);
                    TokenDetail sourceToken = (sourceTokenInfo != null) ? JsonConvert.DeserializeObject<TokenDetail>(sourceTokenInfo) : null;
                    string sourceTenantId = sourceToken.tenantId;
                    string targetTokenInfo = SQLDBManager.GetDataFromGeneralDB("migrationTrgtTenant_token", "General_Settings", sql_GeneralDBPath);
                    TokenDetail targetToken = (targetTokenInfo != null) ? JsonConvert.DeserializeObject<TokenDetail>(targetTokenInfo) : null;
                    string targetTenantId = targetToken.tenantId;
                    string tenantPartSuffix = $"{sourceTenantId}_{targetTenantId}";
                    string AppData_Path = Path.GetFullPath(AppDataDBPath);
                    string AppData_Teams_Path = Path.GetFullPath(TeamsCommonDBPath); 
                    string AppData_Plans_Path = Path.GetFullPath(PlansCommonDBPath);
                    string AppData_SharePoint_Path = Path.GetFullPath(SharePointCommonDBPath);
                    string Source_Teams_Task_DBPath = Path.Combine(Path.GetFullPath(TaskDBPath), "TeamsTask_DB");
                    string Source_SharePoint_Task_DBPath = Path.Combine(Path.GetFullPath(TaskDBPath), "SharePointTask_DB");
                    //string AppMapping_SourcePath = "C:\\Users\\jijiadmin\\Documents\\TFS\\JiJiCoreSvc-branch-V5450\\JiJiCoreSvc\\AppData\\ApplicationMapping_DB.db";
                    //string AppMapping_TargetPath = $"C:\\Users\\jijiadmin\\Documents\\TFS\\JiJiCoreSvc-branch-V5450\\JiJiCoreSvc\\AppData\\ApplicationMapping_{tenantPartSuffix}_DB.db";
                    MigrateMultiTenantSupportFile(AppData_Path, sourceTenantId, targetTenantId);
                    MigrateMultiTenantSupportFile(AppData_Teams_Path, sourceTenantId, targetTenantId);
                    MigrateMultiTenantSupportFile(AppData_Plans_Path, sourceTenantId, targetTenantId);
                    MigrateMultiTenantSupportFile(AppData_SharePoint_Path, sourceTenantId, targetTenantId);
                    MigrateMultiTenantSupporolders(Source_Teams_Task_DBPath, "TeamsTask_DB", tenantPartSuffix);
                    MigrateMultiTenantSupporolders(Source_SharePoint_Task_DBPath, "SharePointTask_DB", tenantPartSuffix);
                    RenameTables(sql_GeneralDBPath, tenantPartSuffix);
                    compatabilitySettingsInfo.IsUpdated = true;
                    compatabilitySetting.key_Setting = "CompatabilitySettingsForV2";
                    compatabilitySetting.Value = compatabilitySettingsInfo;
                    var keys = compatabilitySetting.GetType().GetProperties();
                    SQLDBManager.AddDataInTable("General_Settings", keys, compatabilitySetting,sql_GeneralDBPath);
                } else
                {
                    log.Error("Setting-" + JsonConvert.SerializeObject(compatabilitySettingsInfo));
                }
            } catch(Exception ex)
            {
                log.Error(ex,"StartMultiTenantSupportCompatabilityMigraiton");
            }
        }

        private static void MigrateMultiTenantSupportFile(string sourceDirPath, string sourceTenantId, string targetTenantId)
        {
            string tenantPartSuffix = $"{sourceTenantId}_{targetTenantId}";
            if(Directory.Exists(sourceDirPath))
            {
                foreach (string sourcefilePath in Directory.GetFiles(sourceDirPath))
                {
                    string file_name = Path.GetFileNameWithoutExtension(sourcefilePath).Replace("_DB", "");
                    string DB_TargetPath = null;
                    string newTableName = string.Empty;
                    if (file_name.StartsWith("SourceTenant"))
                    {
                        newTableName = $"{file_name.Replace("SourceTenant", "")}_{sourceTenantId}";
                        DB_TargetPath = $"{sourceDirPath}\\{file_name.Replace("SourceTenant", "")}_{sourceTenantId}_DB.db";
                    }
                    else if (file_name.StartsWith("TargetTenant"))
                    {
                        newTableName = $"{file_name.Replace("TargetTenant", "")}_{targetTenantId}";
                        DB_TargetPath = $"{sourceDirPath}\\{file_name.Replace("TargetTenant", "")}_{targetTenantId}_DB.db";
                    }
                    else if (file_name.Equals("MigrationManagerSummary") || file_name.Equals("ApplicationMapping") || file_name.Equals("Teams_Common") || file_name.Equals("SharePoint_Common"))
                    {
                        DB_TargetPath = $"{sourceDirPath}\\{file_name}_{sourceTenantId}_{targetTenantId}_DB.db";
                    }

                    if (DB_TargetPath != null && !File.Exists(DB_TargetPath))
                    {
                        File.Copy(sourcefilePath, DB_TargetPath, true);
                        if(!string.IsNullOrEmpty(newTableName))
                        {
                            SQLDBManager.RenameTableNames(file_name, newTableName, DB_TargetPath);
                        }
                    }
                }
            }
        }

        private static void MigrateMultiTenantSupporolders(string sourceDirPath,string sourceFolder, string tenantPartSuffix)
        {
            if(Directory.Exists(sourceDirPath))
            {
                string targetDirPath = sourceDirPath.Replace(sourceFolder, sourceFolder.Replace("_DB","") + "_" + tenantPartSuffix + "_DB");
                if (!Directory.Exists(targetDirPath))
                {
                    Directory.CreateDirectory(targetDirPath);
                }
                foreach (string sourcefilePath in Directory.GetFiles(sourceDirPath))
                {
                    string file_name = Path.GetFileName(sourcefilePath);
                    string targetFilePath = $"{targetDirPath}\\{file_name}";
                    if (!File.Exists(targetFilePath))
                    {
                        File.Copy(sourcefilePath, targetFilePath, true);
                    }
                }
            }
        }

        private static void RenameTables(string dpPath, string tenantPartSuffix)
        {
            foreach (string table in new string[] { "TaskSettings" })
            {
                string newTableName = $"{table}_{tenantPartSuffix}";
                SQLDBManager.RenameTableNames(table, newTableName, dpPath);
            }
        }
        public static string GetApplicationProfile()
        {
            try
            {
                string configFilePath = Path.Combine(Path.GetFullPath(ConfigFilePath), "ProfileSettings.json");
                string jsonString = JSONHelper.ReadDataFromJSON(configFilePath);
                ProfileSettings config = JsonConvert.DeserializeObject<ProfileSettings>(jsonString);
                List<AppProfileDetail> ColumnDetails = new List<AppProfileDetail>();
                ColumnDetails = config.ApplicationProfileDetails.ToList();
                return JsonConvert.SerializeObject(ColumnDetails);
                //AppProfileDetail currentProfile = ColumnDetails.FirstOrDefault(x => x.IsSelected);
                //dynamic result = ActionExecutor.ExecuteCommand("setApplicationProfile", currentProfile.Id, libraryPath, nodeJSService);
                //NodeService nodeService = new NodeService("setApplicationProfile", nodeJSService, libraryPath,JsonConvert.SerializeObject(currentProfile));
                //var result = nodeService.DoExecute();
            }
            catch (Exception ex)
            {
                log.Error(ex,"getApplicationProfile");
                return String.Empty;
            }
        }

        public static string AddApplicationProfile(string input)
        {
            try
            {
                string configFilePath = Path.Combine(Path.GetFullPath(ConfigFilePath), "ProfileSettings.json");
                string jsonString = JSONHelper.ReadDataFromJSON(configFilePath);
                ProfileSettings config = JsonConvert.DeserializeObject<ProfileSettings>(jsonString);
                List<AppProfileDetail> ColumnDetails = config.ApplicationProfileDetails.ToList();
                var inputData = JsonConvert.DeserializeObject<dynamic>(input);
                AppProfileDetail currentProfile = JsonConvert.DeserializeObject<AppProfileDetail>(JsonConvert.SerializeObject(inputData.Profiles));
                ColumnDetails.Add(currentProfile);
                config.ApplicationProfileDetails = ColumnDetails;
                JSONHelper.WriteDataInJSON(configFilePath, JsonConvert.SerializeObject(config));
            }
            catch (Exception ex)
            {
                log.Error(ex, "AddApplicationProfile");
            }
            return input;
        }

        public static AppProfileDetail SetApplicationProfile(string input)
        {
            try
            {
                string configFilePath = Path.Combine(Path.GetFullPath(ConfigFilePath), "ProfileSettings.json");
                string jsonString = JSONHelper.ReadDataFromJSON(configFilePath);
                ProfileSettings config = JsonConvert.DeserializeObject<ProfileSettings>(jsonString);
                var inputData = JsonConvert.DeserializeObject<dynamic>(input);
                config.ApplicationProfileDetails = JsonConvert.DeserializeObject<List<AppProfileDetail>>(JsonConvert.SerializeObject(inputData.Profiles));
                AppProfileDetail currentProfile = config.ApplicationProfileDetails.FirstOrDefault(pf => pf.IsSelected);
                JSONHelper.WriteDataInJSON(configFilePath, JsonConvert.SerializeObject(config));
                log.Error($"SelectedProfile-{currentProfile.Name}");
                return currentProfile;
            }
            catch (Exception ex)
            {
                log.Error(ex, "setApplicationProfile");
                throw;
            }
        }

        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public static async Task<dynamic> GetVivaToken(string input)
        {
            dynamic resultInfo;
            try
            {
                InputInfo inputData = JsonConvert.DeserializeObject<InputInfo>(input);

                if (inputData.key == "vivaEngageGraphToken")
                {
                    string tenantId = inputData.tenantId;
                    string clientId = inputData.clientId;
                    string clientSecret = "ISH8Q~BcWPt-RVJ1tyvpn64R5hydmW6.qch1Sddz";
                    string scope = "https://graph.microsoft.com/.default";
                    string url = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";

                    var body = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("client_id", clientId),
                        new KeyValuePair<string, string>("scope", scope),
                        new KeyValuePair<string, string>("client_secret", clientSecret),
                        new KeyValuePair<string, string>("grant_type", "client_credentials")
                    });

                    var stopwatch = Stopwatch.StartNew();
                    var response = await httpClient.PostAsync(url, body);
                    stopwatch.Stop();

                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Response Time: {stopwatch.ElapsedMilliseconds} ms");

                    resultInfo = new
                    {
                        Status = "Completed",
                        Message = "Success",
                        Results = json
                    };

                    return resultInfo;
                }
                else
                {
                    resultInfo = new
                    {
                        Status = "Failed",
                        Message = "Invalid key value.",
                    };
                }
            }
            catch (Exception ex)
            {
                resultInfo = new
                {
                    ProgressMsg = "Generate Failed",
                    Status = "Failed",
                    Message = ex.Message
                };
            }

            return resultInfo;
        }
    }
}
