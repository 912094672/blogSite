import {createApi, fetchBaseQuery} from '@reduxjs/toolkit/query/react'
import { reducers } from './reducers'
import { addMiddleware } from './middlewares'

export const blogListApi = createApi({
    reducerPath: 'blogListApi',
    baseQuery: fetchBaseQuery({ baseUrl: '/api/' ,prepareHeaders: (headers,{getState})=>{
      headers.set('Accept','application/json')
      return headers
    }}),
    tagTypes:['list'],
    endpoints: 
    
    (builder) => ({
      getList: builder.query({
        query: () => `PersonalBlog/list`,
        providesTags: ['list']
      }),
      deleteItem: builder.mutation({
            query: (id) => {
                return {
                url:`PersonalBlog/delete/${id}`,
                method: 'PUT'}
            },
            invalidatesTags:['list']
      }),
      createItem: builder.mutation({
          query: (values) => {
              return {
              url:`PersonalBlog/add`,
              method: 'POST',
              body: values
            }
          },
          invalidatesTags:['list']
        }
      ),
      getDetail: builder.query({
        query: (id) =>`PublicBlog/detail/${id}`, 
        providesTags: (result,error,id) => result? [{type:'detail',id:id}]: ['detail']
      },
      )
    }),
  })

export function invalidateList(dispatch){
  dispatch(blogListApi.util.invalidateTags(['list']))
}

export function invalidateDetail(dispatch,id){
  dispatch(blogListApi.util.invalidateTags(['list',{type:'detail',id:id}]))
}

reducers[blogListApi.reducerPath] = blogListApi.reducer

addMiddleware(blogListApi.middleware,blogListApi.reducerPath)

export const {useGetListQuery,useGetDetailQuery} = blogListApi

export default blogListApi;

