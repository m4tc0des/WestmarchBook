using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Donor;

namespace CommonTestUtilities.Repositories;

public class IDonorUpdateOnlyRepositoryBuilder
{
    private readonly Mock<IDonorUpdateOnlyRepository> _mock = new();

    public IDonorUpdateOnlyRepositoryBuilder GetById(Donor? donor)
    {
        if (donor is not null)
        {
            _mock.Setup(repo => repo.GetById(donor.Id)).ReturnsAsync(donor);
        }

        return this;
    }

    public IDonorUpdateOnlyRepository Build() => _mock.Object;
}
