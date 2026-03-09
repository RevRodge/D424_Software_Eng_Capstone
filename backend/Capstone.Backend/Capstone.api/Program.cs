using Microsoft.EntityFrameworkCore;
using Capstone.api.Data;
using Capstone.api.Services;
using Capstone.api.Reports;
using Capstone.api.Reports.Models;

var builder = WebApplication.CreateBuilder(args);

//add CORS for React testing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//DbContext service
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
//CRUD service for countries
builder.Services.AddScoped<CountryService>();
//report generation services
builder.Services.AddScoped<IReportGenerator<ReportResult<MarketReadinessReportRow>>, MarketReadinessReportGenerator>();
builder.Services.AddScoped<IReportGenerator<ReportResult<HighRiskMarketsReportRow>>, HighRiskMarketsReportGenerator>();

var app = builder.Build();

app.UseCors("AllowFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
