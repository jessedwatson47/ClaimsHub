import {useState} from "react";
import Home from "./pages/Home";
import {Routes, Route} from "react-router";
import CreateClaim from "./pages/CreateClaim";
import MainLayout from "./layouts/MainLayout";
import ClaimDetails from "./pages/ClaimDetails";

function App() {
  return (
    <main className="min-h-screen text-page-text bg-page-bg">
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<Home />} />
          <Route path="/createclaim" element={<CreateClaim />} />
          <Route path="/claimdetails" element={<ClaimDetails />} />
        </Route>
      </Routes>
    </main>
  );
}

export default App;
