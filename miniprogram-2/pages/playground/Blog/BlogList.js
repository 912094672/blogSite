// pages/playground/Blog/BlogList.js
import {blogClient as client} from "../../../api/client"
Page({

  /**
   * Page initial data
   */
  data: {
    list:[],
    barList:[{value:'blogList',icon:'home'},
      {value:'myInfo',icon:'user'}
  ],
    barValue:'blogList'
  },

  /**
   * Lifecycle function--Called when page load
   */
  onLoad(options) {
    this.fetch()
  },

  async fetch(){
    try{
      const res = await client.get("PersonalBlog/list")
      this.setData({
        list:res.data
      })
      }
      catch(err){
        wx.redirectTo({
        url: '../login/password',
      })
    }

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
  async onPullDownRefresh() {
    await this.fetch()
    wx.stopPullDownRefresh()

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
  onBarChange(e){
    this.setData({
      barValue:e.detail.value
    })
  }
})