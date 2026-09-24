using Microsoft.SemanticKernel;
using IncidentIQ.Core.Configuration;
using IncidentIQ.Core.Interfaces;
using IncidentIQ.Infrastructure.AI.Services;
using IncidentIQ.Infrastructure.AI.Plugins;
using IncidentIQ.Infrastructure.AI.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<AzureOpenAIOptions>(builder.Configuration.GetSection("AzureOpenAI"));
builder.Services.Configure<AIOptions>(builder.Configuration.GetSection("AI"));

AzureOpenAIOptions azureOpenAIOptions = new();
builder.Configuration.GetSection("AzureOpenAI").Bind(azureOpenAIOptions);

builder.Services.AddKernel().Plugins
                .AddFromType<StatisticsPlugin>()
                .AddFromType<SearchReportsPlugin>()
                .AddFromType<PredictIncidentsPlugin>();

builder.Services.AddAzureOpenAIChatCompletion(deploymentName: azureOpenAIOptions.DeploymentName ?? string.Empty, 
                                                endpoint: azureOpenAIOptions.Endpoint ?? string.Empty, 
                                                apiKey: azureOpenAIOptions.ApiKey ?? string.Empty);

builder.Services.AddSingleton<IConversationStore, InMemoryConversationStore>();
builder.Services.AddScoped<IAIService, AIService>();

var app = builder.Build();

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
