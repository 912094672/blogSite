// pages/playground/Blog/BlogDetail.js
import {blogClient as client} from "../../../api/client"
Page({

  /**
   * Page initial data
   */
  data: {
    id:0,
    "content": "111",
    "id": 2,
    "title": "jingda's blog1",
    "summary": "1",
    "author": "Jingda_Wang@epam.com",
    "createdDay": "2024-01-16"

  },

  /**
   * Lifecycle function--Called when page load
   */
  async onLoad(options) {
    try{
    this.setData({id: options.id})
    const res = await client.get(`PublicBlog/detail/${options.id}`)
    this.setData({
      ...res.data
     })
    }
  catch(err){
    if(err.code==403){
      wx.redirectTo({
        url: '../login/password',
      })
    }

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
})