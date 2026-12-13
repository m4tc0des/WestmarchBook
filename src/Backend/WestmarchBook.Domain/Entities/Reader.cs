using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.ValueObjects;

namespace WestmarchBook.Domain.Entities;

public class Reader : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public bool HasImage { get; set; } = false;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? CpfNumber { get; set; }
    public string? RgNumber { get; set; }
    public ReaderStatus Status { get; set; } = ReaderStatus.Good;
    public Address Address { get; set; } = new();
}
