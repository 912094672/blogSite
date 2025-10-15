import { Popconfirm,Button } from "antd"
import {deleteDetail} from "../service/editFormReducer"
import rtk from "../service/blogListRtk"
import React from 'react'

function getDeleteDetail()
{
    const [deleteItem] = rtk.useDeleteItemMutation({fixedCacheKey: 'shared-update-post'})
    return (id) => deleteItem(id)
}


export default function DeleteLink(props){
    const deleteDetail = getDeleteDetail()
    return (
        <Popconfirm 
        title="Delete the task"
        description="Are you sure to delete this task?"
        okText="Yes"
        cancelText="No"
        onConfirm={() => deleteDetail(props.id)}>
             <Button type="link">delete</Button>
        </Popconfirm>
    )
}