using System;
using System.Collections.Generic;

namespace BlogSite.WxApi.Models
{
    public class JssdkConfig
    {
        public string AppId {  get; set; }
        public string Timestamp { get; set; }
        public string NonceStr {  get; set; }
        public string Signature {  get; set; }
        public string Ticket { get; set; }
        public string Url { get; set; }
        public List<string> JsApiList { get; set; }

        public string GetKeyInfo()
        {
            return $"{Timestamp}|{Ticket}|{Url}|{NonceStr}";
        }

        public string GetSigniture()
        {
            return Signature;
        }
    }
}
