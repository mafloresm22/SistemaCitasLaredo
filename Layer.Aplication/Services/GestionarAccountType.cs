using Layer.Aplication.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using NotiBridge.Entities.DTOs;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarAccountType(IAccountTypeRepositorio accountTypeRepositorio, IDataAccess iDataAccess, ILogger<GestionarAccountType> logger)
    {
        private readonly IAccountTypeRepositorio _accountTypeRepositorio = accountTypeRepositorio ?? throw new ArgumentNullException(nameof(accountTypeRepositorio));
        private readonly IDataAccess _iDataAccess = iDataAccess ?? throw new ArgumentNullException(nameof(iDataAccess));
        private readonly ILogger<GestionarAccountType> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task<int> CrearAccountTypeServicioAsync(AccountTypeCreateDto accountTypeCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            _logger.LogInformation("Iniciando creación de accountType.");
            var accountType = new AccountTypeEntity
            {
                cDescription = accountTypeCrearDto.cDescription,
                nState = accountTypeCrearDto.nState,
                cCreatedByUser = accountTypeCrearDto.cCreatedByUser,
                cCreatedByHost = accountTypeCrearDto.cCreatedByHost,
            };
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var idAccountType = await _accountTypeRepositorio.CreateAccountTypeAsync(accountType);
                await _iDataAccess.TerminarTransaccionAsync();
                return idAccountType;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el accountType, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear el accountType.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
