// pages/playground.js
Page({

  /**
   * Page initial data
   */
  data: {
    tt:"place holder",
    user_login: "",
    session_check:"",
    canIUse:false

  },

  /**
   * Lifecycle function--Called when page load
   */
  onLoad() {

  },

  /**
   * Lifecycle function--Called when page is initially rendered
   */
  onReady() {

  },

  /**
   * Lifecycle function--Called when page show
   */
  onShow() {

  },

  /**
   * Lifecycle function--Called when page hide
   */
  onHide() {

  },

  /**
   * Lifecycle function--Called when page unload
   */
  onUnload() {

  },

  /**
   * Page event handler function--Called when user drop down
   */
  onPullDownRefresh() {

  },

  /**
   * Called when page reach bottom
   */
  onReachBottom() {

  },

  /**
   * Called when user click on the top right corner to share
   */
  onShareAppMessage() {

  }
  ,
  login(){
    function set1(obj){
      this.setData(obj)
    }
    const set = set1.bind(this)
    wx.qy.login({
      success:function(res){
        if(res.code){
          wx.request({url:`https://api.epam.net.cn:8080/wxapi/Login?code=${res.code}`,
          success(res){
           console.log(JSON.stringify(res.data))
          set( {user_login:JSON.stringify(res.data)})
          }})
        }
      }
    });

    
    
  },

  checkSession(){
    const $this = this
    wx.qy.checkSession(
      {
        success(){
          $this.setData({
              session_check:"alive"
          })},
          fail() {
            $this.setData({session_check:"dead"})
          }
      })
  },
  toWeb(){
    wx.navigateTo({
      url: '../login/loginpage',
    })
  },

  jwt(){
    wx.reLaunch({
      url: '/pages/login/jwtpage?jwt=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6IkppbmdkYV9XYW5nIiwiZXhwIjoxNzA2MTgxOTM3LCJpc3MiOiJzZWxmIiwiYXVkIjoic2VsZiJ9.dBYoOuLpHEJDW-809AQsSL4Mbz7_CPVr771OPk4IxM9cQrHRM6HQ6W_OPL9-9CVEkyVxlugYOW06Mi9bwpebh6OcAwsmWiWz6wSWgpHe3mY8MSGsKX7IBFvRv-FW8GGlEXNFKh1GX5T9BcOpYPa6kzt7kN4sNNWWRHKBJf4SyUDfY3Lxw_CGHF_f4yiNq1Pc0U5Hb7AvPuIWZUKMETtYGntII67C_zzbjShpfdWZfLfkzB-aAyA-xqSHu_InvHkh5advfIa0FjDavZfamQcNFOHz6r8bMvPdXk2rDCWM4cvtN5q97yrkcmqttW2pUAYZLgrdCvjSbnQrMw0hoibBoQ',
    })
  },
  create(){
    return new Promise((resolve)=>{
      console.log('fired')
      resolve(123)
    });

  },
  async canIUse(schema){
    var kk = this.create()
    var ee = await kk
    console.log(typeof(kk))
  }
  

})