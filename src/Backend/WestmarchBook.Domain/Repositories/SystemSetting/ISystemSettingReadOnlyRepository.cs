namespace WestmarchBook.Domain.Repositories.SystemSetting;

public interface ISystemSettingReadOnlyRepository
{
    Task<Entities.SystemSetting?> Get();
}
