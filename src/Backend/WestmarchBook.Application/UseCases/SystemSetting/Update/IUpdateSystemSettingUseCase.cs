using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.SystemSetting.Update;

public interface IUpdateSystemSettingUseCase
{
    Task Execute(RequestUpdateSystemSettingJson request);
}
