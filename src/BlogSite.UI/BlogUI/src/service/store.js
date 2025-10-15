import { configureStore } from "@reduxjs/toolkit";
import {reducers} from './reducers'
import getMiddlewares from "./middlewares"
import rtk from './blogListRtk'
console.log(reducers)
export const store = configureStore({
    reducer: reducers,
    middleware: getDefaultMiddleware =>{
        return  [...getDefaultMiddleware(),rtk.middleware]
    }
})