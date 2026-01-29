using Microsoft.SemanticKernel;
using LocalRAG.Application.Interfaces;
using LocalRAG.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

var aiModelId = "llama3.2:1b";
var aiEndpoint = "http://localhost:11434/v1"; 
var apiKey = "ignore-me";

builder.Services.AddKernel()
    .AddOpenAIChatCompletion(
        modelId: aiModelId,
        apiKey: apiKey,
        endpoint: new Uri(aiEndpoint)
    );


builder.Services.AddScoped<IAIService, SemanticKernelService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();