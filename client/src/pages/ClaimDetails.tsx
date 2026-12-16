import {useEffect, useState} from "react";
import ClaimCard from "../components/ClaimCard/ClaimCard";
const dbUrl = import.meta.env.VITE_API_URL;

function ClaimDetails() {
  const [claimData, setClaimData] = useState(null);
  useEffect(() => {
    const fetchClaimData = async () => {
      try {
        const res = await fetch(`${dbUrl}/claim/1`, {
          method: "GET",
        });
        if (res.ok) {
          const data = await res.json();
          setClaimData(data);
        }
      } catch (e) {
        console.log(e);
      }
    };

    fetchClaimData();
  }, []);

  console.log(claimData);
  return (
    <div>
      <h1>Claim Details</h1>
      {claimData == null ? "Loading..." : <ClaimCard claim={claimData} />}
    </div>
  );
}

export default ClaimDetails;
