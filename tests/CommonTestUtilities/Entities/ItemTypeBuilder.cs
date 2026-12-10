using Bogus;
using WestmarchBook.Domain.Entities;

namespace CommonTestUtilities.Entities;

public class ItemTypeBuilder
{
    public static ItemType Build()
    {
        return new Faker<ItemType>()
            .RuleFor(x => x.Name, faker => $"{faker.Commerce.Department()}-{faker.Random.AlphaNumeric(6)}");
    }
}
