import {Checkmark16Regular} from "@fluentui/react-icons";
import {Info24Regular} from "@fluentui/react-icons";
import {ArrowDownload16Regular} from "@fluentui/react-icons";
import {useParams} from "react-router";
const dbUrl = import.meta.env.VITE_API_URL;

function ExplanationOfBenefits({eobData, scenarioData}) {
  const params = useParams();
  const downloadPdf = async () => {
    try {
      var res = await fetch(`${dbUrl}/scenario/${params.scenarioId}/eob/pdf`);
      var data = await res.blob();
      var pdf = new Blob([data], {type: "application/pdf"});
      const fileUrl = URL.createObjectURL(pdf);
      window.open(fileUrl, "_blank");
      setTimeout(() => URL.revokeObjectURL(fileUrl), 10000);
    } catch (e) {
      console.error(e);
    }
  };
  return (
    <div className="flex flex-col gap-1 bg-zinc-800/5 rounded-lg p-4 border border-zinc-300">
      <div>
        <div className="flex justify-between">
          <h2 className="font-bold text-xl">Explanation of Benefits</h2>{" "}
          <p className="bg-green-500/50 py-1 px-2 text-xs font-medium rounded-lg">
            <Checkmark16Regular aria-label="Checkmark" />
            Adjudicated
          </p>
        </div>
        <p>EOB ID: XXXXXXXX</p>
      </div>
      {/* EOB Breakdown Table */}
      <div className="bg-white rounded-lg border border-zinc-300 overflow-hidden">
        <table className="w-full border-collapse">
          <tbody className="divide-y divide-zinc-300">
            <tr>
              <td className="text-left py-1.5 px-3">Billed Amount</td>
              <td className="text-right py-1.5 px-3">${scenarioData.billedAmount.toLocaleString()}</td>
            </tr>
            <tr>
              <td className="text-left py-1 px-3">Allowed Amount</td>
              <td className="text-right py-1.5 px-3">${scenarioData.allowedAmount.toLocaleString()}</td>
            </tr>
            <tr className="bg-green-500/20">
              <td className="text-left py-1.5 px-3">Deductible Applied</td>
              <td className="text-right py-1.5 px-3">${eobData.appliedToDeductible.toLocaleString()}</td>
            </tr>
            <tr>
              <td className="text-left py-1.5 px-3">Coinsurance</td>
              <td className="text-right py-1.5 px-3">${eobData.memberCoinsurance.toLocaleString()}</td>
            </tr>
            <tr className="bg-zinc-100 font-bold">
              <td className="text-left py-1.5 px-3">Member Responsibility</td>
              <td className="text-right py-1.5 px-3">${eobData.memberPayment.toLocaleString()}</td>
            </tr>
            <tr>
              <td className="text-left py-1.5 px-3">Plan Pays</td>
              <td className="text-right py-1.5 px-3">${eobData.insurerPayment.toLocaleString()}</td>
            </tr>
          </tbody>
        </table>
      </div>
      {/* Separator */}
      <div className="h-[0.5px] w-full bg-zinc-300 mb-4 mt-4"></div>
      {/* Additional Scenario Info */}
      {/* This will show an important fact pertaining to each scenario depending on scenarioId */}
      <div className="flex flex-col items-center gap-4">
        {scenarioData.scenarioId == 4 && (
          <>
            <p className="text-sm">
              <span className="font-semibold">Out-of-Pocket Max Progress:</span>{" "}
              <span className="bg-green-500/20 p-1 rounded-lg font-medium">
                ${(scenarioData.outOfPocketSpent + eobData.memberPayment).toLocaleString()} / ${scenarioData.policy.annualOutOfPocketMaximum.toLocaleString()}
              </span>{" "}
              reached after this claim.
            </p>
            {/* Info Box */}
            <div className="bg-secondary/40 w-full rounded-lg p-2 flex justify-between gap-2">
              <Info24Regular aria-label="Info" className="text-primary shrink-0" />
              <p className="text-pretty text-sm">Because the member is near the out-of-pocket maximum, the plan covers nearly all remaining eligible costs after the final deductible amount.</p>
            </div>
          </>
        )}
      </div>

      {/* Buttons */}
      <div className="flex justify-between gap-4 mt-4">
        <button onClick={() => downloadPdf()} className="bg-secondary py-2 px-6 font-semibold text-sm rounded-lg flex-1 flex gap-1 justify-between whitespace-nowrap items-center">
          <ArrowDownload16Regular aria-label="Arrow Download" className="shrink-0" />
          Download PDF
        </button>
        <button className="border border-secondary py-2 px-6 font-semibold text-sm rounded-lg flex-1 whitespace-nowrap">Start New Claim</button>
      </div>
    </div>
  );
}

export default ExplanationOfBenefits;
