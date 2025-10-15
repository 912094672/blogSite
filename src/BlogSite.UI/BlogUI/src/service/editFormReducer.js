import { createAsyncThunk, createSlice,isAnyOf } from "@reduxjs/toolkit";
import { reducers } from "./reducers";
import { deleteBlogDetail, getBlogDetail,updateBlogDetail } from "../Api/client"; 
import rtk,{invalidateDetail} from './blogListRtk'

export const updateDetail = createAsyncThunk(
    'editForm/update',
       async (blog, thunkApi) =>{
         const res = await updateBlogDetail(blog).catch(err =>{
            thunkApi.rejectWithValue(err.response.data)
            
        })
        invalidateDetail(thunkApi.dispatch)
        return res.data
    }
)

const editForm = createSlice({
    name:'editForm',
    initialState:{},
    reducers:{
        clearStatus: (state, action) =>{
            state.status = undefined
        }
    },
    extraReducers:(builder) =>{
        builder
        .addCase(updateDetail.fulfilled, (state,action) =>{
            state.status = getSuccessMessage("Artical Updated")
        })
        .addCase(updateDetail.rejected,(state, action) =>{
            state.status = getFailureMessage(action.error)
        })
        .addMatcher(rtk.endpoints.deleteItem.matchFulfilled,(state,action) =>{
            state.status = getSuccessMessage("Artical Removed")
        })
        .addMatcher(rtk.endpoints.createItem.matchFulfilled,(state,action) =>{
            state.status = getSuccessMessage("Artical Created")
        })
    }
})

function getSuccessMessage(msg)
{
    return {success:true,message:msg}
}

function getFailureMessage(msg)
{
    return {success:false,message:msg}
}

export const {clearUp,clearStatus} = editForm.actions

reducers[editForm.name] = editForm.reducer