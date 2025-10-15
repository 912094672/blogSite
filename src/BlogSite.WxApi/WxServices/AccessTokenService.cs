using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlogSite.WxApi.WxServices
{
    public class AccessTokenService:ExpireTokenServiceBase, IAccessTokenService
    {
        public static string CorpId = "wx65f04051cb936b01";
        IWxClient _httpClient;
        public AccessTokenService(IWxClient client):base() {
            _httpClient = client;
        }


        protected override void SetAccessToken()
        {
            Dictionary<string, string> param = new Dictionary<string, string>(){{"corpid",CorpId },
                { "corpsecret","d8YA0OgGMvQ4ZrQmjek8_29vO5YkeoA0GVe_3297atY"}
            };
            string requestUrl = QueryHelpers.AddQueryString("gettoken", param);

            ProcessResult(_httpClient.GetStringAsync(requestUrl).Result);

        }

        protected void ProcessResult(string result)
        {
            var obj = JsonConvert.DeserializeObject<Dictionary<string,string>>(result);
            _accessToken = obj["access_token"].ToString();
            SetExpire(obj["expires_in"].ToString());

        }
    }
}
