using WestmarchBook.Application.Extensions;
using WestmarchBook.Domain.Identity;
using WestmarchBook.Domain.Repositories.User;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.User.ChangeProfilePicture;

public class ChangeProfilePictureUseCase: IChangeProfilePictureUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IStorageService _storageService;
    private readonly IUserUpdateOnlyRepository _userUpdateRepository;

    public ChangeProfilePictureUseCase(ILoggedUser loggedUser, IStorageService storageService, IUserUpdateOnlyRepository userUpdateRepository)
    {
        _loggedUser = loggedUser;
        _storageService = storageService;
        _userUpdateRepository = userUpdateRepository;
    }

    public async Task Execute(Stream profilePicture)
    {
        var contentType = profilePicture.DetectImageContentType();

        if (contentType is null)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ONLY_IMAGES_ACCEPTED]);
        }
        var loggedUser = await _loggedUser.GetProfile();

        await _storageService.UploadProfilePicture(loggedUser, profilePicture, contentType);

        await _userUpdateRepository.UpdateProfilePictureStatus(loggedUser.Id, hasProfilePicture: true);
    }
}
