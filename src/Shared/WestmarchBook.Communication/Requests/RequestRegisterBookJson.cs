using Microsoft.AspNetCore.Http;
using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Requests;

public class RequestRegisterBookJson
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string? Edition { get; set; }
    public short? Volume { get; set; }
    public string IsbnNumber { get; set; } = string.Empty;
    public string CddNumber { get; set; } = string.Empty;
    public int PublisherId { get; set; }
    public int ItemTypeId { get; set; }
    public int LanguageId { get; set; } = 1;
    public short? NumberPages { get; set; }
    public AcquisitionType AcquisitionType { get; set; }
    public int? DonorId { get; set; }
    public IList<RequestBookCopyJson> Copies { get; set; } = [];
    public IList<int> Authors { get; set; } = [];
    public IList<RequestBookCutterJson> Cutters { get; set; } = [];
    public IList<int> Genres { get; set; } = [];
    public IFormFile? BookIllustration { get; set; }
}
