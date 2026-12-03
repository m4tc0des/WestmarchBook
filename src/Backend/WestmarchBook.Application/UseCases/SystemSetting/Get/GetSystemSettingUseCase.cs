using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.SystemSetting;

namespace WestmarchBook.Application.UseCases.SystemSetting.Get;

public class GetSystemSettingUseCase : IGetSystemSettingUseCase
{
    private readonly ISystemSettingReadOnlyRepository _repository;

    public GetSystemSettingUseCase(ISystemSettingReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseSystemSettingJson> Execute()
    {
        var setting = await _repository.Get();

        return new ResponseSystemSettingJson
        {
            DefaultRentDays = setting is { DefaultRentDays: > 0 }
                ? setting.DefaultRentDays
                : Domain.Entities.SystemSetting.DefaultRentDaysFallback,
            MaxBooksPerRent = setting is { MaxBooksPerRent: > 0 }
                ? setting.MaxBooksPerRent
                : Domain.Entities.SystemSetting.DefaultMaxBooksPerRentFallback
        };
    }
}
