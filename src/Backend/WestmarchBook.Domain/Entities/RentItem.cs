using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Domain.Entities;

public class RentItem: EntityBase
{
    public int RentId { get; set; }
    public Rent Rent { get; set; } = null!;
    public int BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public RentStatus RentStatus { get; set; } = RentStatus.Active;
}
