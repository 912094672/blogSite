import axios from "axios"

const client = axios.create({
    baseURL:"/api/",
    headers:{
        Accept: "application/json"
    }
})

export function getBlogDetail(id){
    return client.get(`PublicBlog/detail/${id}`)
}

export function updateBlogDetail(blog){
    return client.put(`PersonalBlog/update`,blog)
}

export function deleteBlogDetail(id){
    return client.put(`PersonalBlog/delete/${id}`)
}

export default client;