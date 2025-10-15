// pages/playground/login/password.js
import {client} from "../../../api/client"
import {BindWxAccount,LoginWithWeChat} from "../../../service/common"
Page({

  /**
   * Page initial data
   */
  data: {
    msg:""
  },

  /**
   * Lifecycle function--Called when page load
   */
  onLoad(options) {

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
    wx.hideHomeButton()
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

  },
  async onSubmit(data){
   try{
      const {username,password} = data.detail.value
      const res = await client.get(`Login/PasswordLogin?username=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}`)
      await BindWxAccount()
      this.onLoginSuccessFull()
    }
    catch(err){
      this.setData({
        msg:`Login Failed: ${err.code}`
      })
    }
  },

  async onWechatLogin(){
    try{
    await LoginWithWeChat()
    this.onLoginSuccessFull()
    }
    catch(err){
      this.setData({
        msg:`Login Failed: ${err.code}`
      })
    }

  },

  onLoginSuccessFull(){
    wx.reLaunch({
      url: '../Blog/BlogList',
    })

  },
  loginWithAzureAD(){
    wx.navigateTo({
      url: '../../azureLogin/loginpage',
    })
  }
})