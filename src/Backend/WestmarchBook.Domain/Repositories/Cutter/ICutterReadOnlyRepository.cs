namespace WestmarchBook.Domain.Repositories.Cutter;

public interface ICutterReadOnlyRepository
{
    Task<bool> ExistActiveCutterWithCode(string code);
    Task<bool> ExistActiveCutterWithCode(string code, int excludeBookId);
}
