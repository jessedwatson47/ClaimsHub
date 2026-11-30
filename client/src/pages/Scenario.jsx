import {useState, useEffect} from "react";
import {Link, useParams} from "react-router";
import ExplanationOfBenefits from "../components/ExplanationOfBenefits/ExplanationOfBenefits";
const dbUrl = import.meta.env.VITE_API_URL;

function Scenario() {
  const [scenarioData, setScenarioData] = useState(null);
  const [eobData, setEobData] = useState(null);
  const [isFetching, setIsFetching] = useState(false);
  let params = useParams();

  useEffect(() => {
    const fetchScenarioData = async () => {
      try {
        var res = await fetch(`${dbUrl}/scenario/${params.scenarioId}`);
        var data = await res.json();
        setScenarioData(data);
      } catch (e) {
        console.error(e);
      }
    };

    fetchScenarioData();
  }, []);

  const fetchEobData = async () => {
    try {
      setIsFetching(true);
      var res = await fetch(`${dbUrl}/scenario/${params.scenarioId}/eob`);
      var data = await res.json();
      setEobData(data);
    } catch (e) {
      console.error(e);
    } finally {
      setIsFetching(false);
    }
  };
  console.log(scenarioData);
  return (
    <div className="p-8 flex flex-col gap-8">
      {scenarioData == null ? (
        "Loading..."
      ) : (
        <>
          {/* Scenario information */}
          <div>
            <h1 className="font-bold text-lg">
              Scenario: <span className="font-normal">{scenarioData.scenarioTitle}</span>
            </h1>
            <h2 className="text-page-text/75">{scenarioData.scenarioDescription}</h2>
          </div>

          <article className="flex flex-col gap-1 bg-zinc-800/5 rounded-lg p-4">
            {/* User information */}
            <div className="flex justify-between text-xs">
              <p>
                {scenarioData.firstName} {scenarioData.lastName}
              </p>
              <p>{scenarioData.email}</p>
            </div>

            {/* Claim information */}
            <div>
              <p>
                <span className="font-semibold">Occurred:</span> {new Date(scenarioData.occurredAt).toLocaleString()}
              </p>
              <p>
                <span className="font-semibold">Billed:</span> ${scenarioData.billedAmount}
              </p>
              <p>
                <span className="font-semibold">Allowed:</span> ${scenarioData.allowedAmount}
              </p>
              <div className="flex gap-1">
                <p className="font-semibold">Deductible:</p>
                <div className="w-32 h-fit bg-accent text-center rounded-lg border border-accent2 relative overflow-hidden">
                  <div className="absolute bottom-0 left-0 bg-green-500 h-full" style={{width: `${Math.min(100, Math.max(0, (scenarioData.deductibleMet / scenarioData.policy.annualDeductible) * 100))}%`}}>
                    {""}
                  </div>
                  <p className="relative z-5">
                    ${scenarioData.deductibleMet} / ${scenarioData.policy.annualDeductible}
                  </p>
                </div>
              </div>
              <p>
                Out of Pocket Maximum: ${scenarioData.outOfPocketSpent} / ${scenarioData.policy.annualOutOfPocketMaximum}
              </p>
            </div>

            {/* Adjudication Button */}
          </article>
          {eobData == null && (
            <button onClick={() => fetchEobData()} className="p-2 bg-secondary text-page-text hover:bg-primary cursor-pointer">
              {isFetching ? "Calculating..." : "Adjudicate Claim"}
            </button>
          )}
          {/* EOB */}
          <article>{eobData != null && <ExplanationOfBenefits eobData={eobData} />}</article>
        </>
      )}
    </div>
  );
}

export default Scenario;
