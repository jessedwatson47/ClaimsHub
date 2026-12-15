import React from "react";
import type {ScenarioSummaryDto} from "../../types/scenario";
import {ChevronRight24Filled} from "@fluentui/react-icons";
function ScenarioSummaryCard({scenario}: {scenario: ScenarioSummaryDto}) {
  return (
    <div className="w-full border border-zinc-300 rounded-lg p-2 cursor-pointer hover:border-primary">
      <div>
        <div className="flex justify-between">
          <div>
            <h3 className="uppercase text-sm text-page-text/75 font-medium">Policy {scenario.policyNumber}</h3>

            <h2 className="text-xl font-bold">{scenario.scenarioTitle}</h2>
          </div>
          <ChevronRight24Filled aria-label="Chevron Right" />
        </div>
        <div className="flex flex-col gap-1">
          <p className="font-medium flex justify-between">
            Deductible
            <span>
              ${scenario.deductibleMet.toLocaleString()} / ${scenario.annualDeductible.toLocaleString()}
            </span>
          </p>
          <progress aria-label="Deductible met" value={scenario.deductibleMet} max={scenario.annualDeductible} className="benefit-bar block h-2 w-full text-green-500" />
        </div>
        <div className="flex flex-col gap-1">
          <p className="font-medium flex justify-between">
            Out-of-pocket spent{" "}
            <span>
              ${scenario.outOfPocketSpent.toLocaleString()} / ${scenario.annualOutOfPocketMaximum.toLocaleString()}
            </span>
          </p>
          <progress aria-label="Out-of-pocket spending" value={scenario.outOfPocketSpent} max={scenario.annualOutOfPocketMaximum} className="benefit-bar block h-2 w-full text-blue-400" />
        </div>
        {/* Separator */}
        <div className="w-full h-[0.5px] bg-zinc-300 mt-2 mb-2"></div>
        <div className="flex justify-between text-lg">
          <p>
            Billed <span className="font-medium">${scenario.billedAmount.toLocaleString()}</span>
          </p>{" "}
          <p>
            Allowed <span className="font-medium">${scenario.allowedAmount.toLocaleString()}</span>
          </p>
        </div>
      </div>
    </div>
  );
}

export default ScenarioSummaryCard;
