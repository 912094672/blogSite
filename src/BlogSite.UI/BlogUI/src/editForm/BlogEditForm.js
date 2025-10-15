import BlogForm from "./BlogForm";
import React, { useEffect, useState } from "react";
import { useParams } from "react-router";
import {message} from "antd"
import { useDispatch, useSelector } from "react-redux";
import {fetchDetail,updateDetail} from '../service/editFormReducer'
import rtk from '../service/blogListRtk'

export default function BlogEditForm(){
const {id} = useParams()
const {data:blog} = rtk.useGetDetailQuery(id)
const dispatch = useDispatch()


function onFinish(values){
    dispatch(updateDetail(getUpdateBlog(values)))
    
}

function getUpdateBlog(values)
{
    return {...blog,...values}
}

 return (
    <>
        <BlogForm onFinish = {onFinish} blog={blog}/>
    </>)

}

