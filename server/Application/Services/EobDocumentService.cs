
using server.Interfaces;
using server.Result;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using server.Entities;

namespace server.Sevices;
public class EobDocumentService : IEobDocumentService
{
    private readonly IScenariosRepository _scenarioRepository;
    private readonly IAdjudicationService _adjudicationService;
    public EobDocumentService(IScenariosRepository scenarioRepository, IAdjudicationService adjudicationService)
    {
        _scenarioRepository = scenarioRepository;
        _adjudicationService = adjudicationService;
    }
    public async Task<byte[]?> GenerateEobPdfAsync(int id)
    {
        var scenario = await _scenarioRepository.GetByIdAsync(id);
        if (scenario is null) return null;
        
        var result = await _adjudicationService.Calculate(scenario);
       
        var model = new EobModel
        {
            EobId = "CH-000123",
            DocumentDate = DateTime.Now,
            ServiceDate = scenario.OccurredAt,
            Member = new Member{ Name = scenario.FirstName + " " + scenario.LastName, Email = scenario.Email },
            Outcome = result.Outcome,
            BilledAmount = scenario.BilledAmount,
            AllowedAmount = scenario.AllowedAmount,
            AppliedToDeductible = result.AppliedToDeductible,
            AnnualDeductible = scenario.Policy.AnnualDeductible,
            DeductibleMet = scenario.DeductibleMet + result.AppliedToDeductible,
            Coinsurance = result.MemberCoinsurance,
            MemberResponsibility = result.MemberPayment,
            PlanPays = result.InsurerPayment,
            OutOfPocketSpent = result.OutOfPocketSpent,
            AnnualOutOfPocketMaximum = scenario.Policy.AnnualOutOfPocketMaximum
        };
        var document = new EobDocument(model);

        return document.GeneratePdf();
    }
    
}