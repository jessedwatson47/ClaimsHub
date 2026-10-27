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

    
}