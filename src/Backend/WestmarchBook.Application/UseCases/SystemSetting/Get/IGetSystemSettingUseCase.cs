using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.SystemSetting.Get;

public interface IGetSystemSettingUseCase
{
    Task<ResponseSystemSettingJson> Execute();
}
