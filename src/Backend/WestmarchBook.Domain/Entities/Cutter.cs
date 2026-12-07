namespace WestmarchBook.Domain.Entities;

public class Cutter : EntityBase
{
    public string Code { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}
