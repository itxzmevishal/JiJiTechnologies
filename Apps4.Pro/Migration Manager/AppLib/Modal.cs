using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace JiJiCoreSvc.AppLib
{
    public class TokenDetail
    {
        public string key_Setting { get; set; }
        public string upn { get; set; }
        public string tenantId { get; set; }
        public string tenantUrl { get; set; }
        public string SharePointAdminUrl { get; set; }
        public string userId { get; set; }
        public string refreshToken { get; set; }
        public string token { get; set; }
        public string ValidTo { get; set; }
        public string adminToken { get; set; }
        public string adminTokenValidTo { get; set; }
        public string graphToken { get; set; }
        public string graphTokenValidTo { get; set; }
        public Boolean isEncrypted { get; set; }

    }

    public class CompatabilitySetttings
    {
        public string key_Setting { get; set; }
        public CompatabilitySetttingsInfo Value { get; set; }
    }

    public class CompatabilitySetttingsInfo
    {
        public string Version { get; set; }
        public Boolean IsUpdated { get; set; }
    }

    public class TaskInfo
    {
        public string TaskType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ProfileId { get; set; }
        public List<string> TaskId { get; set; }
    }

    public class ExportResultInfo
    {
        public string Status { get; set; }
        public string TargetFilePath { get; set; }
    }

    public class InputInfo
    {
        public string tenantId { get; set; }
        public string clientId { get; set; }
        public string key { get; set; }
    }

}
