import {useState, useEffect} from "react";
import {Link, useParams} from "react-router";
import ExplanationOfBenefits from "../components/ExplanationOfBenefits/ExplanationOfBenefits";
const dbUrl = import.meta.env.VITE_API_URL;

import {Globe24Regular} from "@fluentui/react-icons";
import type {ScenarioDto} from "../types/scenario";
function Scenario() {
  const [scenarioData, setScenarioData] = useState<null | ScenarioDto>(null);
  const [eobData, setEobData] = useState(null);
  const [isFetching, setIsFetching] = useState(false);
  let params = useParams();

  useEffect(() => {
    const fetchScenarioData = async () => {
      try {
        const res = await fetch(`${dbUrl}/scenario/${params.scenarioId}`);
        const data = await res.json();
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
      const res = await fetch(`${dbUrl}/scenario/${params.scenarioId}/eob`);
      const data = await res.json();
      setEobData(data);
    } catch (e) {
      console.error(e);
    } finally {
      setIsFetching(false);
    }
  };
  console.log(scenarioData);
  return (
    <div className="p-4 flex flex-col gap-8">
      {scenarioData == null ? (
        "Loading..."
      ) : (
        <>
          {/* Scenario information */}
          <div>
            <h1 className="font-bold text-lg">{scenarioData.scenarioTitle}</h1>
            <h2 className="text-page-text/75">{scenarioData.scenarioDescription}</h2>
          </div>

          <article className="flex flex-col gap-1 border border-zinc-300 rounded-lg p-4">
            {/* User information & Date */}
            <div className="bg-green-500/50 w-fit p-2 rounded-lg font-semibold items-center flex gap-2 tracking-widest text-sm">
              <Globe24Regular aria-label="Globe" className="text-green-800" />
              IN NETWORK
            </div>
            <div className="flex flex-col justify-between">
              <p className="text-2xl font-bold">
                {scenarioData.firstName} {scenarioData.lastName}
              </p>
              <p>{scenarioData.email}</p>
              <p>
                <span className="font-bold">Service date:</span> {new Date(scenarioData.occurredAt).toLocaleDateString("en-US", {dateStyle: "medium"})}
              </p>
            </div>
            {/* Separator */}
            <div className="w-full h-[0.5px] bg-zinc-300 mt-2 mb-2"></div>
            {/* Claim information */}
            <div className="flex justify-between">
              <p className="text-left flex items-start flex-col">
                Billed amount <span className="font-bold text-3xl">${scenarioData.billedAmount.toLocaleString()}</span>
              </p>
              <p className="text-right flex items-start flex-col">
                Allowed amount <span className="font-bold text-3xl">${scenarioData.allowedAmount.toLocaleString()}</span>
              </p>
            </div>
            {/* Separator */}
            <div className="w-full h-[0.5px] bg-zinc-300 mt-2 mb-2"></div>
            <div className="flex flex-col gap-2">
              <h3 className="font-bold text-xl">Before this claim</h3>
              <div className="flex flex-col gap-1">
                <div className="flex justify-between">
                  <p>Deductible</p>
                  <p>
                    ${scenarioData.deductibleMet.toLocaleString()} / ${scenarioData.annualDeductible.toLocaleString()}
                  </p>
                </div>
                <progress aria-label="Deductible met" value={scenarioData.deductibleMet} max={scenarioData.annualDeductible} className="benefit-bar block h-2 w-full text-green-500" />
              </div>
              <div className="flex flex-col gap-1">
                <div className="flex justify-between">
                  <p>Out of Pocket Maximum</p>
                  <p>
                    ${scenarioData.outOfPocketSpent.toLocaleString()} / ${scenarioData.annualOutOfPocketMaximum.toLocaleString()}
                  </p>
                </div>
                <progress aria-label="Out-of-pocket spending" value={scenarioData.outOfPocketSpent} max={scenarioData.annualOutOfPocketMaximum} className="benefit-bar block h-2 w-full text-blue-400" />
              </div>
            </div>

            {/* Adjudication Button */}
          </article>
          {eobData == null && (
            <button onClick={() => fetchEobData()} className="p-2 bg-secondary text-page-text hover:bg-primary cursor-pointer">
              {isFetching ? "Processing..." : "Start Claim"}
            </button>
          )}
          {/* EOB */}
          {console.log(isFetching, eobData)}
          <article>{!isFetching && eobData && <ExplanationOfBenefits eobData={eobData} scenarioData={scenarioData} />}</article>
        </>
      )}
    </div>
  );
}

export default Scenario;
