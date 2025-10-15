## Wx miniprogram sign on to Blog Site

### Blog Site 
The blog site now enable 2 type of logins.
1. Local accounts registered via web page https://api.epam.net.cn:8080/Identity/Account/Register
2. EPAM account via Azure AD

This objective of this project is to authenticate users of blog site in miniprogram, and integrate user's WX SSO with existing sign-on mechanism.

### Basic login with username and password
![alt text](./Image/basic1.drawio.png?raw=true)

Miniprogram request to a webapi with password and user name.

Blog Server set cookie for subsequent requests.

### WeCOM SSO login with a bound local account

![WeCom SSO](./Image/WeComSSO.png?raw=true)

This type of SSO assumes that the Myblog Server maintains a map between WeCom userId and local account.

The flow will start with miniprogram's native api:
1. Invoke wx.qy.login in miniprogram and get a temporary authorize code(temp_code).
2. Request to Blog Server's "/wxapi/Login/Login" api with this temp_code
3. Myblog Server request to WeCom Server with received temp_code for UserId (access_token is needed, pls refer to https://developer.work.weixin.qq.com/document/path/91039)
4. WeCom server return UserId. Then MyBlog Server search local account according to UserId.
5. MyBlog Server sign in local user and set cookie to miniprogram.

For users who don't have bound their wechat account

### Bind local account with WeCOM SSO

![bind account process](./Image/bind.png?raw=true)

### MiniProgrom login with Enterprise SSO(Azure openid connect, for example)
**Prerequisite:**

1. To make the web-view component work. The enrolled owner of the miniprogram shall be enterprise instead of individual.

2. Involved domain names shall be whitelisted in miniprogram back console.

...

![bind account process](./Image/AzureAD SSO.png?raw=true)
1. Miniprogram provide web-view for user to login via enterprise SSO
2. After login, the app server shall redirect to a page. That page shall contain JS script to navigate to a miniprogram page ("/pages/login/jwtpage?jwt=)
3. While navigating to "/pages/login/jwtpage?jwt=", the url contains temp_token issue by Blogsite. The miniprogram request login to BlogSite with this temp_token and get signed on with EPAM account. 


