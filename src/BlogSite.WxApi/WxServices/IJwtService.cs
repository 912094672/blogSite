namespace BlogSite.WxApi.WxServices
{
    public interface IJwtService
    {
        string CreateJwtByUsername(string username);
        string GetUserNameByJwt(string Jwt);
    }
}
