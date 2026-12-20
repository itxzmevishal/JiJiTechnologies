using Common.Modals;
using Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation.Runspaces;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SharepointMigration;
using System.IO;
using Serilog;

namespace ReportSummary
{
    public class TokenValidation
    {
        private static readonly ILogger log = Serilog.Log.ForContext<TokenValidation>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(TokenValidation));
        public static string sourceSPToken = "migrationSrcTenant_sharePoint_token";
        public static string targetSPToken = "migrationTrgtTenant_sharePoint_token";
        public static SharePointTokenDetail SPTokenInfo = new SharePointTokenDetail();
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        public static string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static string sqlDbPath = string.Empty;

        public static async Task connectPnpOnline(string siteUrl, string tokenKey, PsRunSpace psRunSpace, string type = "site")
        {
            try
            {
                string accessToken = await tokenValidation(tokenKey, type);
                if (accessToken != null)
                    psRunSpace.ExecuteCommand("Connect-PnPOnline", new CommandParameter("Url", siteUrl), new CommandParameter("AccessToken", accessToken));
            }
            catch (Exception ex)
            {
                log.Error(ex,"connectPnpOnline");
            }

        }
        public static async Task<string> tokenValidation(string tokenKey, string type, Boolean isRefreshoken = false)
        {
            try
            {
                string clientId = "d5f29bf3-d37c-4dc9-9aaa-d37ec40450a8";
                TokenDetail1 tokenInfo = tokenKey == "migrationSrcTenant_sharePoint_token" ? SPTokenInfo.migrationSrcTenant_sharePoint_token : SPTokenInfo.migrationTrgtTenant_sharePoint_token;
                if (tokenInfo == null)
                {
                    string token = DBManager.GetDataFromGeneralDB(tokenKey, "General_Settings", sqlDbPath);
                    tokenInfo = JsonConvert.DeserializeObject<TokenDetail1>(token);
                    tokenInfo.token = await EncryptDecrypt.DecryptSPToken(tokenInfo.token);
                    tokenInfo.adminToken = await EncryptDecrypt.DecryptSPToken(tokenInfo.adminToken);
                    tokenInfo.graphToken = await EncryptDecrypt.DecryptSPToken(tokenInfo.graphToken);
                    tokenInfo.refreshToken = await EncryptDecrypt.DecryptSPToken(tokenInfo.refreshToken);
                }
                string accesToken = type == "admin" ? tokenInfo.adminToken : (type == "graph" ? tokenInfo.graphToken : tokenInfo.token);
                DateTime tokenValid = type == "admin" ? DateTime.Parse(tokenInfo.adminTokenValidTo).ToUniversalTime() : (type == "graph" ? DateTime.Parse(tokenInfo.graphTokenValidTo).ToUniversalTime() : DateTime.Parse(tokenInfo.ValidTo).ToUniversalTime());
                DateTime currentTime = DateTime.UtcNow;
                DateTime x5MinsLater = currentTime.AddMinutes(5);
                if (tokenValid <= x5MinsLater || isRefreshoken)
                {
                    string settings = await Report_DBManager.GetDataFromGeneralDB("customAzureAppSettings", "General_Settings", sqlDbPath);
                    if (!string.IsNullOrEmpty(settings))
                    {
                        dynamic azureAppSettings = JsonConvert.DeserializeObject<AzureTokenInfo>(settings);
                        if (tokenKey == "migrationSrcTenant_sharePoint_token")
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
                    string scope = tokenKey == "migrationSrcTenant_sharePoint_token" ? "openid+offline_access+profile+*/AllSites.FullControl+User.Read.All+TermStore.Read.All+Group.Read.All" : "openid+offline_access+profile+*/AllSites.FullControl+User.ReadWrite.All+TermStore.ReadWrite.All+Group.ReadWrite.All";
                    //string clientId = "31359c7f-bd7e-475c-86db-fdb8c937548e";
                    //string scope = "openid+offline_access+profile+*/.default";
                    log.Information("SetAuthorizationToken - refresh token function initiated...");
                    scope = type == "admin" ? scope.Replace("*", tokenInfo.SharePointAdminUrl) : (type == "graph" ? scope.Replace("*", "https://graph.microsoft.com") : scope.Replace("*", tokenInfo.tenantUrl));
                    AuthResult refreshToken = new AuthResult();
                    lock (refreshToken)
                    {
                        refreshToken = AcquireTokenWithRefreshTokenV2Async(tokenInfo.refreshToken, clientId, scope).Result;
                    }
                    if (refreshToken != null)
                    {
                        accesToken = refreshToken.access_token;
                        var jwtToken = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(refreshToken.access_token);
                        if (type == "admin")
                        {
                            tokenInfo.adminTokenValidTo = string.Format("{0:yyyy-MM-ddTHH:mm:ss.FFFZ}", jwtToken.ValidTo);
                            //tokenInfo.refreshToken = refreshToken.refresh_token;
                            tokenInfo.adminToken = refreshToken.access_token;
                        }
                        else if (type == "graph")
                        {
                            tokenInfo.graphTokenValidTo = string.Format("{0:yyyy-MM-ddTHH:mm:ss.FFFZ}", jwtToken.ValidTo);
                            tokenInfo.graphToken = refreshToken.access_token;
                        }
                        else
                        {
                            tokenInfo.ValidTo = string.Format("{0:yyyy-MM-ddTHH:mm:ss.FFFZ}", jwtToken.ValidTo);
                            tokenInfo.refreshToken = refreshToken.refresh_token;
                            tokenInfo.token = refreshToken.access_token;
                        }
                        await updatedEncryptedTokenInfo(JsonConvert.DeserializeObject<TokenDetail1>(JsonConvert.SerializeObject(tokenInfo)));
                    }
                }
                if (tokenKey == "migrationSrcTenant_sharePoint_token")
                    SPTokenInfo.migrationSrcTenant_sharePoint_token = tokenInfo;
                else
                    SPTokenInfo.migrationTrgtTenant_sharePoint_token = tokenInfo;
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
            log.Information("AcquireTokenWithRefreshTokenV2Async function initiated...");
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
                        log.Information(String.Format("AcquireTokenWithRefreshTokenV2Async - token", result));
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
                log.Error(e,"AcquireTokenWithRefreshTokenV2Async");
                throw e;
            }
        }
        public static async Task updatedEncryptedTokenInfo(TokenDetail1 tokenInfo)
        {
            tokenInfo.token = await EncryptDecrypt.EncryptSPToken(tokenInfo.token);
            tokenInfo.adminToken = await EncryptDecrypt.EncryptSPToken(tokenInfo.adminToken);
            tokenInfo.graphToken = await EncryptDecrypt.EncryptSPToken(tokenInfo.graphToken);
            tokenInfo.refreshToken = await EncryptDecrypt.EncryptSPToken(tokenInfo.refreshToken);
            GraphTokenDetail graphTokenDetail = new GraphTokenDetail
            {
                key_Setting = tokenInfo.key_Setting,
                Value = JsonConvert.SerializeObject(tokenInfo)
            };

            await DBManagerV2.UpdateDataInTable("key_Setting", tokenInfo.key_Setting, graphTokenDetail, "General_Settings", sqlDbPath);
        }
        public static string GetTenantId(string tokenKey)
        {
            string tenantId = string.Empty;
            try
            {
                string token = SQLDBManager.GetDataFromGeneralDB(tokenKey, "General_Settings", curPath+CommonDBPath);
                TokenInfo tokenInfo = JsonConvert.DeserializeObject<TokenInfo>(token);
                return tokenInfo.tenantId;
            }
            catch (Exception ex)
            {
                log.Error(ex,$"GetTenantId - {tokenKey}");
            }
            return tenantId;
        }
    }
}
