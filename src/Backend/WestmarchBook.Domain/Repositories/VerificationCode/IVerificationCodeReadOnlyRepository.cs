namespace WestmarchBook.Domain.Repositories.VerificationCode;

public interface IVerificationCodeReadOnlyRepository
{
    Task<Entities.VerificationCode?> GetCode(int userId, string code, Enums.VerificationCodeType type);
}
