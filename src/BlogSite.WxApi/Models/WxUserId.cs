using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System.Security.Claims;
namespace BlogSite.WxApi.Models
{
    public class WxUserId
    {
        public string UserId {  get; set; }
        [JsonProperty("session_key")]
        public string SessionKey { get; set; }

        public ExternalLoginInfo ExternalLoginInfo
        {
            get { return new ExternalLoginInfo(new ClaimsPrincipal(),
                "WX",
                UserId,
                UserId
                ); }
        }
    }
}
