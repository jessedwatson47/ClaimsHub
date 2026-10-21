import {useState} from "react";
import Home from "./pages/Home";
import {Routes, Route} from "react-router";
import CreateClaim from "./pages/CreateClaim";

function App() {
  return (
    <section className="bg-zinc-950 min-h-screen text-white">
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/createclaim" element={<CreateClaim />} />
      </Routes>
    </section>
  );
}

export default App;
