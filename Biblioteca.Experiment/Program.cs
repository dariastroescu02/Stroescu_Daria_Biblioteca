using System.Text.Json;
using Biblioteca.Rag;
using Microsoft.Extensions.AI;
using OllamaSharp;

const string OllamaUri = "http://localhost:11434";
const int Intrebari = 30;
int[] topK = [1, 3, 5];

Config[] configs =
[
    new("C1", "embeddinggemma", "", ""),
    new("C2", "embeddinggemma", "task: search result | query: ", "title: {0} | text: "),
    new("C3", "nomic-embed-text", "search_query: ", "search_document: ")
];

var parts = Chunker.Split(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "regulament.md")), "sectiuni");
var eval = JsonSerializer.Deserialize<List<EvalItem>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "eval_regulament.json")),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!
    .Take(Intrebari).ToList();

Console.WriteLine($"Regulament: {parts.Count} fragmente (sectiuni). Intrebari: {eval.Count}.");
Console.WriteLine();

var rezultate = new List<string>();
foreach (var c in configs)
{
    IEmbeddingGenerator<string, Embedding<float>> gen = new OllamaApiClient(new Uri(OllamaUri), c.Model);
    await gen.GenerateVectorAsync("incalzire");

    var docs = await gen.GenerateAsync(parts.Select(p => string.Format(c.DocPrefix, p.Title) + p.Text));
    var qs = await gen.GenerateAsync(eval.Select(e => c.QueryPrefix + e.Question));

    var hits = new int[topK.Length];
    double rr = 0;
    var gresite = new List<string>();
    for (int i = 0; i < eval.Count; i++)
    {
        var q = qs[i].Vector;
        var ranked = Enumerable.Range(0, parts.Count)
            .Select(j => (Title: parts[j].Title, Score: Cos(q.Span, docs[j].Vector.Span)))
            .OrderByDescending(x => x.Score)
            .ToList();
        int poz = ranked.FindIndex(x => x.Title == eval[i].Expected) + 1;
        for (int k = 0; k < topK.Length; k++)
            if (poz >= 1 && poz <= topK[k]) hits[k]++;
        rr += 1.0 / poz;
        if (poz != 1) gresite.Add($"   {i + 1,2}. loc {poz,2}  {eval[i].Question}  -> {ranked[0].Title}");
    }

    var dim = docs[0].Vector.Length;
    var recall = string.Join("  ", topK.Select((k, x) => $"recall@{k} = {(double)hits[x] / eval.Count:0.000}"));
    var linie = $"{c.Name}: {c.Model}, {(c.QueryPrefix == "" ? "fara prefixe" : "cu prefixe")}, dim {dim}  |  " +
                $"{recall}  MRR = {rr / eval.Count:0.000}";
    rezultate.Add(linie);

    Console.WriteLine(linie);
    Console.WriteLine($"   intrebare: \"{c.QueryPrefix}...\"   fragment: \"{string.Format(c.DocPrefix, "<titlu>")}...\"");
    Console.WriteLine($"   gresite la top-1: {gresite.Count}");
    gresite.ForEach(Console.WriteLine);
    Console.WriteLine();
}

Console.WriteLine("Rezumat");
rezultate.ForEach(Console.WriteLine);

static double Cos(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
{
    double dot = 0, na = 0, nb = 0;
    for (int i = 0; i < a.Length; i++)
    {
        dot += a[i] * b[i];
        na += a[i] * a[i];
        nb += b[i] * b[i];
    }
    return dot / (Math.Sqrt(na) * Math.Sqrt(nb));
}

record Config(string Name, string Model, string QueryPrefix, string DocPrefix);
record EvalItem(string Question, string Source, string Expected);
