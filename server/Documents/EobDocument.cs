using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using server.Result;
public class EobDocument : IDocument
{
    public EobModel Model { get; }

    public EobDocument(EobModel model)
    {
        Model = model;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
    public DocumentSettings GetSettings() => DocumentSettings.Default;

    public void Compose(IDocumentContainer container)
    {
        container
            .Page(page =>
            {
                page.Margin(50);
            
                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
    }

     void ComposeHeader(IContainer container)
    {
               
 container.Background("#33658A").Padding(10).Row(row =>
        {
            row.ConstantItem(30).Svg("assets/chlogo.svg");
            row.Spacing(5);
            row.RelativeItem().AlignMiddle().Text("ClaimsHub").FontSize(20).SemiBold().FontColor(Colors.White);
            row.RelativeItem().AlignMiddle().Text($"Reference #{Model.EobId}").FontSize(8).Bold().AlignEnd().FontColor(Colors.White);
            });
           
    }

    void ComposeFooter(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            column.Item().Text("This Explanation of Benefits (EOB) is not a bill. It summarizes how your claim was processed under your insurance plan.").Light().FontSize(8);
            column.Item().Row(row =>
            {
                row.RelativeItem().Text("ClaimsHub").Light().FontSize(8).AlignStart();
                row.RelativeItem().Text(x =>
                {
                    x.AlignEnd();
                    x.Span("Page ").FontSize(8).Light();
                    x.CurrentPageNumber().FontSize(8).Light();
                    x.Span(" / ").FontSize(8).Light();
                    x.TotalPages().FontSize(8).Light();
                });
            });
        });
    }

    void ComposeClaimInformation(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);
                column.Item().Text("Explanation of Benefits").Bold().FontSize(20);
                column.Item().Text("THIS IS NOT A BILL").Light();
                
        

            column.Item().Row(row =>
            {
                row.RelativeItem().Column(column =>
            {
                column.Item().Text("Member").FontSize(10).Light();
                column.Item().Text(Model.Member.Name);
            });
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("Email").FontSize(10).Light();
                column.Item().Text(Model.Member.Email);
            });
            });

            column.Item().Row(row =>
            {
                row.RelativeItem().Column(column =>
            {
                column.Item().Text("Date of service").FontSize(10).Light();
                column.Item().Text($"{Model.ServiceDate:d}");
            });
              row.RelativeItem().Column(column =>
            {
                column.Item().Text("Status").FontSize(10).Light();
                column.Item().Text(Model.Outcome.Outcome != AdjudicationOutcome.Outcomes.OutsideCoveragePeriod ? "Adjudicated" : "Rejected");
            });
            }
            );
            });
        
 
    }

    void ComposeContent(IContainer container)
    {
        container.PaddingVertical(10).Column(column =>
        {
            column.Spacing(24);

            column.Item().Element(ComposeClaimInformation);
            column.Item().Element(ComposeResponsibility);

            column.Item().Element(ComposeTable);
            column.Item().Element(ComposeAnnualMaximums);
            column.Item().Element(ComposeSummary);
        });
    }

    void ComposeTable(IContainer container)
    {
        container
            .Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Billed amount").AlignStart();
                    row.RelativeItem().Text($"{Model.BilledAmount:C2}").AlignEnd();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
                 column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Adjusted amount").AlignStart();
                    row.RelativeItem().Text($"{(Model.BilledAmount - Model.AllowedAmount):C2}").AlignEnd();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Allowed amount").AlignStart();
                    row.RelativeItem().Text($"{Model.AllowedAmount:C2}").AlignEnd();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Deductible applied").AlignStart();
                    row.RelativeItem().Text($"{Model.AppliedToDeductible:C2}").AlignEnd();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
                 column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Member coinsurance after limit").AlignStart();
                    row.RelativeItem().Text($"{Model.Coinsurance:C2}").AlignEnd();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
                 column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Plan pays").AlignStart().Bold();
                    row.RelativeItem().Text($"{Model.PlanPays:C2}").AlignEnd().Bold();
                    column.Item().PaddingVertical(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });
               
            });
    }

    void ComposeResponsibility(IContainer container)
    {
        container.Background("#d6d6b1").CornerRadius(6).Padding(10).Column(column =>
        {
            column.Spacing(5);
            column.Item().Text("YOUR RESPONSIBILITY").FontSize(8);
            column.Item().Text($"{Model.MemberResponsibility:C2}").FontSize(20);
        });
    }
    
    void ComposeAnnualMaximums(IContainer container)
    {
         container.Column(column =>
        {
            column.Item().Text("Annual deductible").SemiBold();
            column.Item().Text($"{Model.DeductibleMet:C2} / {Model.AnnualDeductible:C2}");
            column.Item().Row(row =>
            {
                column.Spacing(4);
                var deductibleProgress = (float) (Model.DeductibleMet / Model.AnnualDeductible);
                row.RelativeItem(Math.Clamp(deductibleProgress, 0, 1)).Background("#8ac4ff").Height(1);
                row.RelativeItem().Background(Colors.Grey.Lighten3).Height(8);
            });
            column.Item().Text("Annual out-of-pocket maximum").SemiBold();
            column.Item().Text($"{Model.OutOfPocketSpent:C2} / {Model.AnnualOutOfPocketMaximum:C2}");
            column.Item().Row(row =>
            {
                column.Spacing(4);
                var outOfPocketProgress = (float) (Model.OutOfPocketSpent / Model.AnnualOutOfPocketMaximum);
                row.RelativeItem(Math.Clamp(outOfPocketProgress, 0, 1)).Background("#8ac4ff").Height(1);
                row.RelativeItem().Background(Colors.Grey.Lighten3).Height(8);
            });
        });
        
            
        
    }

    void ComposeSummary(IContainer container)
    {
         container.Background("#8ac4ff").CornerRadius(6).Padding(10).Column(column =>
        {
            column.Spacing(5);
            column.Item().Text("INFORMATION").FontSize(8);
            column.Item().Text($"{Model.Outcome.Summary}");
        });
    }
}
