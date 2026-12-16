using Microsoft.EntityFrameworkCore;
using server.Repositories;
using server.Interfaces;
using server.Services;
using server.Entities;
using QuestPDF.Infrastructure;
using server.Sevices;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
QuestPDF.Settings.License = LicenseType.Evaluation;

// Add services to the container.
// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Enable dev CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "allowDev",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
                    });
});

// Enable session state
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20); // Default
    options.Cookie.Name = ".ClaimsHub.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DI

builder.Services.AddScoped<IClaimsRepository, ClaimsRepository>();
builder.Services.AddScoped<IClaimsService, ClaimsService>();

builder.Services.AddScoped<IPoliciesRepository, PoliciesRepository>();
builder.Services.AddScoped<IPoliciesService, PolicyService>();

builder.Services.AddScoped<IScenariosRepository, ScenarioRepository>();
builder.Services.AddScoped<IScenariosService, ScenarioService>();

builder.Services.AddScoped<IAdjudicationService, AdjudicationService>();
builder.Services.AddScoped<IEobDocumentService, EobDocumentService>();

builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

var app = builder.Build();
// Configure exception handler
app.UseExceptionHandler();
app.UseStatusCodePages();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseCors("allowDev");
app.UseAuthorization();
app.UseSession();
app.MapControllers();

app.Run();
