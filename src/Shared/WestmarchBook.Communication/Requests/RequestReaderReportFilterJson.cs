using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Requests;

public class RequestReaderReportFilterJson
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public ReaderStatus? Status { get; set; }
    public string? StateUf { get; set; }
    public string? City { get; set; }
}
