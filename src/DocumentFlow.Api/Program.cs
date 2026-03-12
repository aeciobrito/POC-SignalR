using System.Reflection.Metadata;
using DocumentFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddSingleton<DocumentService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 1. Inicia o "Upload"
app.MapPost("/api/documents", (string fileName, DocumentService service) =>
{
    var doc = service.CreateDocument(fileName);
    return Results.Ok(doc);
});

// 2. Endpoint de Polling para o Frontend
app.MapGet("/api/documents/{id}/status", (string id, DocumentService service) =>
{
    var doc = service.GetDocument(id);
    return doc is not null ? Results.Ok(doc) : Results.NotFound();
});

// 3. Simula o Worker processando e avançando os status (usaremos isso para testar)
app.MapPost("/api/documents/{id}/advance", (string id, DocumentService service) =>
{
    var doc = service.AdvanceState(id);
    return doc is not null ? Results.Ok(doc) : Results.NotFound();
});

app.Run();
