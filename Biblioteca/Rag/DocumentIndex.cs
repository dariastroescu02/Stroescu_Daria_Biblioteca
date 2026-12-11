using CommunityToolkit.VectorData.InMemory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Biblioteca.Data;

namespace Biblioteca.Rag;

public class DocumentIndex
{
    public const string ChunkMode = "sectiuni";

    private readonly VectorStoreCollection<string, DocumentChunk> _collection;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddings;
    private readonly ILogger<DocumentIndex> _log;

    public DocumentIndex(IEmbeddingGenerator<string, Embedding<float>> embeddings, EmbeddingSettings settings,
                         ILogger<DocumentIndex> log)
    {
        _embeddings = embeddings;
        _log = log;
        Settings = settings;
        var store = new InMemoryVectorStore(new() { EmbeddingGenerator = embeddings });
        _collection = store.GetCollection<string, DocumentChunk>("biblioteca");
    }

    public EmbeddingSettings Settings { get; }
    public int Count { get; private set; }
    public int Fragments { get; private set; }
    public int Books { get; private set; }
    public int Dimension { get; private set; }

    public async Task BuildAsync(LibraryContext db, string regulamentPath, CancellationToken ct = default)
    {
        Dimension = (await _embeddings.GenerateVectorAsync(Settings.Query("test"), cancellationToken: ct)).Length;
        await _collection.EnsureCollectionExistsAsync(ct);

        var parts = Chunker.Split(await File.ReadAllTextAsync(regulamentPath, ct), ChunkMode);
        for (int i = 0; i < parts.Count; i++)
        {
            await _collection.UpsertAsync(new DocumentChunk
            {
                Id = $"regulament-{i + 1:00}",
                Source = "regulament",
                Title = parts[i].Title,
                Text = parts[i].Text,
                Embedding = Settings.Document(parts[i].Title, parts[i].Text)
            }, ct);
        }

        var books = await db.Book.AsNoTracking()
            .Where(b => b.Description != null)
            .Select(b => new
            {
                b.ID, b.Title, b.Description,
                Author = b.Author == null ? "" : b.Author.FirstName + " " + b.Author.LastName,
                Genre = b.Genre == null ? "" : b.Genre.Name
            })
            .ToListAsync(ct);

        foreach (var b in books)
        {
            var text = $"{b.Title}, de {b.Author} ({b.Genre}). {b.Description}";
            await _collection.UpsertAsync(new DocumentChunk
            {
                Id = $"carte-{b.ID}",
                Source = "carte",
                Title = $"{b.Title} (ID {b.ID})",
                Text = text,
                Embedding = Settings.Document(b.Title, text)
            }, ct);
        }

        Fragments = parts.Count;
        Books = books.Count;
        Count = parts.Count + books.Count;
        _log.LogInformation("RAG: {Parts} fragmente din regulament ({Mode}) + {Books} carti indexate cu {Model}, dimensiune {Dim}.",
            parts.Count, ChunkMode, books.Count, Settings.Model, Dimension);
    }

    public async Task<List<DocumentHit>> SearchAsync(string query, int top, string? source, CancellationToken ct = default)
    {
        var options = source is null
            ? null
            : new VectorSearchOptions<DocumentChunk> { Filter = c => c.Source == source };

        var hits = new List<DocumentHit>();
        await foreach (var r in _collection.SearchAsync(Settings.Query(query), top, options, ct))
            hits.Add(new DocumentHit(r.Record.Source, r.Record.Title, r.Record.Text,
                                     Math.Round(r.Score ?? 0, 3)));
        return hits;
    }
}
