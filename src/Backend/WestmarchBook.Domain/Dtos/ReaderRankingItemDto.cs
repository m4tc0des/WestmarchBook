namespace WestmarchBook.Domain.Dtos;

public sealed record ReaderRankingItemDto(int ReaderId, string FullName, bool HasImage, int RentedBooksCount);
