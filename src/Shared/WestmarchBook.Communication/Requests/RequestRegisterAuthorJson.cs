using Microsoft.AspNetCore.Http;

namespace WestmarchBook.Communication.Requests;

public class RequestRegisterAuthorJson
{
    public string Name { get; set; } = string.Empty;
    public IFormFile? AuthorIllustration { get; set; }
}
