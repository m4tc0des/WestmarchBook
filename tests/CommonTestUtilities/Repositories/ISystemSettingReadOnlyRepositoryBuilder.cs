using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.SystemSetting;

namespace CommonTestUtilities.Repositories;

public class ISystemSettingReadOnlyRepositoryBuilder
{
    private readonly Mock<ISystemSettingReadOnlyRepository> _mock = new();

    public ISystemSettingReadOnlyRepositoryBuilder Get(SystemSetting? setting)
    {
        _mock.Setup(repo => repo.Get()).ReturnsAsync(setting);
        return this;
    }

    public ISystemSettingReadOnlyRepository Build() => _mock.Object;
}
