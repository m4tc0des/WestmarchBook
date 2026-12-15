using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Domain.Entities;

public class BookCopy : EntityBase
{
    public int BookId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? TomboNumber { get; set; }
    public Book Book { get; set; } = null!;
    public CopyStatus CopyStatus { get; set; } = CopyStatus.Available;
    public ICollection<RentItem> RentItems { get; set; } = [];
}
