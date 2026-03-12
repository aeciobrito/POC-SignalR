namespace DocumentFlow.Api.Models;

public enum ProcessingState
{
    Uploaded, FullTextReady, Indexing, Ready, Error
}

public class DocumentSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FileName { get; set; } = String.Empty;
    public ProcessingState State { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
