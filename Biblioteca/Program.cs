using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Biblioteca.Api;
using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Rag;
using Biblioteca.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.ML;
using OllamaSharp;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryContext") ?? throw new InvalidOperationException("Connection string 'LibraryContext' not found.")));

builder.Services.AddControllersWithViews();
builder.Services.AddValidation();
builder.Services.AddScoped<RecommenderTrainer>();
builder.Services.AddGrpc();
var embeddingSettings = builder.Configuration.GetSection("Embeddings").Get<EmbeddingSettings>() ?? new();
builder.Services.AddSingleton(embeddingSettings);
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
    new OllamaApiClient(new Uri("http://localhost:11434"), embeddingSettings.Model));
builder.Services.AddSingleton<DocumentIndex>();
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddOpenApi();

IChatClient chat = new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2");
builder.Services.AddChatClient(chat);
builder.Services
    .AddPredictionEnginePool<BookRating, BookRatingPrediction>()
    .FromFile(modelName: "BookRecommender",
              filePath: "MLModels/BookRecommender.zip",
              watchForChanges: true);
builder.Services.AddPredictionEnginePool<BookText, GenrePrediction>()
    .FromFile(modelName: "GenreClassifier",
              filePath: "MLModels/GenreClassifier.zip", watchForChanges: true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.Migrate();
    LibrarySeed.Seed(db);
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    var index = app.Services.GetRequiredService<DocumentIndex>();
    await index.BuildAsync(db, Path.Combine(app.Environment.ContentRootPath, "Docs", "regulament.md"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapLibraryApi();
app.MapGrpcService<RecommenderGrpcService>();
app.MapMcp("/mcp");

app.MapGet("/api/v2/readers/{id:int}/recommendations",
    async (int id, int? top, RecommendationService service) =>
        TypedResults.Ok(await service.RecommendAsync(id, top ?? 5)))
.WithTags("Recomandari");

app.MapPost("/api/v2/books/{id:int}/pitch", async (int id, LibraryContext db, IChatClient ai) =>
{
    var b = await db.Book.Include(x => x.Author).Include(x => x.Genre)
                         .FirstOrDefaultAsync(x => x.ID == id);
    if (b is null) return Results.NotFound();
    List<ChatMessage> messages =
    [
        new(ChatRole.System, "Esti bibliotecar. Raspunde in romana, in cel mult 2 propozitii."),
        new(ChatRole.User, $"Recomanda \"{b.Title}\" de {b.Author?.FullName} " +
                           $"({b.Genre?.Name}). Descriere: {b.Description}")
    ];
    ChatResponse r = await ai.GetResponseAsync(messages);
    return Results.Ok(new { b.Title, Pitch = r.Text });
});

app.MapGet("/api/v2/ask", async (string q, IChatClient ai) =>
    (await ai.GetResponseAsync(q)).Text);

app.MapControllerRoute(
    name: "start",
    pattern: "start",
    defaults: new { controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
