namespace WestmarchBook.Communication.Responses;

public class ResponseReaderRankingItemJson
{
    public int Position { get; set; }
    public int ReaderId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int RentedBooksCount { get; set; }
}
