using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Requests;

public class RequestUpdateBookJson
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? PublicationYear { get; set; }
    public string? Edition { get; set; }
    public short? Volume { get; set; }
    public bool ClearVolume { get; set; }
    public string? IsbnNumber { get; set; }
    public string? CddNumber { get; set; }
    public int? PublisherId { get; set; }
    public int? ItemTypeId { get; set; }
    public int? LanguageId { get; set; }
    public short? NumberPages { get; set; }
    public AcquisitionType? AcquisitionType { get; set; }
    public int? DonorId { get; set; }
    public bool ClearDonor { get; set; }
    public IList<RequestBookCopyJson>? Copies { get; set; }
    public IList<int>? Authors { get; set; }
    public IList<RequestBookCutterJson>? Cutters { get; set; }
    public IList<int>? Genres { get; set; }
}
