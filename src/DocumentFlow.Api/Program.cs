using System.Reflection.Metadata;
using DocumentFlow.Api.Hubs;
using DocumentFlow.Api.Services;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddSignalR();
builder.Services.AddSingleton<DocumentService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAll");
app.MapHub<DocumentHub>("/documentHub");


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.MapPost("/api/documents", (string fileName, DocumentService service) =>
{
    var doc = service.CreateDocument(fileName);
    return Results.Ok(doc);
});

app.MapGet("/api/documents/{id}/status", (string id, DocumentService service) =>
{
    var doc = service.GetDocument(id);
    return doc is not null ? Results.Ok(doc) : Results.NotFound();
});

// 3. Injeta o IHubContext para notificar os clientes quando o estado avançar
app.MapPost("/api/documents/{id}/advance", async (string id, DocumentService service, IHubContext<DocumentHub> hubContext) =>
{
    var doc = service.AdvanceState(id);
    if (doc is null) return Results.NotFound();

    // Em vez de esperar o cliente perguntar, nós empurramos a atualização para o grupo específico!
    await hubContext.Clients.Group(id).SendAsync("DocumentStateChanged", doc);

    return Results.Ok(doc);
});

app.Run();
