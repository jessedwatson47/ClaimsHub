import React from "react";

function ScenarioSummaryCard({scenario}) {
  return (
    <div>
      <h2>{scenario.title}</h2>
      <p>{scenario.description}</p>
      <ul>
        <li>Policy: {scenario.policyNumber}</li>
        <li>
          Deductible: {scenario.deductibleMet} / {scenario.annualDeductible}
        </li>
        <li>Billed Amount: {scenario.billedAmount}</li>
        <li>Allowed Amount: {scenario.allowedAmount}</li>
      </ul>
    </div>
  );
}

export default ScenarioSummaryCard;
