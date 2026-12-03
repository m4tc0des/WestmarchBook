using WestmarchBook.Communication.Enums;

namespace WestmarchBook.Communication.Requests;

public class RequestRentReportFilterJson
{
    public RentReportMode Mode { get; set; } = RentReportMode.All;
    public int? ReaderId { get; set; }
    public int? BookId { get; set; }
    public bool OnlyOverdue { get; set; }
}
