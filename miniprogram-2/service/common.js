import {client} from "../api/client"

export async function BindWxAccount(){
  if(!isWeCom()) return
  var res = await getLoginCode()
  client.get(`Login/bind?code=${res.code}`)
}

function isWeCom(){
  const res = wx.getSystemInfoSync()
  return res.environment == "wxwork"
}

async function funca()
{
  return 1;
}

export async function LoginWithWeChat(){
  var res = await getLoginCode()
  await client.get(`Login?code=${res.code}`)
}

async function getLoginCode(){
  return new Promise((resolve,reject)=>{
    wx.qy.login({
      success:function(res){
       resolve(res)
      },
      fail(err){
        reject(err)
      }
    })
  })
 

}