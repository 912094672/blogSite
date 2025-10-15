import { Avatar, List } from 'antd';
import React,{useEffect} from 'react';
import { Link } from 'react-router-dom';
import DeleteLink from "../editForm/DeleteLink"
import rtk,{useGetListQuery} from '../service/blogListRtk'


export default function BlogList(props) { 
  
  const {data} = useGetListQuery({skip:true})
  
  
  return (
    <>
      <List
       itemLayout="horizontal"
        dataSource={data}
        renderItem={(item, index) => (
        <List.Item actions={[<Link to={`/update/${item.id}`} key="list-loadmore-edit">edit</Link>,<DeleteLink id ={item.id}/>]} >  
          <List.Item.Meta
          title={<Link to={`/blogDetail/${item.id}`}>{item.title}</Link>}
          description={item.summary}
          />
        </List.Item>
    )}
  /></>
)};

