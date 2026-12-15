import React from "react";
import NavBar from "../components/NavBar/NavBar";
import {Outlet} from "react-router";

function MainLayout() {
  return (
    <>
      <NavBar />
      <div className="md:max-w-5xl mx-auto">
        <Outlet />
      </div>
    </>
  );
}

export default MainLayout;
