using Microsoft.SemanticKernel;
using LocalRAG.Application.Interfaces;
using LocalRAG.Application.Services;
using LocalRAG.Infrastructure.Services;
using LocalRAG.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using LocalRAG.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, o => o.UseVector()));

var aiModelId = "llama3.2:1b";
var aiEndpoint = "http://localhost:11434/v1"; 
var apiKey = "ignore-me";

builder.Services.AddKernel()
    .AddOpenAIChatCompletion(
        modelId: aiModelId,
        apiKey: apiKey,
        endpoint: new Uri(aiEndpoint)
    )
#pragma warning disable SKEXP0010
    .AddOpenAITextEmbeddingGeneration(
        modelId: "nomic-embed-text",
        apiKey: "ignore",
        httpClient: new HttpClient { BaseAddress = new Uri("http://localhost:11434/v1") });
#pragma warning restore SKEXP0010


builder.Services.AddScoped<IAIService, SemanticKernelService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IKnowledgeRepository, KnowledgeRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();