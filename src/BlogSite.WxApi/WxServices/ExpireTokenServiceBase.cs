namespace BlogSite.WxApi.WxServices
{
    public abstract class ExpireTokenServiceBase
    {
        protected string _accessToken = null;

        protected DateTime _validTill = DateTime.MinValue;

        object _sync = new object();

        public string AccessToken
        {
            get
            {
                lock (_sync)
                {
                    if (NeedRefresh())
                    {
                        SetAccessToken();
                    }
                    return _accessToken;
                }
            }
        }

        bool NeedRefresh()
        {
            if (_accessToken == null)
            {
                return true;
            }
            if (DateTime.Now > _validTill)
            {
                return true;
            }
            return false;
        }

        protected abstract void SetAccessToken();

        protected void SetExpire(string expireSec)
        {
            int seconds = Convert.ToInt32(expireSec);
            _validTill = DateTime.Now.AddSeconds(seconds);
        }
    }
}
