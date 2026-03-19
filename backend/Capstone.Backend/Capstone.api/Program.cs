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
            "https://student-repos-drog208-d424-software.vercel.app")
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

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("DefaultConnection is not configured.");
}

Console.WriteLine($"ENV: {builder.Environment.EnvironmentName}");
Console.WriteLine($"ConnStr: {builder.Configuration.GetConnectionString("DefaultConnection")}");

//trying to migrate to render
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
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
