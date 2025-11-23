using NotiBridge.Entities.Model;

namespace Persistence.Repositories.Interfaces
{
    public interface IAccountTypeRepositorio
    {
        Task<int> CreateAccountTypeAsync(AccountTypeEntity accountType);
        Task<bool> UpdateAccountTypeAsync(AccountTypeEntity accountType);
        Task<bool> DeleteAccountTypeAsync(int nAccountTypeCode);
        Task<AccountTypeEntity?> GetAccountTypeAsync(int nAccountTypeCode);
        Task<IEnumerable<AccountTypeEntity>> GetAccountTypesAsync();
    }
}
