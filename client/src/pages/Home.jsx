import {NavLink, Link} from "react-router";
import Card from "../components/Card/Card";
import {useState, useEffect} from "react";
import ScenarioSummaryCard from "../components/ScenarioCard/ScenarioSummaryCard";
const dbUrl = import.meta.env.VITE_API_URL;

function Home() {
  const [scenarioData, setScenarioData] = useState(null);
  useEffect(() => {
    const fetchScenarioData = async () => {
      try {
        var res = await fetch(`${dbUrl}/scenario/all`);
        var data = await res.json();
        setScenarioData(data);
      } catch (e) {
        console.error(e);
      }
    };
    fetchScenarioData();
  }, []);
  return (
    <section className="flex flex-col items-center gap-2 p-8">
      <h1 className="text-4xl font-semibold">ClaimsHub</h1>
      <h2>Choose a scenario below to demonstrate the insurance logic</h2>
      {scenarioData == null
        ? "Loading..."
        : scenarioData.map((s) => (
            <Link to={`/scenarios/${s.scenarioId}`} key={s.scenarioId}>
              <ScenarioSummaryCard scenario={s} />
            </Link>
          ))}
    </section>
  );
}

export default Home;
