using System.Collections.Concurrent;
using DocumentFlow.Api.Models;

namespace DocumentFlow.Api.Services;

public class DocumentService
{
    private readonly ConcurrentDictionary<string, DocumentSession> _documents = new();

    public DocumentSession CreateDocument(string fileName)
    {
        var doc = new DocumentSession() { FileName = fileName, State = ProcessingState.Uploaded };
        _documents.TryAdd(doc.Id, doc);
        return doc;    
    }

    public DocumentSession? GetDocument(string id)
    {
        _documents.TryGetValue(id, out var doc);
        return doc;
    }

    public DocumentSession? AdvanceState(string id)
    {
        if(!_documents.TryGetValue(id, out var doc)) return null;

        doc.State = doc.State switch
        {
            ProcessingState.Uploaded => ProcessingState.FullTextReady,
            ProcessingState.FullTextReady => ProcessingState.Indexing,
            ProcessingState.Indexing => ProcessingState.Ready,
            _ => doc.State
        };

        return doc;
    }
}
