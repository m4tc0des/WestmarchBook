using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Domain.Entities;

public class Book : EntityBase
{
    public string Title { get; set; } = string.Empty;
    public bool HasImage { get; set; } = false;
    public string Description { get; set; } = string.Empty;
    public string? Edition { get; set; }
    public short? Volume { get; set; }
    public int ItemTypeId { get; set; }
    public ItemType ItemType { get; set; } = null!;
    public int PublisherId { get; set; }
    public Publisher Publisher { get; set; } = null!;
    public int PublicationYear { get; set; }
    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;
    public short NumberPages{ get; set; }
    public string IsbnNumber { get; set; } = string.Empty;
    public string CddNumber { get; set; } = string.Empty;
    public int? DonorId { get; set; }
    public Donor? Donor { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = [];
    public ICollection<Cutter> Cutters { get; set; } = [];
    public ICollection<BookCopy> BookCopies { get; set; } = [];
    public AcquisitionType AcquisitionType { get; set; }
    public ICollection<BookGenre> BookGenres { get; set; } = [];

}
