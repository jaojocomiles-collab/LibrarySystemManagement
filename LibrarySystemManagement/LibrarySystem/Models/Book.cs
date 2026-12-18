using System.ComponentModel;

namespace LibrarySystem.Models;

public class Book
{
    public int Id { get; set; }
    [DisplayName("ISBN")] public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    [DisplayName("Total Copies")] public int Copies { get; set; }
    public int Available { get; set; }

    public override string ToString() => $"{Title} - {Author}";   // used by ComboBoxes
}
