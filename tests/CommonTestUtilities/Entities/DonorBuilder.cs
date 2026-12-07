using Bogus;
using WestmarchBook.Domain.Entities;

namespace CommonTestUtilities.Entities;

public class DonorBuilder
{
    public static Donor Build()
    {
        return new Faker<Donor>()
            .RuleFor(donor => donor.Name, faker => faker.Person.FullName);
    }
}
