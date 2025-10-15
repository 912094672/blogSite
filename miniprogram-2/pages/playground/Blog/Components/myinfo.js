// pages/playground/Blog/Components/myinfo.js
import {client} from "../../../../api/client"
Component({

  /**
   * Component properties
   */
  properties: {

  },

  /**
   * Component initial data
   */
  data: {
    name:'',
    email:'',
    wxname:'',
  },

  lifetimes:{
    attached:async function(){
      const res = await client.get("WhoAmI")
      this.setData({
        name:res.data.name,
        email:res.data.email,
        wxname:res.data.wxUserId
      })

    }
    
  },



  /**
   * Component methods
   */
  methods: {

  }
})