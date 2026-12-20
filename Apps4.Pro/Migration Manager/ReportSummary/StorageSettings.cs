using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ReportSummary
{
    class StorageSettings
    {
        private static readonly ILogger log = Serilog.Log.ForContext<StorageSettings>();
        //private static readonly ILog log = LogManager.GetLogger(typeof(SharePointSummary));
        public static TokenInfo StorageGraphTokenInfo;
        public static TokenInfo StorageGraphSPTokenInfo;
        private static string curPath = Directory.GetCurrentDirectory().Split("MigrationManagerSummary")[0];
        //public const string CommonDBPath = "JiJiCoreSvc\\Apps4Pro_Migration_Manager_DB.db";
        public const string CommonDBPath = "\\Apps4Pro_Migration_Manager_DB.db";
        public static async void AddValuesToList(string siteURL, string listName, List<PrivateChatDetailedSummary> values, string tokenName)
        {
            try
            {
                string apiURL = siteURL + "/_api/$batch";
                List<BatchReqData> batchReqData = getBatchRequestsObj(siteURL, values, listName, "POST", new List<string> { "Accept", "Content-Type" }, new List<string> { "application/json;odata=verbose", "application/json;odata=verbose", });
                PostBatchRequests(apiURL, batchReqData, listName,tokenName);
            } catch(Exception error_addlistitems)
            {
                log.Error(error_addlistitems,"Add Values List");
            }
        }
        public static async void PostBatchRequests(string apiURL, List<BatchReqData> values, string listName, string tokenName)
        {
            try
            {
                for (int i=0; i<=values.Count; i+=50)
                {
                    try
                    {
                        List<BatchReqData> val = new List<BatchReqData>();
                        if (values.Count > (i+50))
                        {
                            val = values.GetRange(i, i + 50);
                        } else
                        {
                            val = values.GetRange(i, (values.Count - i));
                        }
                        BatchReturnData data = GetBatchData("POST", listName, val);
                        SPBatchRequest(apiURL, data.data, data.contentType, tokenName);
                    }
                    catch (Exception error_batch)
                    {
                        log.Error(error_batch,"Add Batch Items List");
                    }
                }
            }
            catch (Exception error_te)
            {
                log.Error(error_te,"Add Batch");
            }
        }
        public static BatchReturnData GetBatchData(string requestType, string listName, List<BatchReqData> batchValues)
        {
            string batchStr = "";
            string batch_id = Guid.NewGuid().ToString();
            string changeSet_id = Guid.NewGuid().ToString();
            if (requestType == "POST" || requestType == "MERGE")
            {
                // batchDet.push('--batch_' + batch_id);
                // batchDet.push('Content-Type: multipart/mixed; boundary="changeset_' + changeSet_id + '"');
                batchStr += $"--batch_{batch_id}\n Content-Type: multipart/mixed;boundary=\"changeset_{changeSet_id}\"\n";
            }
            foreach (BatchReqData batchValue in batchValues) {

                if (requestType == "POST" || requestType == "MERGE")
                {
                    // batchDet.push('');
                    // batchDet.push('--changeset_' + changeSet_id);
                    batchStr += $"\n--changeset_{ changeSet_id} \n";
                }
                else if (requestType == "GET")
                {
                    // batchDet.push('--batch_' + batch_id);
                    batchStr += $"--batch_{ batch_id}\n";
                }
                // batchDet.push('Content-Type: application/http');
                // batchDet.push('Content-Transfer-Encoding: binary');
                // batchDet.push('');
                batchStr += "Content-Type: application/http\nContent-Transfer-Encoding: binary\n";
                batchStr += "\n";
                // batchDet.push( batchValue.method + ' ' + batchValue.apiUrl + ' HTTP/1.1');
                batchStr += $"{ batchValue.method} {batchValue.apiUrl} HTTP/1.1\n";
                int count = 0;
                foreach (string key in batchValue.headerKeys) {
                    if (key != null)
                    {
                        // batchDet.push(key + ':' + batchValue.headers[key]);
                        batchStr += $"{ key}:{ batchValue.headerValues[count]}\n";
                    }
                    count++;
                }
                // batchDet.push('');
                batchStr += "\n";
                if (requestType == "POST" || requestType == "MERGE")
                {
                    PrivateChatDetailedSummary data = batchValue.data;
                    //data.__metadata = new MetaData();
                    //data.__metadata.type = "SP.Data." + listName + "ListItem";
                    // batchDet.push(JSON.stringify(data));
                    batchStr += $"{JsonConvert.SerializeObject(data)}\n";
                }
            }
            if (requestType == "POST" || requestType == "MERGE")
            {
                // batchDet.push('');
                // batchDet.push('--changeset_' + changeSet_id + '--');
                // batchDet.push('');
                batchStr += $"\n--changeset_{changeSet_id}--\n";
            }
            // batchDet.push('--batch_' + batch_id + '--');
            batchStr += $"\n--batch_{batch_id}--";
            // const retVal = batchDet.join('\r\n')
            // --changeset_b90ff4c8-8074-40cd-897c-d76b770568bb--
            // --batch_178ca00c-c570-4411-bf60-c55a7e81d96b--
            BatchReturnData returnData = new BatchReturnData();
            returnData.data = batchStr;
            returnData.contentType = $"multipart/mixed; boundary='batch_" + batch_id + "'";
            return returnData;
        }
        public static async void SPBatchRequest(string apiUrl, string data, string contentTypeHeader, string tokenName)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    string token = await GetAccessTokenByTokenName(tokenName);

                    //var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
                    //request.Content = new StringContent(data, Encoding.UTF8, "application/x-www-form-urlencoded");
                    //request.Content.Headers.ContentType = new MediaTypeHeaderValue("multipart/mixed");

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json;odata=verbose");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", contentTypeHeader);
                    //httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Length", data.Length.ToString());
                    //httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                    //var response1 = await httpClient.SendAsync(request);
                    //if (response1.IsSuccessStatusCode)
                    //{ 
                    //}
                    HttpContent payload = new StringContent(data);
                    var response = httpClient.PostAsync(apiUrl, payload).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        //dynamic d = JsonConvert.DeserializeObject(content, new JsonSerializerSettings
                        //{
                        //    MissingMemberHandling = MissingMemberHandling.Ignore,
                        //    NullValueHandling = NullValueHandling.Ignore
                        //});
                        //dynamic result = d.value.ToObject<dynamic>();

                    }
                    else
                    {
                        throw new Exception(response.ReasonPhrase);
                    }
                }
                

            }
            catch (Exception errorbatchreq)
            {

            }
        }
        
        public static List<BatchReqData> getBatchRequestsObj(string siteURL, List<PrivateChatDetailedSummary> values, string listName, string method, List<string> headersKeys, List<string> headersValues)
        {
            List<BatchReqData> batchRequests = new List<BatchReqData>();
            try
            {
                string apiUrl = siteURL + "/_api/web/lists/getbytitle('" + listName + "')/items";
                string _method = method;
                foreach (PrivateChatDetailedSummary value in values) {
                    try
                    {
                        BatchReqData batchReqData = new BatchReqData();
                        PrivateChatDetailedSummary _value = value;
                    //    if (method === 'GET')
                    //    {
                    //        apiUrl = this.getAPIURLByIndexColumns(listName, value)
                    //}
                    //    else if (method === 'MERGE')
                    //    {
                    //        apiUrl = this.siteUrl + '/_api/web/lists/getbytitle(\'' + listName + '\')/items(' + value.item.Id + ')'
                    //      _value = value.data;
                    //        // _method = 'POST'
                    //    }
                        batchReqData.apiUrl = apiUrl;
                        batchReqData.method = method;
                        batchReqData.data = _value;
                        batchReqData.headerKeys = headersKeys;
                        batchReqData.headerValues = headersValues;
                        batchRequests.Add(batchReqData);
                }
                    catch (Exception error_val)
                    {
                        //Logger.LogError('getapifor', error_val);
                    }
                }
            }
            catch (Exception error_getbatcReob)
            {
                //Logger.LogError('getBatchRequestsObj', error_getbatcReob)
            }
            return batchRequests;
        }

        public static async Task<string> GetSPListItemsPageByPage(string apiURL, string tokenName)
        {
            List<dynamic> retVal = new List<dynamic>();
            try
            {
                bool toContinue = true;
                while (toContinue)
                {
                    using (var httpClient = new HttpClient())
                    {
                        //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                        string token = await GetAccessTokenByTokenName(tokenName);
                        httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                        var response = httpClient.GetAsync(apiURL).Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var content = response.Content.ReadAsStringAsync().Result;
                            dynamic d = JsonConvert.DeserializeObject(content, new JsonSerializerSettings
                            {
                                MissingMemberHandling = MissingMemberHandling.Ignore,
                                NullValueHandling = NullValueHandling.Ignore
                            });
                            dynamic result = d.value.ToObject<dynamic>();
                            retVal.AddRange(result);
                            apiURL = d["odata.nextLink"];
                            if (d["odata.nextLink"] == null || d["odata.nextLink"] == "")
                            {
                                toContinue = false;
                            }

                        }
                        else
                        {
                            toContinue = false;
                            throw new Exception(response.ReasonPhrase);
                        }
                    }
                }

            } catch(Exception error_splist)
            {
                log.Error(error_splist,"Get ListItems");
                throw error_splist;
            }
            return JsonConvert.SerializeObject(retVal);
        }
        public static async Task<string> GetSPListItems(string apiURL, string tokenName, bool isCollection = true)
        {
            //List<dynamic> retVal = new List<dynamic>();
            try
            {
                //bool toContinue = true;
                using (var httpClient = new HttpClient())
                {
                    //while (toContinue)
                    //{
                    //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                    string token = await GetAccessTokenByTokenName(tokenName);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                    var response = httpClient.GetAsync(apiURL).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        dynamic d = JsonConvert.DeserializeObject(content, new JsonSerializerSettings
                        {
                            MissingMemberHandling = MissingMemberHandling.Ignore,
                            NullValueHandling = NullValueHandling.Ignore
                        });
                        dynamic result = isCollection ? d.value.ToObject<dynamic>() : d.ToObject<dynamic>();
                        return JsonConvert.SerializeObject(result);
                        //retVal.AddRange(result);
                    } else
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            throw new UnauthorizedAccessException();
                        }
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                        else if (response.StatusCode.ToString() == "429")
                        {
                            //if (!is429Retry)
                            //{
                            //    ThrottleHandling();
                            //    return Get<T>(accessToken, url, isCollection, supressException, true);
                            //}
                            //else
                            //{
                                throw new Exception(response.ReasonPhrase);
                            //}
                        }
                        else
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                    }
                   
                    //}
                }

            }
            catch (Exception error_splistitems)
            {
                log.Error(error_splistitems,"GetListItem");
                throw error_splistitems;
            }
            return string.Empty;
        }
        public static async Task<string> PostSPListItems(string apiURL, string payloadString, string tokenName, bool isCollection = true)
        {
            //List<dynamic> retVal = new List<dynamic>();
            try
            {
                //bool toContinue = true;
                using (var httpClient = new HttpClient())
                {
                    //while (toContinue)
                    //{
                    //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                    string token = await GetAccessTokenByTokenName(tokenName);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                    StringContent payload = new StringContent(payloadString, Encoding.UTF8, "application/json");
                    var response = httpClient.PostAsync(apiURL, payload).Result;
                        if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        dynamic d = JsonConvert.DeserializeObject(content, new JsonSerializerSettings
                        {
                            MissingMemberHandling = MissingMemberHandling.Ignore,
                            NullValueHandling = NullValueHandling.Ignore
                        });
                        dynamic result = isCollection ? d.value.ToObject<dynamic>() : d.ToObject<dynamic>();
                        return JsonConvert.SerializeObject(result);
                        //retVal.AddRange(result);
                    }
                    else
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            throw new UnauthorizedAccessException();
                        }
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                        else if (response.StatusCode.ToString() == "429")
                        {
                            //if (!is429Retry)
                            //{
                            //    ThrottleHandling();
                            //    return Get<T>(accessToken, url, isCollection, supressException, true);
                            //}
                            //else
                            //{
                            throw new Exception(response.ReasonPhrase);
                            //}
                        }
                        else
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                    }

                    //}
                }

            }
            catch (Exception error_postsplist)
            {
                log.Error(error_postsplist,"Post SP List");
                throw error_postsplist;
            }
            return string.Empty;
        }
        public static async Task<string> UpdateSPListItems(string apiURL, string payloadString, string tokenName, bool isCollection = true)
        {
            //List<dynamic> retVal = new List<dynamic>();
            try
            {
                //bool toContinue = true;
                using (var httpClient = new HttpClient())
                {
                    //while (toContinue)
                    //{
                    //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                    string token = await GetAccessTokenByTokenName(tokenName);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json;odata=verbose");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json;odata=verbose");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-HTTP-Method", "MERGE");
                    StringContent payload = new StringContent(payloadString, Encoding.UTF8, "application/json;odata=verbose");
                    var response = httpClient.PostAsync(apiURL, payload).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        dynamic d = JsonConvert.DeserializeObject(content, new JsonSerializerSettings
                        {
                            MissingMemberHandling = MissingMemberHandling.Ignore,
                            NullValueHandling = NullValueHandling.Ignore
                        });
                        dynamic result = isCollection ? d.value.ToObject<dynamic>() : d.ToObject<dynamic>();
                        return JsonConvert.SerializeObject(result);
                        //retVal.AddRange(result);
                    } else
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            throw new UnauthorizedAccessException();
                        }
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                        else if (response.StatusCode.ToString() == "429")
                        {
                            //if (!is429Retry)
                            //{
                            //    ThrottleHandling();
                            //    return Get<T>(accessToken, url, isCollection, supressException, true);
                            //}
                            //else
                            //{
                            throw new Exception(response.ReasonPhrase);
                            //}
                        }
                        else
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                    }

                    //}
                }

            }
            catch (Exception error_updatesplist)
            {
                log.Error(error_updatesplist,"Update SP List");
                throw error_updatesplist;
            }
            return string.Empty;
        }
        public static async Task<string> DeleteSPListItems(string apiURL, string tokenName, bool isCollection = true)
        {
            //List<dynamic> retVal = new List<dynamic>();
            try
            {
                //bool toContinue = true;
                using (var httpClient = new HttpClient())
                {
                    //while (toContinue)
                    //{
                    //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                    string token = await GetAccessTokenByTokenName(tokenName);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json;odata=verbose");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json;odata=verbose");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "*");
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-HTTP-Method", "DELETE");
                    StringContent payload = new StringContent(JsonConvert.SerializeObject(new { }));
                    var response = httpClient.PostAsync(apiURL, payload).Result;
                    if (response.IsSuccessStatusCode)
                    {
                    }
                    else
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            throw new UnauthorizedAccessException();
                        }
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                        else if (response.StatusCode.ToString() == "429")
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                        else
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                    }

                }

            }
            catch (Exception error_updatesplist)
            {
                log.Error(error_updatesplist,"Update SP List");
                //throw error_updatesplist;
            }
            return string.Empty;
        }
        public static async Task<string> GetSiteURL(string tokenName, string groupId)
        {
            string siteURL = string.Empty;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, downlaodUrl);
                    string token = await GetAccessTokenByTokenName(tokenName);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    string apiURL = "https://graph.microsoft.com/v1.0/groups/" + groupId + "/drive/root";
                    HttpResponseMessage response = httpClient.GetAsync(apiURL).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var content = response.Content.ReadAsStringAsync().Result;
                        dynamic d = JsonConvert.DeserializeObject(content);
                        string webUrl = d.webUrl;
                        siteURL = webUrl.Substring(0, webUrl.LastIndexOf('/'));
                        return siteURL;
                    }
                    else
                    {
                        throw new Exception(response.ReasonPhrase);
                    }
                }
            } catch(Exception error_siteurl)
            {
                log.Error(error_siteurl,"GetSiteurl");
            }
            return siteURL;
        }
        public static async Task<StorageSettingsWrapper> GetStorageSettingsFromDB(string DBPath, string tokenName = "storageSettings")
        {
            StorageSettingsWrapper _tokenInfo = new StorageSettingsWrapper();
            try
            {
                string sqlCommonDBPath = ((DBPath != null) ? DBPath : Path.Combine(Path.GetFullPath(Constants.CommonDBPath), Constants.CommonDBName));
                string tokenString = await Report_DBManager.GetDataFromGeneralDB(tokenName, Constants.General_Settings, sqlCommonDBPath);
                if (!string.IsNullOrEmpty(tokenString))
                {
                    _tokenInfo = JsonConvert.DeserializeObject<StorageSettingsWrapper>(tokenString);
                }
                else
                {
                    throw new Exception($"Token - {tokenName} Not found in DB");
                }

            }
            catch (Exception error_gettoken)
            {
                log.Error(error_gettoken,"GetTokenFromDB");
                throw error_gettoken;
            }
            return _tokenInfo;

        }
        public static async Task<string> GetAccessTokenByTokenName(string tokenName)
        {
            try
            {
                if (tokenName == TokenNames.SourceToken || tokenName == TokenNames.TargetToken)
                {
                    if (StorageGraphTokenInfo == null)
                    {
                        log.Error("DBPath" + curPath + CommonDBPath);
                        StorageGraphTokenInfo = await GetTokenFromDB(tokenName, curPath + CommonDBPath);
                    }
                    if (StorageGraphTokenInfo != null && !string.IsNullOrEmpty(StorageGraphTokenInfo.ValidTo) && DateTime.Parse(StorageGraphTokenInfo.ValidTo).ToUniversalTime() <= DateTime.UtcNow.AddMinutes(5))
                    {
                        StorageGraphTokenInfo = await GetTokenFromRefreshToken(StorageGraphTokenInfo.refreshToken, tokenName, curPath + CommonDBPath);
                    }
                    return StorageGraphTokenInfo.token;
                } else if (tokenName == TokenNames.SourceSharePointRestAPIToken || tokenName == TokenNames.TargetSharePointRestAPIToken)
                {
                    if (StorageGraphSPTokenInfo == null)
                    {
                        StorageGraphSPTokenInfo = await GetTokenFromDB(tokenName, curPath + CommonDBPath);
                    }
                    if (StorageGraphSPTokenInfo != null && !string.IsNullOrEmpty(StorageGraphSPTokenInfo.ValidTo) && DateTime.Parse(StorageGraphSPTokenInfo.ValidTo).ToUniversalTime() <= DateTime.UtcNow.AddMinutes(5))
                    {
                        StorageGraphSPTokenInfo = await GetTokenFromRefreshToken(StorageGraphSPTokenInfo.refreshToken, tokenName, curPath + CommonDBPath);
                    }
                    return StorageGraphSPTokenInfo.token;
                }
                return null;
            }
            catch (Exception error_setauthhe)
            {
                log.Error(error_setauthhe,"GetAccessTokenByTokenName");
                throw error_setauthhe;
            }
        }
        public static async Task<TokenInfo> GetTokenFromRefreshToken(string refreshtoken, string tokenName, string DBPath)
        {
            try
            {
                MsPlannerAdalConfig streamAdalSettings = GetAddalSettingsFromTokenName(tokenName);
                if (streamAdalSettings != null)
                {
                    AuthResult tokenInfo1 = await AcquireTokenWithRefreshTokenV2Async(refreshtoken, streamAdalSettings.clientId, streamAdalSettings.scope);
                    if (tokenInfo1 != null)
                    {
                        //isRefresh = true;
                        var jwtToken = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(tokenInfo1.access_token);
                        //tokenInfo = tokenDetail;
                        string sqlCommonDBPath = (DBPath != null) ? DBPath :  Path.Combine(Path.GetFullPath(Constants.CommonDBPath), Constants.CommonDBName);
                        string res = await Report_DBManager.GetDataFromGeneralDB(tokenName, Constants.General_Settings, sqlCommonDBPath);
                        TokenInfo _tokenInfo = JsonConvert.DeserializeObject<TokenInfo>(res);
                        
                        _tokenInfo.ValidTo = string.Format("{0:yyyy-MM-ddTHH:mm:ss.FFFZ}", jwtToken.ValidTo);
                        string encrptRefreshTkn = await EncryptDecrypt.EncryptSPToken(tokenInfo1.refresh_token);
                        string encryptAccTkn = await EncryptDecrypt.EncryptSPToken(tokenInfo1.access_token);
                        _tokenInfo.refreshToken = encrptRefreshTkn;
                        _tokenInfo.token = encryptAccTkn;
                        _tokenInfo.key_Setting = tokenName;
                        GraphTokenDetail graphTokenDetail = new GraphTokenDetail
                        {
                            key_Setting = _tokenInfo.key_Setting,
                            Value = JsonConvert.SerializeObject(_tokenInfo)
                        };

                        await Report_DBManager.UpdateDataInTable("key_Setting", _tokenInfo.key_Setting, graphTokenDetail, "General_Settings", sqlCommonDBPath);
                        return _tokenInfo;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception error_tknfrref)
            {
                log.Error(error_tknfrref,"GetTokenFromRefreshToken");
                throw error_tknfrref;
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
        public static dynamic GetAddalSettingsFromTokenName(string tokenName)
        {
            AdalSettingsInfo streamAdalSetting = new AdalSettingsInfo();
            try
            {
                if (tokenName == TokenNames.SourceSharePointRestAPIToken || tokenName == TokenNames.TargetSharePointRestAPIToken || tokenName == TokenNames.SourceToken || tokenName == TokenNames.TargetToken)
                {

                    return AdalSettingsValue.StorageAdalSettings;
                }
                return null;

            }
            catch (Exception error_adalSett)
            {
                log.Error(error_adalSett,"GetAddalSettingsFromTokenName");
                throw error_adalSett;
            }
        }
        public static class AdalSettingsValue
        {
            public static MsPlannerAdalConfig StorageAdalSettings = new MsPlannerAdalConfig();
        }
        public class MsPlannerAdalConfig
        {
            public string clientId = "d3590ed6-52b3-4102-aeff-aad2292ab01c";
            public string scope = "offline_access+profile+openid";
            public string resource = "https://graph.microsoft.com/";
            public string redirectUri = "urn:ietf:wg:oauth:2.0:oob";
        }
        public static async Task<TokenInfo> GetTokenFromDB(string tokenName, string DBPath)
        {
            TokenInfo _tokenInfo = new TokenInfo();
            try
            {
                string sqlCommonDBPath = (DBPath != null) ? DBPath : Path.Combine(Path.GetFullPath(Constants.CommonDBPath), Constants.CommonDBName);
                string tokenString = await Report_DBManager.GetDataFromGeneralDB(tokenName, Constants.General_Settings, sqlCommonDBPath);
                if (!string.IsNullOrEmpty(tokenString))
                {
                    TokenInfo tokenInfo = JsonConvert.DeserializeObject<TokenInfo>(tokenString);
                    if (tokenInfo.isEncrypted)
                    {
                        return await GetDecryptTokenInfo(tokenInfo);
                    }
                    else
                    {
                        return tokenInfo;
                    }
                }
                else
                {
                    throw new Exception($"Token - {tokenName} Not found in DB");
                }

            }
            catch (Exception error_gettoken)
            {
                log.Error(error_gettoken,"GetTokenFromDB");
                throw error_gettoken;
            }

        }
        public static async Task<TokenInfo> GetDecryptTokenInfo(TokenInfo streamTokenInfo)
        {
            TokenInfo d_streamTokenInfo = JsonConvert.DeserializeObject<TokenInfo>(JsonConvert.SerializeObject(streamTokenInfo));
            try
            {
                if (!string.IsNullOrEmpty(streamTokenInfo.token))
                {
                    d_streamTokenInfo.token = await EncryptDecrypt.DecryptSPToken(streamTokenInfo.token);
                }
                if (!string.IsNullOrEmpty(d_streamTokenInfo.refreshToken))
                {
                    d_streamTokenInfo.refreshToken = await EncryptDecrypt.DecryptSPToken(streamTokenInfo.refreshToken);
                }

            }
            catch (Exception errordecrpt)
            {
                log.Error(errordecrpt,"GetDecryptTokenInfo");
                throw errordecrpt;
            }
            return d_streamTokenInfo;
        }
    }
    public static class TokenNames
    {
        //public static string StorageGraph_token = "storageGraph_token";
        //public static string StorageGraph_sp_token = "storageGraph_sp_token";
        public static string SourceSharePointRestAPIToken = "migrationSrcTenant_sp_token";
        public static string TargetSharePointRestAPIToken = "migrationTrgtTenant_sp_token";
        public static string SourceToken = "migrationSrcTenant_token";
        public static string TargetToken = "migrationTrgtTenant_token";
    } 
    public static class Constants
    {
        public const string CommonDBPath = "./";
        public const string CommonDBName = "Apps4Pro_Migration_Manager_DB.db";
        public const string General_Settings = "General_Settings";
    }
}
