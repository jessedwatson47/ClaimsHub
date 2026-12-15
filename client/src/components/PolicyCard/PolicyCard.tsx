import React from "react";
import type {Policy} from "../../types/policy";
// Any typed temporarily
function PolicyCard({policy, registration}: {policy: Policy; registration: any}) {
  return (
    <label className="border border-primary cursor-pointer">
      <input type="radio" value={policy.policyId} {...registration} className="sr-only peer" />
      <ul className="peer-checked:bg-red-500">
        <li>{policy.policyNumber}</li>
        <li>Deductible: {policy.annualDeductible}</li>
        <li>Out-of-Pocket Maximum: {policy.annualOutOfPocketMaximum}</li>
        <li>Coinsurance Rate: {policy.coinsuranceRate * 100}%</li>
      </ul>
    </label>
  );
}

export default PolicyCard;
