using Moq;
using WestmarchBook.Domain.Repositories.Donor;

namespace CommonTestUtilities.Repositories;

public class IDonorWriteOnlyRepositoryBuilder
{
    private readonly Mock<IDonorWriteOnlyRepository> _mock = new();

    public IDonorWriteOnlyRepositoryBuilder DeleteById(int donorId, bool deleted = true)
    {
        _mock.Setup(repo => repo.DeleteById(donorId)).ReturnsAsync(deleted);
        return this;
    }

    public IDonorWriteOnlyRepository Build() => _mock.Object;
}
