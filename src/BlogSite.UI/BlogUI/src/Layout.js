import React from "react";
import { Outlet, Link } from "react-router-dom";
import "./layout.less"
const Layout = props => {
    return (
        <>
        <nav>
            <ul id="menu">
                <li>
                    <Link to="/blogList">My Blogs</Link>
                </li>
                <li>
                    <Link to="/create">Create</Link>
                </li>
            </ul>
        </nav>
        <Outlet/>
        </>)
}

export default Layout