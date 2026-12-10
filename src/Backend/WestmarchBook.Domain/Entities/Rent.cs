using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Domain.Entities;

public class Rent : EntityBase
{
    public int ReaderId { get; set; }
    public Reader Reader { get; set; } = null!;
    public DateTime RentDate { get; set; } = DateTime.UtcNow;
    public ICollection<RentItem> Items { get; set; } = [];
}
