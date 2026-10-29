using Microsoft.EntityFrameworkCore;
using server.Repositories;
using server.Interfaces;
using server.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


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
                        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
                    });
});
builder.Services.AddScoped<IClaimsRepository, ClaimsRepository>();
builder.Services.AddScoped<IClaimsService, ClaimsService>();
builder.Services.AddScoped<IPoliciesRepository, PoliciesRepository>();
builder.Services.AddScoped<IPoliciesService, PolicyService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("allowDev");
app.UseAuthorization();

app.MapControllers();

app.Run();
