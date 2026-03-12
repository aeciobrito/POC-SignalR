using Microsoft.AspNetCore.SignalR;

namespace DocumentFlow.Api.Hubs;

public class DocumentHub : Hub
{
    // O frontend chamará este método logo após o upload para se inscrever nas notificações daquele documento.
    public async Task JoinDocumentGroup(string documentId)
    {
        // Adiciona a conexão atual (este navegador/aba) a um "quarto" exclusivo para este documento
        await Groups.AddToGroupAsync(Context.ConnectionId, documentId);
        
        // Opcional: só para logarmos no console do backend que alguém entrou
        Console.WriteLine($"Client {Context.ConnectionId} joined group {documentId}");
    }

    // Se quiséssemos lidar com desconexões (ex: usuário fechou a aba)
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client {Context.ConnectionId} disconnected.");
        return base.OnDisconnectedAsync(exception);
    }
}