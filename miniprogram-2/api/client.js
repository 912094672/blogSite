const lastCookie={
  cookie:""
}

class Client{
  constructor(entry){
    this.baseUrl = `https://api.epam.net.cn:8080/${entry}`
  }

  getUrl(url){
    return `${this.baseUrl}/${url}`
  }

  getBasicRequestCallBack(resolve,reject){
    return {
      header:{
        Cookie: lastCookie.cookie
      },
      success(res){
        console.log(JSON.stringify(res))
        if(res.statusCode == 200){
          if(res.header["Set-Cookie"]){
            lastCookie.cookie=res.header["Set-Cookie"]
          }
          resolve(res)
        }else{
          console.log(`fail ${res.statusCode}`)
          reject({code:res.statusCode,data:res.data})
        }
      },
      fail(err){
        reject({code:-1,...err})
      }

  }
  }

  get(url){
    return new Promise((resolve,reject)=>{
      const callback = this.getBasicRequestCallBack(resolve,reject)
      wx.request({...callback,
        url:this.getUrl(url)
      })
  })
}

  post(url,data){
    return new Promise((resolve,reject)=>{
      const callback = this.getBasicRequestCallBack(resolve,reject)
      wx.request({...callback,
        url:this.getUrl(url),
        method:"POST",
        data:JSON.stringify(data)
      })
    })
  }
}

export const client=new Client("wxapi")
export const blogClient= new Client("api")




