using Bogus;
using WestmarchBook.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestRegisterPublisherJsonBuilder
{
    public static RequestRegisterPublisherJson Build()
    {
        return new Faker<RequestRegisterPublisherJson>()
            .RuleFor(request => request.Name, faker => faker.Company.CompanyName());
    }
}
