using server.Services;
using server.Entities;
using server.Result;
using server.Interfaces;
using NSubstitute;
namespace server.Tests;

public class UnitTest1
{
    private readonly Policy StandardPolicy = new Policy("Standard", new DateTime(2026, 01, 01), new DateTime(2026, 12, 31), 2250, 5000, 0.2M); // Maps to A101
    private readonly Policy LowDeductiblePolicy = new Policy("Low Deductible", new DateTime(2025, 01, 01), new DateTime(2025, 12, 31), 1000, 4000, 0.2M); // Maps to B202

    #region Core 5 Scenario Tests
    [Fact]
    public async Task Calculate_BelowDeductible_MemberPaysAllowedAmount()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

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
            Policy = StandardPolicy                                         // Object initializer to set the policy inside the Scenario object instance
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
    public async Task Calculate_CrossingDeductible_AppliesDeductibleAndCoinsurance()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Crossing deductible test",                             // ScenarioTitle
            "Member satisfies deductible in this claim",            // ScenarioDescription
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
            Policy = StandardPolicy                                         // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(600, result.MemberPayment);
        Assert.Equal(400, result.InsurerPayment);
        Assert.Equal(500, result.AppliedToDeductible);
        Assert.Equal(100, result.MemberCoinsurance);
        Assert.Equal(1750 + 600, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.DeductibleReached, result.Outcome.Outcome);
    }

    [Fact]
    public async Task Calculate_DeductibleAlreadyMet_AppliesCoinsurance()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Deductible already met test",                          // ScenarioTitle
            "Member has already satisfied their annual deductible", // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2025, 06, 15),                             // OccuredAt
            1500,                                                   // BilledAmount
            1000,                                                   // AllowedAmount
            1000,                                                   // DeductibleMet
            1200,                                                   // OutOfPocketSpent
            -2                                                      // PolicyId
        )
        {
            Policy = LowDeductiblePolicy                                         // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(200, result.MemberPayment);
        Assert.Equal(800, result.InsurerPayment);
        Assert.Equal(0, result.AppliedToDeductible);
        Assert.Equal(200, result.MemberCoinsurance);
        Assert.Equal(1200 + 200, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.DeductibleAlreadyMet, result.Outcome.Outcome);
    }

    [Fact]
    public async Task Calculate_CrossingOutOfPocketMaximum_CapsMemberPayment()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Out-of-pocket maximum test",                                   // ScenarioTitle
            "Member crosses their annual out of pocket maximum",            // ScenarioDescription
            "Test",                                                         // FirstName
            "Test",                                                         // LastName
            "Test@Test.com",                                                // Email
            new DateTime(2025, 06, 15),                                     // OccuredAt
            2800,                                                           // BilledAmount
            2000,                                                           // AllowedAmount
            1000,                                                           // DeductibleMet
            3950,                                                           // OutOfPocketSpent
            -2                                                              // PolicyId
        )
        {
            Policy = LowDeductiblePolicy                                           // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(50, result.MemberPayment);
        Assert.Equal(1950, result.InsurerPayment);
        Assert.Equal(0, result.AppliedToDeductible);
        Assert.Equal(50, result.MemberCoinsurance);
        Assert.Equal(3950 + 50, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.OutOfPocketMaximumReached, result.Outcome.Outcome);
    }

    [Fact]
    public async Task Calculate_OutsideCoveragePeriod_RejectsClaim()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Outside coverage period test",                         // ScenarioTitle
            "Claim falls outside coverage date range",              // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2026, 06, 15),                             // OccuredAt
            1500,                                                   // BilledAmount
            1000,                                                   // AllowedAmount
            1000,                                                   // DeductibleMet
            1200,                                                   // OutOfPocketSpent
            -2                                                      // PolicyId
        )
        {
            Policy = LowDeductiblePolicy                                           // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        // When a claim is rejected all values are defaulted to 0
        Assert.Equal(0, result.MemberPayment);
        Assert.Equal(0, result.InsurerPayment);
        Assert.Equal(0, result.AppliedToDeductible);
        Assert.Equal(0, result.MemberCoinsurance);
        Assert.Equal(0, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.OutsideCoveragePeriod, result.Outcome.Outcome);
    }
    #endregion

    #region Edge Cases
    [Fact]
    public async Task Calculate_OutOfPocketMaximumReached_PlanPaysAllowedAmount()
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Outside coverage period test",                         // ScenarioTitle
            "Claim falls outside coverage date range",              // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2025, 06, 15),                             // OccuredAt
            1500,                                                   // BilledAmount
            1000,                                                   // AllowedAmount
            1000,                                                   // DeductibleMet
            4000,                                                   // OutOfPocketSpent
            -2                                                      // PolicyId
        )
        {
            Policy = LowDeductiblePolicy                                           // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        // When a claim is rejected all values are defaulted to 0
        Assert.Equal(0, result.MemberPayment);
        Assert.Equal(1000, result.InsurerPayment);
        Assert.Equal(0, result.AppliedToDeductible);
        Assert.Equal(0, result.MemberCoinsurance);
        Assert.Equal(4000, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.OutOfPocketMaximumReached, result.Outcome.Outcome);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2250, 2250)]
    [InlineData(2250, 5000)]
    public async Task Calculate_ZeroAllowedAmount_PreservesAccumulators(int deductibleMet, int outOfPocketSpent)
    {
        // Arrange
        var service = new AdjudicationService(Substitute.For<IScenariosRepository>());

        var scenario = new Scenario 
        (
            "Allowed amount 0 test",                         // ScenarioTitle
            "Claim falls outside coverage date range",              // ScenarioDescription
            "Test",                                                 // FirstName
            "Test",                                                 // LastName
            "Test@Test.com",                                        // Email
            new DateTime(2026, 06, 15),                             // OccuredAt
            1500,                                                   // BilledAmount
            0,                                                   // AllowedAmount
            deductibleMet,                                                   // DeductibleMet
            outOfPocketSpent,                                                   // OutOfPocketSpent
            -1                                                      // PolicyId
        )
        {
            Policy = StandardPolicy                                           // Object initializer to set the policy inside the Scenario object instance
        };
        
        // Act
        var result = await service.Calculate(scenario);

        // Assert
        Assert.Equal(0, result.MemberPayment);
        Assert.Equal(0, result.InsurerPayment);
        Assert.Equal(deductibleMet, deductibleMet + result.AppliedToDeductible);
        Assert.Equal(0, result.MemberCoinsurance);
        Assert.Equal(outOfPocketSpent, result.OutOfPocketSpent);
        Assert.Equal(AdjudicationOutcome.Outcomes.NoEligibleCosts, result.Outcome.Outcome);
    }
    #endregion
}
