import React from "react";
import NavBar from "../components/NavBar/NavBar";
import {Outlet} from "react-router";

function MainLayout() {
  return (
    <>
      <NavBar />
      <Outlet />
    </>
  );
}

export default MainLayout;
