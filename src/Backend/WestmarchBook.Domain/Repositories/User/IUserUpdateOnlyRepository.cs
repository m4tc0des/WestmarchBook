namespace WestmarchBook.Domain.Repositories.User;

public interface IUserUpdateOnlyRepository
{
    void UpdateProfile(Entities.User user);
    Task UpdatePassword(int userId, string passwordHash);
    Task UpdateProfilePictureStatus(int userId, bool hasProfilePicture);
}
