using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.SystemSetting;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.SystemSetting.Update;

public class UpdateSystemSettingUseCase : IUpdateSystemSettingUseCase
{
    private readonly ISystemSettingUpdateOnlyRepository _updateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSystemSettingUseCase(
        ISystemSettingUpdateOnlyRepository updateRepository,
        IUnitOfWork unitOfWork)
    {
        _updateRepository = updateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(RequestUpdateSystemSettingJson request)
    {
        Validate(request);

        var setting = await _updateRepository.GetForUpdate();

        if (setting is null)
        {
            setting = new Domain.Entities.SystemSetting
            {
                DefaultRentDays = request.DefaultRentDays,
                MaxBooksPerRent = request.MaxBooksPerRent
            };

            await _updateRepository.Add(setting);
        }
        else
        {
            setting.DefaultRentDays = request.DefaultRentDays;
            setting.MaxBooksPerRent = request.MaxBooksPerRent;
            _updateRepository.Update(setting);
        }

        await _unitOfWork.Commit();
    }

    private static void Validate(RequestUpdateSystemSettingJson request)
    {
        var results = new UpdateSystemSettingValidator().Validate(request);

        if (results.IsValid == false)
        {
            var errorMessages = results.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
