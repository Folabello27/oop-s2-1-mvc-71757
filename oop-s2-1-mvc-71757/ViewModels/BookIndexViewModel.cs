using oop_s2_1_mvc_71757.Models;

namespace oop_s2_1_mvc_71757.ViewModels;

public class BookIndexViewModel
{
    public IReadOnlyList<Book> Books { get; init; } = Array.Empty<Book>();
    public string? Search { get; init; }
    public string? Category { get; init; }
    public string Availability { get; init; } = "All";
    public IReadOnlyList<string> Categories { get; init; } = Array.Empty<string>();
}
