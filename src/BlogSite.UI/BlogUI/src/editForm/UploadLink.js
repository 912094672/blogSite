import React from 'react'
import {Upload, Button} from 'antd'

export default function UploadLink(){
    const uploadProps = {
        name: 'file',
        action: '/api/PersonalBlog/upload',

        onChange(info) {
          if (info.file.status !== 'uploading') {
            console.log(info.file, info.fileList);
          }
          if (info.file.status === 'done') {
            info.file.name = `<img src="/api/PersonalBlog/img/${info.file.response}">`
          } else if (info.file.status === 'error') {
          }
        },
      }
    return (<Upload {...uploadProps}>
        <Button>Upload</Button>
    </Upload>)
}