
using server.Interfaces;
using server.Result;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using server.Entities;

namespace server.Sevices;
public class EobDocumentService : IEobDocumentService
{
    public byte[] GenerateEobPdf(AdjudicationResult result, Scenario scenario)
    {
        var model = new EobModel
        {
            EobId = "CH-000123",
            DocumentDate = DateTime.Now,
            ServiceDate = scenario.OccurredAt,
            Member = new Member{ Name = scenario.FirstName + " " + scenario.LastName, Email = scenario.Email },
            Status = "Adjudicated",
            BilledAmount = scenario.BilledAmount,
            AllowedAmount = scenario.AllowedAmount,
            AppliedToDeductible = result.AppliedToDeductible,
            AnnualDeductible = scenario.Policy.AnnualDeductible,
            DeductibleMet = scenario.DeductibleMet + result.AppliedToDeductible,
            Coinsurance = result.MemberCoinsurance,
            MemberResponsibility = result.MemberPayment,
            PlanPays = result.InsurerPayment,
            OutOfPocketSpent = result.OutOfPocketSpent,
            AnnualOutOfPocketMaximum = scenario.Policy.AnnualOutOfPocketMaximum,
            Summary = result.Summary,
        };
        var document = new EobDocument(model);

        return document.GeneratePdf();
    }
    
}