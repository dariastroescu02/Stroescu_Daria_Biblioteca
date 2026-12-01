using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public record AuthorBookRow(int ID, string Title, string Genre, decimal Price, int Orders);

public class AuthorDetailsViewModel
{
    public Author Author { get; set; } = null!;
    public List<AuthorBookRow> Books { get; set; } = [];
    public int TotalOrders { get; set; }
    public int? FirstYear { get; set; }
    public int? LastYear { get; set; }
}
