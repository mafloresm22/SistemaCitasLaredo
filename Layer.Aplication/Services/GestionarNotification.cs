using Layer.Aplication.Exceptions;
using MailKit.Net.Smtp;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using MimeKit;
using NotiBridge.Entities.DTOs;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarNotification(INotificationRepositorio notificationRepositorio, ISmtpConfigurationRepositorio smtpRepositorio,
            IDataAccess dataAccess,
            ILogger<GestionarNotification> logger)
    {
        private readonly INotificationRepositorio _notificationRepositorio = notificationRepositorio ?? throw new ArgumentNullException(nameof(notificationRepositorio));
        private readonly ISmtpConfigurationRepositorio _smtpRepositorio = smtpRepositorio ?? throw new ArgumentNullException(nameof(smtpRepositorio));
        private readonly IDataAccess _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
        private readonly ILogger<GestionarNotification> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task<int> CrearNotificationServicioAsync(NotificationCreateDto dto)
        {
            await _dataAccess.AbrirConexionAsync();
            _logger.LogInformation("Iniciando creación de notificación.");
            // 1. OBTENER CONFIGURACIÓN SMTP (fuera de transacción)
            var smtpConfig = await _smtpRepositorio.GetSmtpConfigurationAsync(dto.nSmtpConfCode);
            if (smtpConfig == null)
            {
                throw new ExcepcionConsultorio("Configuración SMTP no encontrada.");
            }
            // 2. ENVIAR CORREO (fuera de transacción)
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(smtpConfig.cFromDisplayName, smtpConfig.cFromEmail));

                foreach (var email in dto.cTo)
                    message.To.Add(new MailboxAddress("", email));
                foreach (var email in dto.cToCC)
                    message.Cc.Add(new MailboxAddress("", email));
                foreach (var email in dto.cToCCO)
                    message.Bcc.Add(new MailboxAddress("", email));

                message.Subject = dto.cSubject;
                message.Body = new TextPart("plain") { Text = dto.cBody };

                using var client = new SmtpClient();
                client.Timeout = 30000; // 30 segundos
                await client.ConnectAsync(smtpConfig.cHost, smtpConfig.nPort, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpConfig.cUser, smtpConfig.cPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando correo.");
                throw new ExcepcionConsultorio($"Error al enviar correo: {ex.Message}");
            }

            // 3. GUARDAR NOTIFICACIÓN EN BD (transacción)
            try
            {
                await _dataAccess.IniciarTransaccionAsync();

                var notificationEntity = new NotificationEntity
                {
                    nSmtpConfCode = dto.nSmtpConfCode,
                    cDescription = dto.cDescription,
                    cTo = dto.cTo,
                    cToCC = dto.cToCC,
                    cToCCO = dto.cToCCO,
                    cSubject = dto.cSubject,
                    cBody = dto.cBody,
                    cBodyHtml = dto.cBodyHtml,
                    cCreatedByUser = dto.cCreatedByUser,
                    cCreatedByHost = dto.cCreatedByHost
                };

                int nNotificationCode = await _notificationRepositorio.CreateNotificationAsync(notificationEntity);

                await _dataAccess.TerminarTransaccionAsync();

                _logger.LogInformation($"Notificación creada con código {nNotificationCode}.");

                return nNotificationCode;
            }
            catch (SqlException sqlEx)
            {
                await _dataAccess.CancelarTransaccionAsync();
                _logger.LogError(sqlEx, "Error SQL al guardar notificación.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _dataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al guardar notificación.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            finally
            {
                await _dataAccess.CerrarConexionAsync();
            }
        }
    }
}
