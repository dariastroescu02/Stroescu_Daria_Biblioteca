using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Biblioteca.Api;
using Biblioteca.Data;
using Biblioteca.Models;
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

app.MapGet("/api/v2/readers/{id:int}/recommendations",
    async (int id, int? top, LibraryContext db,
           PredictionEnginePool<BookRating, BookRatingPrediction> pool) =>
{
    var n = Math.Clamp(top ?? 5, 1, 20);
    var rated = await db.Rating.Where(r => r.ReaderId == id)
                               .Select(r => r.BookID).ToListAsync();
    var candidates = await db.Book.AsNoTracking()
        .Where(b => !rated.Contains(b.ID))
        .Select(b => new { b.ID, b.Title }).ToListAsync();
    var recs = candidates
        .Select(b => new RecommendationDto(b.ID, b.Title,
            pool.Predict("BookRecommender",
                new BookRating { UserId = id, BookId = b.ID }).Score, false))
        .Where(r => !float.IsNaN(r.Score))
        .OrderByDescending(r => r.Score)
        .Take(n).ToList();
    if (recs.Count == 0)
    {
        const int minRatings = 20;
        recs = await db.Book.AsNoTracking()
            .Where(b => !rated.Contains(b.ID))
            .Select(b => new
            {
                b.ID,
                b.Title,
                Count = db.Rating.Count(r => r.BookID == b.ID),
                Avg = db.Rating.Where(r => r.BookID == b.ID).Average(r => (double?)r.Stars) ?? 0
            })
            .Where(x => x.Count >= minRatings)
            .OrderByDescending(x => x.Avg)
            .Take(n)
            .Select(x => new RecommendationDto(x.ID, x.Title, (float)x.Avg, true))
            .ToListAsync();
    }
    return TypedResults.Ok(recs);
})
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
