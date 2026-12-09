using Microsoft.Extensions.VectorData;

namespace Biblioteca.Rag;

public class DocumentChunk
{
    [VectorStoreKey]
    public string Id { get; set; } = "";                 // de ex. "regulament-06" sau "carte-4"

    [VectorStoreData(IsIndexed = true)]
    public string Source { get; set; } = "";             // "regulament" sau "carte" (se poate filtra)

    [VectorStoreData]
    public string Title { get; set; } = "";

    [VectorStoreData]
    public string Text { get; set; } = "";

    [VectorStoreVector(768, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public string Embedding { get; set; } = "";
}

public record DocumentHit(string Source, string Title, string Text, double Score);
