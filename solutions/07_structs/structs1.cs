#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var book = new Book { Title = "Dune" };

Check.Eq(book.Title, "Dune", "the title");

sealed class Book
{
    public required string Title { get; init; }
}
