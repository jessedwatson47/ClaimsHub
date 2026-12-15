import {useState} from "react";
import Home from "./pages/Home";
import {Routes, Route} from "react-router";
import CreateClaim from "./pages/CreateClaim";
import MainLayout from "./layouts/MainLayout";
import ClaimDetails from "./pages/ClaimDetails";
import Scenario from "./pages/Scenario";
import ExplanationOfBenefits from "./components/ExplanationOfBenefits/ExplanationOfBenefits";

function App() {
  return (
    <main className="min-h-screen text-page-text bg-page-bg">
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<Home />} />
          <Route path="/createclaim" element={<CreateClaim />} />
          <Route path="/claimdetails" element={<ClaimDetails />} />
          <Route path="/scenarios/:scenarioId" element={<Scenario />} />
        </Route>
      </Routes>
    </main>
  );
}

export default App;
