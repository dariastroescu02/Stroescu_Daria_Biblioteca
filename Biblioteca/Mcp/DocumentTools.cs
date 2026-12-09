using System.ComponentModel;
using ModelContextProtocol.Server;
using Biblioteca.Rag;

namespace Biblioteca.Mcp;

[McpServerToolType]
public class DocumentTools
{
    [McpServerTool(Name = "search_documents", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description("Cauta dupa sens in regulamentul Bibliotecii si in descrierile cartilor. " +
                 "Foloseste-l pentru intrebari despre reguli (imprumut, termene, penalitati, program, sala de lectura) " +
                 "si cand cititorul descrie subiectul unei carti, nu titlul ei. " +
                 "Intoarce fragmentele cele mai apropiate de intrebare, cu sursa, titlul si scorul de similaritate (0-1).")]
    public static Task<List<DocumentHit>> SearchDocuments(
        DocumentIndex index,
        [Description("Intrebarea sau descrierea, in cuvintele cititorului.")] string query,
        [Description("Unde cauta: 'regulament', 'carte' sau gol pentru ambele.")] string? source = null,
        [Description("Cate fragmente (1-8). Implicit 3.")] int top = 3,
        CancellationToken ct = default)
    {
        var src = string.IsNullOrWhiteSpace(source) ? null : source.Trim().ToLowerInvariant();
        return index.SearchAsync(query, Math.Clamp(top, 1, 8), src, ct);
    }
}
