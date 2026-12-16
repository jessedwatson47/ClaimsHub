import {NavLink, Link} from "react-router";
import Card from "../components/Card/Card";
import {useState, useEffect} from "react";
import ScenarioSummaryCard from "../components/ScenarioCard/ScenarioSummaryCard";
import type {ScenarioSummaryDto} from "../types/scenario";

import {apiFetch} from "../api/apiClient";

function Home() {
  const [scenarioData, setScenarioData] = useState<ScenarioSummaryDto[] | null>(null);
  useEffect(() => {
    const fetchScenarioData = async () => {
      try {
        const res = await apiFetch("/scenario/all");
        const data = await res.json();
        setScenarioData(data);
      } catch (e) {
        console.error(e);
      }
    };
    fetchScenarioData();
  }, []);
  return (
    <section className="flex flex-col gap-2 p-2">
      <h1 className="text-4xl font-semibold">Choose a scenario</h1>
      <h2>Explore how the same plan can split costs differently.</h2>
      {scenarioData == null
        ? "Loading..."
        : scenarioData.map((s: ScenarioSummaryDto) => (
            <Link to={`/scenarios/${s.scenarioId}`} key={s.scenarioId}>
              <ScenarioSummaryCard scenario={s} />
            </Link>
          ))}
    </section>
  );
}

export default Home;
