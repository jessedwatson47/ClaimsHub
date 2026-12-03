using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using server.Entities;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Claim> Claims { get; set; }
    public DbSet<Policy> Policies { get; set; }
    public DbSet<Scenario> Scenarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seeding
        modelBuilder.Entity<Policy>()
            .HasData(
                new Policy("A101", new DateTime(2026, 1, 1, 00, 00, 00, DateTimeKind.Utc), new DateTime(2027, 1, 1, 00, 00, 00, DateTimeKind.Utc), 2250, 5000, 0.20m) { PolicyId = -1 },
                new Policy("B202", new DateTime(2025, 1, 1, 00, 00, 00, DateTimeKind.Utc), new DateTime(2026, 1, 1, 00, 00, 00, DateTimeKind.Utc), 1000, 4000, 0.20m) { PolicyId = -2 }
                
            );

        modelBuilder.Entity<Scenario>()
            .HasData(
                new Scenario("Below deductible", "Case where the member is below thh deductible threshold.", "Kermit", "Dafrog", "crazyfrog25@example.com", new DateTime(2026, 06, 15, 14, 00, 00, DateTimeKind.Utc), 900, 600, 0, 0, -1) { ScenarioId = 1},
                new Scenario("Exceeding deductible", "Case where the member is crossing the deductible threshold.", "Isaiah", "Rashad", "bigfan47@example.com", new DateTime(2026, 06, 15, 14, 00, 00, DateTimeKind.Utc), 1500, 1000, 1750, 1750, -1) { ScenarioId = 2},
                new Scenario("Deductible already met", "Case where the member has already met the deductible.", "Mezi", "Koning", "kingmezi@example.com", new DateTime(2025, 06, 15, 14, 00, 00, DateTimeKind.Utc), 1500, 1000, 1000, 1200, -2) { ScenarioId = 3},
                new Scenario("Near out-of-pocket maximum", "Case where the member is near crossing the out-of-pocket maximum threshold.", "Aaron", "Piscitello", "smallfish99@example.com", new DateTime(2025, 06, 15, 14, 00, 00, DateTimeKind.Utc), 2800, 2000, 1000, 3950, -2) { ScenarioId = 4},
                new Scenario("Policy expired", "Case where the members claim falls outside policy date range.", "Bart", "Salmone", "salmonman1992@example.com", new DateTime(2026, 06, 15, 14, 00, 00, DateTimeKind.Utc), 1500, 1000, 1000, 1200, -2) { ScenarioId = 5}
            );
        
        // Relationships

        modelBuilder.Entity<Policy>()
            .HasMany(e => e.Claims)
            .WithOne(c => c.Policy)
            .HasForeignKey(c => c.PolicyId)
            .IsRequired();


        modelBuilder.Entity<Scenario>()
            .HasOne(s => s.Policy)
            .WithMany()
            .HasForeignKey(s => s.PolicyId);   

        // Precision
        modelBuilder.Entity<Claim>().Property(c => c.BilledAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Claim>().Property(c => c.AllowedAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Policy>().Property(p => p.CoinsuranceRate).HasPrecision(5,4);
        modelBuilder.Entity<Policy>().Property(p => p.AnnualDeductible).HasPrecision(18, 2);
        modelBuilder.Entity<Policy>().Property(p => p.AnnualOutOfPocketMaximum).HasPrecision(18, 2);
        
        modelBuilder.Entity<Scenario>().Property(s => s.BilledAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Scenario>().Property(s => s.AllowedAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Scenario>().Property(s => s.DeductibleMet).HasPrecision(18, 2);
        modelBuilder.Entity<Scenario>().Property(s => s.OutOfPocketSpent).HasPrecision(18, 2);
        

    }

    
}