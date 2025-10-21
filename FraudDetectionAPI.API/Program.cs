using FraudDetectionAPI.Application;
using FraudDetectionAPI.Domain.Entities;
using FraudDetectionAPI.Domain.Interface;
using FraudDetectionAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc; // Needed for [FromBody]

var builder = WebApplication.CreateBuilder(args);

// --------------------
// Dependency Injection
// --------------------
builder.Services.AddSingleton<IFraudDetector, FraudDetectionService>();
builder.Services.AddSingleton<InMemoryTransactionStore>();

// --------------------
// Swagger
// --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --------------------
// Enable Swagger in Development
// --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --------------------
// POST Endpoint: Detect Fraud
// --------------------
app.MapPost("/detect-fraud", ([FromBody] Transaction tx, IFraudDetector detector, InMemoryTransactionStore store) =>
{
    if (tx == null)
        return Results.BadRequest("Transaction data is required.");

    // Add to in-memory store


    // Analyze fraud
    var result = detector.Analyze(tx);

    return Results.Ok(result);
})
.WithName("DetectFraud")
.WithTags("Fraud")
.WithSummary("Analyzes a transaction and returns a fraud score and alert")
.Produces<FraudResult>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);

// --------------------
// Run API
// --------------------
app.Run();
