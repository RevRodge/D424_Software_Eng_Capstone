using Capstone.api.Auth;
using Capstone.api.Data;
using Capstone.api.Models;
using Capstone.api.Reports;
using Capstone.api.Reports.Models;
using Capstone.api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

//add CORS for React testing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173",
            "https://student-repos-drog208-d424-software.vercel.app/")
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
builder.Services.AddScoped<JwtService>();

//report generation services
builder.Services.AddScoped<IReportGenerator<ReportResult<MarketReadinessReportRow>>, MarketReadinessReportGenerator>();
builder.Services.AddScoped<IReportGenerator<ReportResult<HighRiskMarketsReportRow>>, HighRiskMarketsReportGenerator>();

// SECURITY: configures JWT authentication for API operations modifying data
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is not configured.");

//Console.WriteLine($"JWT key loaded: {!string.IsNullOrWhiteSpace(jwtKey)}");

var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();
//trying to migrate to render
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    //adding seed data to db
    if (!db.Countries.Any())
    {
        db.Countries.AddRange(
            new Country { Code = "US", Name = "United States", Region = "North America", Population = 331000000, Gdp = 23000000000000, ReadinessScore = 85, RiskLevel = "Low", Status = "Active", Notes = "" },
            new Country { Code = "DE", Name = "Germany", Region = "Europe", Population = 83000000, Gdp = 4200000000000, ReadinessScore = 80, RiskLevel = "Low", Status = "Active", Notes = "" },
            new Country { Code = "CA", Name = "Canada", Region = "North America", Population = 40000000, Gdp = 2100000000000, ReadinessScore = 70, RiskLevel = "Low", Status = "Shortlisted", Notes = "" },
            new Country { Code = "JP", Name = "Japan", Region = "Asia", Population = 125000000, Gdp = 5000000000000, ReadinessScore = 78, RiskLevel = "Medium", Status = "Active", Notes = "" }
        );

        db.SaveChanges();
    }
}

app.UseCors("AllowFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}


//enables authetication and authorization middleware in request pipeline
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
