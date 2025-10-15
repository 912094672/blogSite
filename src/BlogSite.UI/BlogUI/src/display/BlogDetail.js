import React,{useEffect, useState}from "react"
import { useParams } from "react-router"
import "./detail.less"
import rtk from "../service/blogListRtk"

const BlogDetail = props =>{
        const param = useParams()
        const {data} = rtk.useGetDetailQuery(param.id)
   
        if(!data) return (<></>)
        
        return (<>
        <h1>{data.title}</h1>
        <h5>{`Author: ${data.author}`}</h5>
        <h5>{`Created At: ${data.createdDay}`}</h5>
        
        <p>{data.content}</p>
            
        
        </>)
    
}

export default BlogDetail
