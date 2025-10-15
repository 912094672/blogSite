import React from "react";
import { HashRouter,Routes, Route, Navigate} from "react-router-dom";
import {message} from 'antd'
import BlogList from "./display/BlogList";
import BlogForm from "./editForm/BlogForm";
import Layout from "./Layout";
import BlogDetail from "./display/BlogDetail";
import BlogEditForm from "./editForm/BlogEditForm";
import {Provider, useDispatch, useSelector} from 'react-redux'
import {store} from "./service/store"
import { useEffect } from "react";
import {clearStatus} from "./service/editFormReducer"
const App = props =>
{
    const contextHolder = GetStatusContext()
    return (  
      <>
      {contextHolder}
      <HashRouter>   
        <Routes>
          <Route path="/" element = {<Layout/>}>
            <Route path="/" element = {<Navigate to="/blogList"/>}/>
            <Route path="/blogList" element={<BlogList/>}/>
            <Route path="/create" element={<BlogForm/>}/>
            <Route path="/blogDetail/:id" Component={BlogDetail}/>
            <Route path="/update/:id" Component={BlogEditForm}/>
          </Route>
        </Routes>
      </HashRouter>
      </> 
    );
}

const wrapper = () =>{
  return (<Provider store={store}><App/></Provider>)
}

function GetStatusContext()
{
  const [messageApi,contextHolder] = message.useMessage()
    const status = useSelector(s => s.editForm.status)
    const dispatch = useDispatch()
    useEffect(()=>{
      if(status)
      {
        if(status.success)
        {
          messageApi.success(status.message)
        }
        else
        {
          messageApi.error(status.message)
        }
        dispatch(clearStatus())
      }
    },[status])
    return contextHolder

}

export default wrapper

