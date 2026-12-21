using System.Text;
using System.Text.Json.Serialization;
using JobTrack.Api.Data;
using JobTrack.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Fail fast with a clear message if the secret key is missing or too short
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing. Set it with: dotnet user-secrets set \"Jwt:Key\" \"...\"");
if (jwtKey.Length < 32)
{
    throw new InvalidOperationException("Jwt:Key must be at least 32 characters long.");
}

// ---------- Services (dependency injection) ----------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITokenService, TokenService>();

// Resume matching: use Azure OpenAI if it's configured, otherwise the free keyword matcher
var aiSection = builder.Configuration.GetSection(AzureOpenAiOptions.SectionName);
builder.Services.Configure<AzureOpenAiOptions>(aiSection);
var aiOptions = aiSection.Get<AzureOpenAiOptions>() ?? new AzureOpenAiOptions();

if (aiOptions.IsConfigured)
{
    // AddHttpClient gives the class a managed HttpClient (avoids socket exhaustion)
    builder.Services.AddHttpClient<IResumeMatcher, AzureOpenAiResumeMatcher>(client =>
        client.Timeout = TimeSpan.FromSeconds(60));
}
else
{
    builder.Services.AddSingleton<IResumeMatcher, KeywordResumeMatcher>();
}

// CORS: allow the Angular app (a different origin, http://localhost:4200) to call this API from the browser
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;    // Keep claim names as-is ("sub", "email")
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ---------- Request pipeline (middleware) ----------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    // Locally we run on plain http://localhost:5080; in production, force HTTPS
    app.UseHttpsRedirection();
}

app.Logger.LogInformation("Resume matching engine: {Engine}",
    aiOptions.IsConfigured ? AzureOpenAiResumeMatcher.EngineName : KeywordResumeMatcher.EngineName);

app.UseCors();              // 0. Allow the Angular origin (must run before auth)
app.UseAuthentication();    // 1. Who are you? (reads and validates the token)
app.UseAuthorization();     // 2. Are you allowed? (checks [Authorize])
app.MapControllers();

app.Run();
