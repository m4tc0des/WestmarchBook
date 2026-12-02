namespace WestmarchBook.Domain.Entities;

public class SystemSetting : EntityBase
{
    public const int DefaultRentDaysFallback = 15;
    public const int DefaultMaxBooksPerRentFallback = 5;

    public int DefaultRentDays { get; set; }
    public int MaxBooksPerRent { get; set; }
}
