using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using System.Data;
using Newtonsoft.Json;
using System.IO;
using System.Linq;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;
using Serilog;

namespace ReportSummary
{
    public class Report_DBManager
    {
        private static readonly ILogger log = Serilog.Log.ForContext<Report_DBManager>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(TeamsSummary));
        public static string currentPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        //   public static string currentPath = "C:\\Users\\jijiadmin\\source\\Workspaces\\Migration Manager\\JiJiCoreSvc";
        public static string configPath = ((currentPath.Contains("JiJiCoreSvc")) ? (currentPath.Split("JiJiCoreSvc")[0] + "JiJiCoreSvc-branch-V5450\\ReportSummary\\Config.json") : currentPath + "\\ReportSummary\\Config.json");
        //public static string configPath = ".\\Config.json";

        public static SQLiteConnection GetDBConnection(string dbPath)
        {
            SQLiteConnection conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;BusyTimeout=3000;");
            return conn;
        }


        public static void RunQuery(string query, string dbPath = null)
        {
            using (var conn = GetDBConnection(dbPath))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        public static DataTable GetDataFromTable(string query, string dbPath = null)
        {
            DataTable dataTable = new DataTable();
            using (var conn = GetDBConnection(dbPath))
            {
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                adapter.Fill(dataTable);
                return dataTable;

            }
        }
        public static void CreateDatabaseAndTable(string DBPath)
        {
            //log.Info("Db Path " + DBPath);
            if (!System.IO.File.Exists(DBPath))
            {
                SQLiteConnection.CreateFile(DBPath);
            }
            // CreateTables(tableName, DBPath, dbName);
            // return "Db added";
        }
        public static void CreateTables(string tableName, string dbPath = null)
        {
            Console.WriteLine("Create Table " + tableName);
            ConfigDetails config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
            List<ColumnSettings> ColumnDetails = new List<ColumnSettings>();
            if (tableName == "OneDriveSummary")
            {
                ColumnDetails = config.OneDriveSummaryColumns.ToList();
            }
            else if (tableName == "PrivateChatSummary")
            {
                ColumnDetails = config.PrivateChatSummaryColumns.ToList();
            }
            else if (tableName == "PrivateChatDetailedSummary")
            {
                ColumnDetails = config.PrivateChatDetailedSummaryColumns.ToList();
            }
            else if (tableName == "AllVMsPrivateChatDetailedSummary")
            {
                ColumnDetails = config.AllVMsPrivateChatDetailedSummaryColumns.ToList();
            }
            else if (tableName == "TeamsSummary")
            {
                ColumnDetails = config.TeamsSummaryColumns.ToList();
            }
            else if (tableName == "TeamsDetailedSummary")
            {
                ColumnDetails = config.TeamsDetailedSummaryColumns.ToList();
            }
            else if (tableName == "PlannerSummary")
            {
                ColumnDetails = config.PlannerSummaryColumns.ToList();
            } else if (tableName == "YammerSummary")
            {
                ColumnDetails = config.YammerSummaryColumns.ToList();
            }
            else if (tableName == "SharePointSiteSummary")
            {
                ColumnDetails = config.SharePointSiteSummaryColumns.ToList();
            }
            else if (tableName == "SharePointSiteDetailedSummary")
            {
                ColumnDetails = config.SharePointSiteDetailedSummaryColumns.ToList();
            }
            else if (tableName == "AllVMsTeamDetailedSummary")
            {
                ColumnDetails = config.AllVMsTeamDetailedSummaryColumns.ToList();
            }
            else if (tableName == "AllVMsSiteDetailedSummary")
            {
                ColumnDetails = config.AllVMsSiteDetailedSummaryColumns.ToList();
            }
            else if (tableName == "MigratedChatsDetailsSummaryV1")
            {
                ColumnDetails = config.MigratedChatsDetailsSummaryV1Columns.ToList();
            }
            else if (tableName == "MigratedUserChatsSummary")
            {
                ColumnDetails = config.MigratedUserChatsSummaryColumns.ToList();
            }
            string schema = string.Join(",", ColumnDetails.Select(w => String.Concat(w.ColumnName, " ", w.ColumnType)));
            string query = "CREATE TABLE IF NOT EXISTS [" + tableName + "] (" + schema + ")";
            RunQuery(query, dbPath);
        }

        public static async Task AddDataInTable(string tableName, dynamic RowValues, string dbPath = null)
        {
            string query = String.Empty;
            try
            {
                ConfigDetails config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
                List<ColumnSettings> ColumnDetails = new List<ColumnSettings>();
                var data1 = JObject.FromObject(config);
                var data2 = data1[tableName + "Columns"].ToString();
                List<ColumnSettings> columns = JsonConvert.DeserializeObject<List<ColumnSettings>>(data2);
                List<dynamic> colArray = new List<dynamic>();
                List<dynamic> valueArray = new List<dynamic>();
                foreach (ColumnSettings col in columns)
                {
                    if (col.ColumnName != "ActionTime")
                    {
                        var val = col.ColumnName != "Details" ? (RowValues.GetType().GetProperty(col.ColumnName) != null ? RowValues.GetType().GetProperty(col.ColumnName).GetValue(RowValues) : null) : JsonConvert.SerializeObject(RowValues);
                        if (val != null)
                        {
                            colArray.Add(col.ColumnName);
                            val = await GetValue(val);
                            valueArray.Add(val);
                        }
                    }
                }
                string column = string.Join(",", colArray);
                string value = string.Join(",", valueArray);
                query = "INSERT INTO " + tableName + "(" + column + ") VALUES(" + value + ")";
                RunQuery(query, dbPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in add sp data in table {tableName}" + ex);
                // throw ex;
            }
        }
        public static async Task UpdateDataInTable(string tableName, dynamic data, string DbPath = null)
        {
            try
            {
                log.Information("Update SP data in table");
                //Indexed Columns
                var config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
                List<ColumnSettings> Columns = new List<ColumnSettings>();
                var data1 = JObject.FromObject(config);
                var data2 = data1[tableName + "Columns"].ToString();
                var data3 = data1[tableName + "IndexedColumns"].ToString();
                List<ColumnSettings> columns = JsonConvert.DeserializeObject<List<ColumnSettings>>(data2);
                List<ColumnSettings> indexedColumns = JsonConvert.DeserializeObject<List<ColumnSettings>>(data3);
                List<dynamic> colArray = new List<dynamic>();
                List<dynamic> payloadArray = new List<dynamic>();
                foreach (ColumnSettings col in columns)
                {
                    if (col.ColumnName != "ActionTime")
                    {
                        var val = col.ColumnName != "Details" ? data.GetType().GetProperty(col.ColumnName).GetValue(data) : JsonConvert.SerializeObject(data);
                        if (val != null)
                        {
                            val = await GetValue(val);
                            payloadArray.Add(col.ColumnName + "= " + val);

                            //if ((col.ColumnName == "SourceUserId" && tableName != "SharePoint_GroupUsersResult") || col.ColumnName == "SourceItemId")
                            //    payloadArray.Add(col.ColumnName + "= " + val);
                            //else
                            //    payloadArray.Add(col.ColumnName + "= '" + val + "'");
                        }
                    }
                }
                string payload = string.Join(",", payloadArray);
                foreach (ColumnSettings col in indexedColumns)
                {
                    if (col.ColumnName != "ActionTime")
                    {
                        var val = col.ColumnName != "Details" ? data.GetType().GetProperty(col.ColumnName).GetValue(data) : JsonConvert.SerializeObject(data);
                        if (val != null)
                        {
                            val = await GetValue(val);
                            colArray.Add(col.ColumnName + "= " + val);
                            //if ((col.ColumnName == "SourceUserId" && tableName != "SharePoint_GroupUsersResult") || col.ColumnName == "SourceItemId")
                            //    colArray.Add(col.ColumnName + "= " + val);
                            //else
                            //    colArray.Add(col.ColumnName + "= '" + val + "'");
                        }
                    }
                }
                string indexedValue = string.Join(" AND ", colArray);
                //string indexedValue = string.Join(" AND ", indexedColumns.Select(w => String.Concat(w.ColumnName, " = '", data.GetType().GetProperty(w.ColumnName).GetValue(data),"'")));
                string query = "UPDATE " + tableName + " SET " + payload + " WHERE " + indexedValue;
                RunQuery(query, DbPath);
                log.Information("Data updated in table");
            }
            catch (Exception ex)
            {
                log.Error(ex,$"Error in update data in table  {tableName}");
                throw ex;
            }
        }

        public static async Task<dynamic> GetValue(dynamic value)
        {
            try
            {
                var type = value.GetType();
                if (type != null && type.Name == "String")
                {
                    value = value.Replace("'", "''");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetValue", ex);
            }
            value = "'" + value + "'";
            return value;
        }
        public static async Task<String> GetSPDataFromTable(string reqQuery, string tableName, string dbPath, string selColumns = null, List<string> extraColumns = null)
        {
            DataTable SpmigrationTable = new DataTable();
            List<dynamic> JobDetail = new List<dynamic>();
            //check table
            var table = await checkTableExist(tableName, dbPath);
            if (table == null || table.Count == 0)
            {
                return JsonConvert.SerializeObject(JobDetail);
            }

            string query = "SELECT * FROM " + tableName;
            if (!string.IsNullOrEmpty(reqQuery) && string.IsNullOrEmpty(selColumns))
                query = "SELECT * FROM '" + tableName + "' WHERE " + reqQuery;
            else if (!string.IsNullOrEmpty(reqQuery) && !string.IsNullOrEmpty(selColumns))
                query = "SELECT " + selColumns + " FROM '" + tableName + "' WHERE " + reqQuery;
            else if(!string.IsNullOrEmpty(selColumns))
                query = "SELECT " + selColumns + " FROM " + tableName;
            try
            {
                using (var conn = GetDBConnection(dbPath))
                {
                    var adapter = new SQLiteDataAdapter(query, conn);
                    adapter.Fill(SpmigrationTable);
                    int Count = 0;
                    foreach (DataRow dr in SpmigrationTable.Rows)
                    {
                        var detail = dr["Details"].ToString();
                        if (extraColumns != null)
                        {
                            foreach (string extraColum in extraColumns)
                            {
                                string extracolValue = dr[extraColum].ToString();
                                if (!string.IsNullOrEmpty(extracolValue))
                                {
                                    dynamic detailObj = JsonConvert.DeserializeObject <dynamic>(detail);
                                    detailObj[extraColum] = extracolValue;
                                    detail = JsonConvert.SerializeObject(detailObj);
                                }
                            }
                        }
                        JobDetail.Add(JsonConvert.DeserializeObject(detail));
                        
                        Count++;
                    }
                      
                    return JsonConvert.SerializeObject(JobDetail);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex,"Error in Get SP data ");
                throw ex;
            }
        }

        public static async Task<String> GetDataFromSQLQuery(string query, string dbPath,string tableName = null)
        {
            DataTable SpmigrationTable = new DataTable();
            List<dynamic> JobDetail = new List<dynamic>();
            //string query = "SELECT * FROM " + tableName;
            //if (!string.IsNullOrEmpty(reqQuery))
            //    query = "SELECT * FROM " + tableName + " WHERE " + reqQuery;
            if(!string.IsNullOrEmpty(tableName))
            {
                var table = await checkTableExist(tableName, dbPath);
                if(table == null || table.Count == 0)
                {
                    return null;
                    //return JsonConvert.SerializeObject(JobDetail);
                }
            }
            try
            {
                using (var conn = GetDBConnection(dbPath))
                {
                    var adapter = new SQLiteDataAdapter(query, conn);
                    adapter.Fill(SpmigrationTable);
                    foreach (DataRow dr in SpmigrationTable.Rows)
                    {
                        if (dr["COUNT(*)"] != null)
                        {
                            Count detail = new Count();
                            detail.COUNT = (long)dr["COUNT(*)"];
                            JobDetail.Add(detail);
                        }
                        else
                        {
                            var detail = dr["Details"].ToString();
                            JobDetail.Add(JsonConvert.DeserializeObject(detail));
                        }
                    }
                    return JsonConvert.SerializeObject(JobDetail);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex,"Error in Get SP data using query");
                throw ex;
            }
        }

        public async Task<List<dynamic>> GetDataFromTableByIndexedColumn(string tableName, dynamic data, string dbPath)
        {
            DataTable SpmigrationTable = new DataTable();
            List<dynamic> JobDetail = new List<dynamic>();
            try
            {
                //GetIndexed Columns
                var config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
                List<ColumnSettings> Columns = new List<ColumnSettings>();
                var data1 = JObject.FromObject(config);
                var data3 = data1[tableName + "IndexedColumns"].ToString();
                List<dynamic> colArray = new List<dynamic>();
                List<ColumnSettings> indexedColumns = JsonConvert.DeserializeObject<List<ColumnSettings>>(data3);
                foreach (ColumnSettings col in indexedColumns)
                {
                    if (col.ColumnName != "ActionTime")
                    {
                        var val = col.ColumnName != "Details" ? data.GetType().GetProperty(col.ColumnName).GetValue(data) : JsonConvert.SerializeObject(data);
                        if (val != null)
                        {
                            val = await GetValue(val);
                            colArray.Add(col.ColumnName + "= " + val);
                        }
                    }
                }
                string indexedValue = string.Join(" AND ", colArray);
                //string indexedValue = string.Join(" AND ", indexedColumns.Select(w => String.Concat(w.ColumnName, " = '", data.GetType().GetProperty(w.ColumnName).GetValue(data), "'")));
                string query = "SELECT * FROM " + tableName + " WHERE " + indexedValue;

                using (var conn = GetDBConnection(dbPath))
                {
                    var adapter = new SQLiteDataAdapter(query, conn);
                    adapter.Fill(SpmigrationTable);
                    foreach (DataRow dr in SpmigrationTable.Rows)
                    {
                        var detail = dr["Details"].ToString();
                        JobDetail.Add(JsonConvert.DeserializeObject(detail));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex,"GetSPDataFromTableByIndexedColumn");
            }
            return JobDetail;
        }
        public static async Task<string> GetDataFromGeneralDB(string key, string tableName, string dbPath)
        {
            try
            {
                //log.Info("Get token information ");
                string query = "SELECT * FROM " + tableName + " WHERE key_Setting= '" + key + "'";
                DataTable SpmigrationTable = new DataTable();
                List<string> tokenInfo = new List<string>();
                using (var conn = GetDBConnection(dbPath))
                {
                    var adapter = new SQLiteDataAdapter(query, conn);
                    adapter.Fill(SpmigrationTable);
                    foreach (DataRow dr in SpmigrationTable.Rows)
                    {
                        tokenInfo.Add(dr[1].ToString());
                    }
                    //log.Info("Got token details");
                }
                if (tokenInfo.Count == 0)
                {
                    //log.Info("value not found");
                    return null;
                }
                //log.Info("Got migration info ");
                return tokenInfo[0];
            }
            catch (Exception ex)
            {
                log.Error(ex,"GetDataFromGeneralDB");
                throw;
            }
        }
        public static async Task UpdateDataInTable(string columnName, string columnValue, dynamic data, string tableName, string DbPath = null)
        {
            try
            {
                //log.Info("Update data in table");
                List<string> payloadArray = new List<string>();
                var keys = data.GetType().GetProperties();
                foreach (PropertyInfo property in keys)
                {
                    var val = data.GetType().GetProperty(property.Name).GetValue(data);
                    payloadArray.Add(property.Name + "= '" + val + "'");
                }
                string payload = string.Join(",", payloadArray);
                string query = "UPDATE " + tableName + " SET " + payload + " WHERE " + columnName + "= '" + columnValue + "'";
                RunQuery(query, DbPath);
                //log.Info("Data updated in table");
            }
            catch (Exception ex)
            {
                //log.Error("Error in update data in table " + ex);
                throw ex;
            }
        }
        public static async Task AddRecordsUsingTransaction(string tableName, dynamic RowValues, string dbPath = null)
        {
            SQLiteConnection sqConnection = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;BusyTimeout=3000;");
            sqConnection.Open();
            string query = String.Empty;
            SQLiteCommand sqCommand = new SQLiteCommand();
            sqCommand.Connection = sqConnection;
            SQLiteTransaction myTrans;
            myTrans = sqConnection.BeginTransaction();
            sqCommand.Transaction = myTrans;
            try
            {
                foreach (var values in RowValues)
                {
                    var config = JsonConvert.DeserializeObject<ConfigDetails>(System.IO.File.ReadAllText(Path.GetFullPath(configPath)));
                    List<ColumnSettings> Columns = new List<ColumnSettings>();
                    var data1 = JObject.FromObject(config);
                    var data2 = data1[tableName + "Columns"].ToString();
                    List<ColumnSettings> columns = JsonConvert.DeserializeObject<List<ColumnSettings>>(data2);
                    List<dynamic> colArray = new List<dynamic>();
                    List<dynamic> valueArray = new List<dynamic>();
                    foreach (ColumnSettings col in columns)
                    {
                        if (col.ColumnName != "ActionTime")
                        {
                            var val = col.ColumnName != "Details" ? values.GetType().GetProperty(col.ColumnName).GetValue(values) : JsonConvert.SerializeObject(values);
                            if (val != null)
                            {
                                colArray.Add(col.ColumnName);
                                val = await GetValue(val);
                                valueArray.Add(val);
                            }
                        }
                    }
                    string column = string.Join(",", colArray);
                    string value = string.Join(",", valueArray);
                    query = "INSERT INTO " + tableName + "(" + column + ") VALUES(" + value + ")";
                    using (var cmd = new SQLiteCommand(query, sqConnection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                myTrans.Commit();
            }
            catch (Exception ex)
            {
                //log.Error($"Error in add sp data in table {tableName}" + ex);
                throw ex;
            }
            sqConnection.Close();
        }
        public async static Task<bool> RemoveAllDataFromDB(string tableName, string dbPath)
        {
            try
            {
                //log.Error($"Remove data from DB {tableName}");
                string query = "DELETE FROM " + tableName;
                RunQuery(query, dbPath);
                //log.Error($"Data removed from DB {tableName}");
            }
            catch (Exception ex)
            {
                log.Error(ex,$"Error in Remove data from DB {tableName}");
            }
            return true;
        }

        public async static Task<List<string>> checkTableExist(string tableName,string dbPath)
        {
            List<string> JobDetail = new List<string>();
            try
            {
                DataTable SpmigrationTable = new DataTable();
                string query = $"SELECT name FROM sqlite_master WHERE type = 'table' AND name = '{tableName}'";
                using (var conn = GetDBConnection(dbPath))
                {
                    var adapter = new SQLiteDataAdapter(query, conn);
                    adapter.Fill(SpmigrationTable);
                    foreach (DataRow dr in SpmigrationTable.Rows)
                    {
                        //var detail = dr["Details"].ToString();
                        JobDetail.Add(dr[0].ToString());
                    }
                }
            } catch(Exception ex)
            {
                log.Error(ex,"checkTableExist");
            }
            return JobDetail;
        }

    }

}
