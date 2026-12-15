import React from "react";
import {NavLink} from "react-router";
import logo from "../../assets/chlogo.svg";
function NavBar() {
  return (
    <nav className="bg-primary">
      <ol className="flex justify-between items-center p-2">
        <li className="text-2xl font-semibold text-page-bg font-serif">
          <NavLink to="/" className="flex gap-1 items-center">
            <img src={logo} className="size-8" />
            ClaimsHub
          </NavLink>
        </li>
        <li>
          <NavLink to="/createclaim" className="bg-secondary p-1 font-medium">
            Submit a Claim
          </NavLink>
        </li>
      </ol>
    </nav>
  );
}

export default NavBar;
