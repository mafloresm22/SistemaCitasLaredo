using NotiBridge.Entities.Model;

namespace Persistence.Repositories.Interfaces
{
    public interface ISmtpConfigurationRepositorio
    {
        Task<int> CreateSmtpConfigurationAsync(SmtpConfigurationEntity SmtpConfiguration);
        Task<SmtpConfigurationEntity?> GetSmtpConfigurationAsync(int nSmtpConfigurationCode);
    }
}
