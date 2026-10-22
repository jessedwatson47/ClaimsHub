import {useState} from "react";
import Home from "./pages/Home";
import {Routes, Route} from "react-router";
import CreateClaim from "./pages/CreateClaim";
import MainLayout from "./layouts/MainLayout";

function App() {
  return (
    <main className="min-h-screen text-page-text bg-page-bg">
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<Home />} />
          <Route path="/createclaim" element={<CreateClaim />} />
        </Route>
      </Routes>
    </main>
  );
}

export default App;
