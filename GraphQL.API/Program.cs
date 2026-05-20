using System.Text;
using GraphQL.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextPool<AppDbContext>(opt => opt.UseInMemoryDatabase("db"));

builder.Services.AddMemoryCache();

var signingKey =
    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Enumerable.Range(0, 32).Select(i => (char)i).ToArray()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
{
    opt.Audience = "api://graphql-api";
    opt.RequireHttpsMetadata = false;
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidAudience = "api://graphql-api",
        ValidIssuer = "https://localhost:5001",
        IssuerSigningKey =
            signingKey,

        ClockSkew = TimeSpan.Zero,
    };
});

builder.AddGraphQL()
    .AddTypes()
    .AddInMemorySubscriptions()
    .RegisterDbContextFactory<AppDbContext>()
    .AddFiltering()
    .AddSorting()
    .AddProjections()
    .AddAuthorization()
    .UseAutomaticPersistedOperationPipeline()
    .AddInMemoryOperationDocumentStorage();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

app.UseWebSockets();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);