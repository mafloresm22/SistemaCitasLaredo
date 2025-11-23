using Layer.Aplication.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using NotiBridge.Entities.DTOs;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarSmtpConfiguration(ISmtpConfigurationRepositorio smtpRepositorio, IDataAccess dataAccess, ILogger<GestionarSmtpConfiguration> logger)
    {
        private readonly ISmtpConfigurationRepositorio _smtpRepositorio = smtpRepositorio ?? throw new ArgumentNullException(nameof(smtpRepositorio));
        private readonly IDataAccess _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
        private readonly ILogger<GestionarSmtpConfiguration> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task<int> CrearSmtpConfigurationServicioAsync(SmtpConfigurationCreateDto dto)
        {
            await _dataAccess.AbrirConexionAsync();

            _logger.LogInformation("Iniciando creación de configuración SMTP.");

            var smtpEntity = new SmtpConfigurationEntity
            {
                cDescription = dto.cDescription,
                cHost = dto.cHost,
                nPort = dto.nPort,
                bUseSsl = dto.bUseSsl,
                cUser = dto.cUser,
                cPassword = dto.cPassword,
                cFromDisplayName = dto.cFromDisplayName,
                cFromEmail = dto.cFromEmail,
                bIsActive = dto.bIsActive,
                cCreatedByUser = dto.cCreatedByUser,
                cCreatedByHost = dto.cCreatedByHost,
                nAccountTypeCode = dto.nAccountTypeCode,
                nDailyLimit = dto.nDailyLimit
            };

            try
            {
                await _dataAccess.IniciarTransaccionAsync();

                int idSmtp = await _smtpRepositorio.CreateSmtpConfigurationAsync(smtpEntity);

                await _dataAccess.TerminarTransaccionAsync();

                return idSmtp;
            }
            catch (SqlException sqlEx)
            {
                await _dataAccess.CancelarTransaccionAsync();
                _logger.LogError(sqlEx, "Error SQL al crear la configuración SMTP.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _dataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear la configuración SMTP.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            finally
            {
                await _dataAccess.CerrarConexionAsync();
            }
        }
        public async Task<SmtpConfigurationEntity?> ObtenerSmtpConfigurationServicioAsync(int nSmtpConfCode)
        {
            await _dataAccess.AbrirConexionAsync();

            try
            {
                _logger.LogInformation($"Consultando configuración SMTP con código {nSmtpConfCode}.");

                var smtp = await _smtpRepositorio.GetSmtpConfigurationAsync(nSmtpConfCode);

                return smtp;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error SQL al consultar configuración SMTP.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al consultar configuración SMTP.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO);
            }
            finally
            {
                await _dataAccess.CerrarConexionAsync();
            }
        }
    }
}
