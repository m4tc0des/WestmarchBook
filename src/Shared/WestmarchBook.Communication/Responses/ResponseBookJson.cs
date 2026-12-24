using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Responses;

public class ResponseBookJson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Edition { get; set; }
    public short? Volume { get; set; }
    public int PublicationYear { get; set; }
    public short NumberPages { get; set; }
    public string IsbnNumber { get; set; } = string.Empty;
    public string CddNumber { get; set; } = string.Empty;
    public AcquisitionType AcquisitionType { get; set; }
    public ResponseDonorJson? Donor { get; set; }
    public ResponseItemTypeJson ItemType { get; set; } = null!;
    public ResponseLanguageJson Language { get; set; } = null!;
    public ResponsePublisherJson Publisher { get; set; } = null!;
    public List<ResponseAuthorJson> Authors { get; set; } = [];
    public List<ResponseBookCutterJson> Cutters { get; set; } = [];
    public List<ResponseGenreJson> Genres { get; set; } = [];
    public IList<ResponseBookCopyJson> Copies { get; set; } = [];
    public bool Active { get; set; } = true;
}
