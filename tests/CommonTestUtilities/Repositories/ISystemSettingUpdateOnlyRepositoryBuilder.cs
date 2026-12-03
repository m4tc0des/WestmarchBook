using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.SystemSetting;

namespace CommonTestUtilities.Repositories;

public class ISystemSettingUpdateOnlyRepositoryBuilder
{
    private readonly Mock<ISystemSettingUpdateOnlyRepository> _mock = new();

    public ISystemSettingUpdateOnlyRepositoryBuilder GetForUpdate(SystemSetting? setting)
    {
        _mock.Setup(repo => repo.GetForUpdate()).ReturnsAsync(setting);
        return this;
    }

    public ISystemSettingUpdateOnlyRepositoryBuilder OnAdd(Action<SystemSetting?> callback)
    {
        _mock.Setup(repo => repo.Add(It.IsAny<SystemSetting?>()))
            .Callback(callback)
            .Returns(Task.CompletedTask);
        return this;
    }

    public ISystemSettingUpdateOnlyRepositoryBuilder OnUpdate(Action<SystemSetting> callback)
    {
        _mock.Setup(repo => repo.Update(It.IsAny<SystemSetting>()))
            .Callback(callback);
        return this;
    }

    public ISystemSettingUpdateOnlyRepository Build() => _mock.Object;
}
