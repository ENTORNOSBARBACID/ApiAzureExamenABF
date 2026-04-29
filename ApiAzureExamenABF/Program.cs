using ApiAzureExamenABF.Data;
using ApiAzureExamenABF.Helpers;
using ApiAzureExamenABF.Repositories;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddAzureClients(factory =>
{
    factory.AddSecretClient(builder.Configuration.GetSection("KeyVault"));
});

builder.Services.AddTransient<RepositoryUsuarios>();
builder.Services.AddTransient<RepositoryCubos>();
builder.Services.AddTransient<RepositoryPedidos>();

SecretClient clienteSecreto =
    builder.Services.BuildServiceProvider().GetService<SecretClient>();
KeyVaultSecret sqlconnectionsecret =
    await clienteSecreto.GetSecretAsync("secretsql");
string connectionString = sqlconnectionsecret.Value;

builder.Services.AddDbContext<CubosContext>(options =>
{
    options.UseSqlServer(connectionString);
});

KeyVaultSecret connectionStorage =
    await clienteSecreto.GetSecretAsync("secretstorageaccount");
string storageConnectionString = connectionStorage.Value;
builder.Services.AddSingleton(x => new BlobServiceClient(storageConnectionString));

KeyVaultSecret secretoAes = await clienteSecreto.GetSecretAsync("secrettokenkey");
HelperCifrado.Initialize(secretoAes.Value);

HelperActionOAuthService helper = new HelperActionOAuthService(builder.Configuration, clienteSecreto);
builder.Services.AddSingleton<HelperActionOAuthService>(helper);
builder.Services.AddAuthentication(helper.GetAuthenticationSchema()).AddJwtBearer(helper.GetJWtBearerOptions());
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
