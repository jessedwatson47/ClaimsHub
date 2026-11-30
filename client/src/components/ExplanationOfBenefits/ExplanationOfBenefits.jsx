function ExplanationOfBenefits({eobData}) {
  return (
    <div>
      <h1>EOB</h1>
      {eobData.appliedToDeductible}
      {eobData.insurerPayment}
      {eobData.memberCoinsurance}
      {eobData.memberPayment}
    </div>
  );
}

export default ExplanationOfBenefits;
