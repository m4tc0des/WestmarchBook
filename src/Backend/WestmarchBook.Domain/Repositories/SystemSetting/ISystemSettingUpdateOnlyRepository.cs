namespace WestmarchBook.Domain.Repositories.SystemSetting;

public interface ISystemSettingUpdateOnlyRepository
{
    Task<Entities.SystemSetting?> GetForUpdate();
    Task Add(Entities.SystemSetting? setting);
    void Update(Entities.SystemSetting setting);
}
