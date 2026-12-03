using server.Services;
using server.Entities;
using server.Result;
namespace server.Tests;

public class UnitTest1
{
    private readonly Policy A101 = new Policy("A101", new DateTime(2026, 01, 01), new DateTime(2026, 12, 31), 2250, 5000, 0.2M);
    private readonly Policy B202 = new Policy("B202", new DateTime(2025, 01, 01), new DateTime(2026, 12, 31), 1000, 4000, 0.2M);

    [Fact]
    public async Task Calculate_BelowDeductible_MemberPaysAllowedAmount()
    {
        // Arrange
        var service = new AdjudicationService();

        var scenario = new Scenario 
        (
            "Below deductible test",                                // ScenarioTitle
            "Member has not satisfied their annual deductible",     // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2026, 06, 15),                             // OccuredAt
            900,                                                    // BilledAmount
            600,                                                    // AllowedAmount
            0,                                                      // DeductibleMet
            0,                                                      // OutOfPocketSpent
            -1                                                      // PolicyId
        )
        {
            Policy = A101                                         // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(600, result.MemberPayment);
        Assert.Equal(0, result.InsurerPayment);
        Assert.Equal(600, result.AppliedToDeductible);
        Assert.Equal(0, result.MemberCoinsurance);
        Assert.Equal(600, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.BelowDeductible, result.Outcome.Outcome);
    }

     [Fact]
    public async Task Calculate_CrossingDeductible_MemberPaysAllowedAmount()
    {
        // Arrange
        var service = new AdjudicationService();

        var scenario = new Scenario 
        (
            "Below deductible test",                                // ScenarioTitle
            "Member has not satisfied their annual deductible",     // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2026, 06, 15),                             // OccuredAt
            1500,                                                   // BilledAmount
            1000,                                                   // AllowedAmount
            1750,                                                   // DeductibleMet
            1750,                                                   // OutOfPocketSpent
            -1                                                      // PolicyId
        )
        {
            Policy = A101                                         // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(600, result.MemberPayment);
        Assert.Equal(400, result.InsurerPayment);
        Assert.Equal(600, result.AppliedToDeductible);
        Assert.Equal(100, result.MemberCoinsurance);
        Assert.Equal(600, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.DeductibleReached, result.Outcome.Outcome);
    }
}
