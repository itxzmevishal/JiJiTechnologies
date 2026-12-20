using Common;
using Newtonsoft.Json;
using System;
using System.IO;
using System.IO.Compression;
using Serilog;

namespace JiJiCoreSvc.AppLib
{
    public class LogService
    {
        private static string GeneralPath = "Temp\\JiJiTechnologies";
        private static readonly ILogger log = Serilog.Log.ForContext<LogService>();
        //private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static ExportResultInfo ExportLogFiles(string input)
        {
            ExportResultInfo exportResultInfo = new ExportResultInfo();
            try
            {
                TaskInfo taskInfo = JsonConvert.DeserializeObject<TaskInfo>(input);
                string winPath = ResolveLogRootPath();
                //string winPath = Path.Combine(Environment.GetEnvironmentVariable("windir"),GeneralPath);
                long date = long.Parse(DateTime.UtcNow.ToString("yyyyMMddHHmmss"));
                string targetDirPath = Path.Combine(winPath,$"ExportData\\MigrationManager_{taskInfo.TaskType}Logs_{date}");
                DeleteExistingDirectory(Path.Combine(winPath, "ExportData"),$"MigrationManager_{taskInfo.TaskType}Logs_");
                if (!Directory.Exists(targetDirPath))
                {
                    Directory.CreateDirectory(targetDirPath);
                }
                foreach (String id in taskInfo.TaskId)
                {
                    try
                    {
                        string targetDirTaskPath = !string.IsNullOrEmpty(taskInfo.ProfileId) ? Path.Combine(winPath, $"ExportData\\MigrationManager_{taskInfo.TaskType}Logs_{date}\\{taskInfo.ProfileId}_{id}") : Path.Combine(winPath, $"ExportData\\MigrationManager_{taskInfo.TaskType}Logs_{date}\\{id}");
                        if (!Directory.Exists(targetDirTaskPath))
                        {
                            Directory.CreateDirectory(targetDirTaskPath);
                        }
                        string logFilePath = taskInfo.TaskType == "Teams" ? $"TeamsMigration\\{id}" : (taskInfo.TaskType == "SharePoint" ? $"SPOMigration\\{id}" : $"PrivateChatMigration\\{id}");
                        if (!string.IsNullOrEmpty(taskInfo.ProfileId))
                        {
                            logFilePath = $"{taskInfo.ProfileId}\\{logFilePath}";
                        }
                        string sourceDirTaskPath = Path.Combine(winPath, logFilePath);
                        foreach (string sourcefilePath in Directory.GetFiles(sourceDirTaskPath))
                        {
                            string file_name = Path.GetFileName(sourcefilePath);
                            string targetFilePath = $"{targetDirTaskPath}\\{file_name}";
                            if (!File.Exists(targetFilePath))
                            {
                                File.Copy(sourcefilePath, targetFilePath, true);
                            }
                        }
                    } catch(Exception in_ex)
                    {
                        log.Error(in_ex, "GetLogError");
                    } 
                }
                ZipFile.CreateFromDirectory(targetDirPath, $"{targetDirPath}.zip");
                Directory.Delete(targetDirPath,true);
                exportResultInfo.Status = "Success";
                exportResultInfo.TargetFilePath = $"{targetDirPath}.zip";
                return exportResultInfo;
            } catch(Exception ex)
            {
                log.Error(ex, "ExportLogFile");
                exportResultInfo.Status = "Failed";
            }
            return exportResultInfo;
        }
        private static string ResolveLogRootPath()
        {
            try
            {
                string settingsPath = "appSettings.json";

                if (!File.Exists(settingsPath))
                {
                    return Path.Combine( Environment.GetEnvironmentVariable("windir"),"Temp","JiJiTechnologies");
                }

                dynamic json = JsonConvert.DeserializeObject(File.ReadAllText(settingsPath));

                var logConfig = json?.CommonProps?.LogConfiguration;

                if (logConfig != null && logConfig.IsDefaultPath == false && !string.IsNullOrEmpty((string)logConfig.CustomizedPath))
                {
                    return Path.Combine((string)logConfig.CustomizedPath,"JiJiTechnologies");
                }
            }
            catch
            {
                log.Error("Customizedpathfailed");
            }

            return Path.Combine(
                Environment.GetEnvironmentVariable("windir"),
                "Temp",
                "JiJiTechnologies"
            );
        }

        public static void ExportTaskResult(string input)
        {
            ExportResultInfo exportResultInfo = new ExportResultInfo();
            try
            {
                TaskInfo taskInfo = JsonConvert.DeserializeObject<TaskInfo>(input);
                string winPath = ResolveLogRootPath();
                //string winPath = Path.Combine(Environment.GetEnvironmentVariable("windir"), GeneralPath);
                DeleteExistingDirectory(Path.Combine(winPath, "ExportData"), $"MigrationManager_{taskInfo.TaskType}Task_");
            }
            catch (Exception ex)
            {
                log.Error(ex, "ExportTaskResult");
            }
        }
        public static void DeleteExistingDirectory(string path,string fileName)
        {
            try
            {
                if(Directory.Exists(path))
                {
                    foreach (string sourcefilePath in Directory.GetFiles(path))
                    {
                        if(sourcefilePath.Contains(fileName))
                        {
                            File.Delete(sourcefilePath);
                        }
                    }
                    foreach (string sourcefolderPath in Directory.GetDirectories(path))
                    {
                        if (sourcefolderPath.Contains(fileName))
                        {
                            Directory.Delete(sourcefolderPath, true);
                        }
                    }
                }
            } catch(Exception ex)
            {
                log.Error(ex, "DeleteExistingDirectory");
            }
        }

    }
}
