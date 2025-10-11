using System.IdentityModel.Tokens.Jwt;
using Apointa.Api;
using Apointa.Api.Database;
using Immediate.Handlers.Shared;
using Immediate.Validations.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
[assembly: Behaviors(
    typeof(ValidationBehavior<,>)
)]
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// builder.Services.AddSwaggerGen();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApointaApiHandlers();
builder.Services.AddApointaApiBehaviors();
builder.Services.AddHttpContextAccessor();

builder.Services.AddOpenApi();

builder.Services.AddAuthentication(options =>
    {   
       JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var domain = builder.Configuration["Auth0:Domain"] ?? throw new ArgumentNullException("Auth0:Domain");
        var audience = builder.Configuration["Auth0:Audience"] ?? throw new ArgumentNullException("Auth0:Audience");
        options.Authority = $"https://{domain}/";
        options.Audience = $"{audience}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = $"https://{builder.Configuration["Auth0:Domain"]}/",
            ValidateAudience = true,
            ValidAudience = $"{builder.Configuration["Auth0:Audience"]}",
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite("Data Source=Database/apointa.db");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opt =>
    {
        opt.Title = "Apointa API";
        opt.DarkMode = true;
        opt.Theme = ScalarTheme.Mars;
        opt.BaseServerUrl = "http://localhost:5248";
    });
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapApointaApiEndpoints();
// app.UseEndpoints(op => op.MapApointaApiEndpoints());

// app.MapGroup("/")
//     .DisableAntiforgery()
//     .MapApointaApiEndpoints();

app.Run();

