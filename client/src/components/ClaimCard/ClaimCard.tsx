import React from "react";
// Any typed temporarily, may delete this section
function ClaimCard({claim}: {claim: any}) {
  return (
    <div className="flex flex-col bg-accent">
      <h1>Hey {claim.firstName} here is your claim information</h1>
      <ul className="flex justify-between text-xs text-primary">
        <li>Occurred at: {claim.occurredAt}</li>
        <li>Created at: {claim.createdAt}</li>
      </ul>

      <ul>
        <li>
          Name: {claim.firstName} {claim.lastName}
        </li>
        <li>{claim.email}</li>
      </ul>
    </div>
  );
}

export default ClaimCard;
