namespace Biblioteca.Rag;

public class EmbeddingSettings
{
    public string Model { get; set; } = "embeddinggemma";
    public string QueryPrefix { get; set; } = "";
    public string DocumentPrefix { get; set; } = "";

    public string Query(string text) => QueryPrefix + text;
    public string Document(string title, string text) => string.Format(DocumentPrefix, title) + text;
}
