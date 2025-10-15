import React, { useEffect } from 'react'
import {Button, Form, Input, message} from 'antd'
import rtk from "../service/blogListRtk"
import UploadLink from './UploadLink';

const layout = {
    labelCol: {
      span: 2,
    },
    wrapperCol: {
      span: 22,
    },
  };
  const tailLayout = {
    wrapperCol: { offset: 2, span: 22 },
  };


export default function BlogForm (props){
const [form] = Form.useForm()
const [createItem] = rtk.useCreateItemMutation()

useEffect(()=>{
  if(props.blog)
    form.setFieldsValue(props.blog)
},[props.blog])

const onFinish = (values) => {
  createItem(values)
}
    return (<Form {...layout} form={form} onFinish={props.onFinish || onFinish}>
             <Form.Item
        name="title"
        label="Title"
        rules={[
          {
            required: true,
          },
        ]}>
        <Input />
        </Form.Item>
        <Form.Item
        name="summary"
        label="Summary"
        rules={[
          {
            required: true,
          },
        ]}>
        <Input />
      </Form.Item>
      <UploadLink/>
      <Form.Item
        name="content"
        label="Content"
        rules={[
          {
            required: true,
          },
        ]}>
        <Input.TextArea rows={20} />
      </Form.Item>
      <Form.Item {...tailLayout}>
        <Button type="primary" htmlType="submit">
          Submit
        </Button>
      </Form.Item>
        </Form>)

    
      }