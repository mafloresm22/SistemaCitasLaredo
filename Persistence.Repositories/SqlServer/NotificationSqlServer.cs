using Microsoft.Data.SqlClient;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class NotificationSqlServer(IDataAccess dataAccess) : INotificationRepositorio
    {
        private readonly IDataAccess _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
        public async Task<int> CreateNotificationAsync(NotificationEntity notification)
        {
            const string sp = "Usp_Notification_Insert";

            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.CommandType = CommandType.StoredProcedure;

            // OUTPUT
            comando.Parameters.Add(new SqlParameter("@nNotificationCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            });

            // INPUT
            comando.Parameters.Add(new SqlParameter("@nSmtpConfCode", SqlDbType.Int) { Value = notification.nSmtpConfCode });
            comando.Parameters.Add(new SqlParameter("@cDescription", SqlDbType.VarChar, 250) { Value = notification.cDescription });

            comando.Parameters.Add(new SqlParameter("@cTo", SqlDbType.VarChar)
            {
                Value = string.Join(",", notification.cTo)
            });

            comando.Parameters.Add(new SqlParameter("@cToCC", SqlDbType.VarChar)
            {
                Value = string.Join(",", notification.cToCC)
            });

            comando.Parameters.Add(new SqlParameter("@cToCCO", SqlDbType.VarChar)
            {
                Value = string.Join(",", notification.cToCCO)
            });

            comando.Parameters.Add(new SqlParameter("@cSubject", SqlDbType.VarChar, 250) { Value = notification.cSubject });
            comando.Parameters.Add(new SqlParameter("@cBody", SqlDbType.NVarChar) { Value = notification.cBody });
            comando.Parameters.Add(new SqlParameter("@cBodyHtml", SqlDbType.NVarChar) { Value = notification.cBodyHtml });

            comando.Parameters.Add(new SqlParameter("@cCreatedByUser", SqlDbType.VarChar, 50) { Value = notification.cCreatedByUser });
            comando.Parameters.Add(new SqlParameter("@cCreatedByHost", SqlDbType.VarChar, 50) { Value = notification.cCreatedByHost });

            // =====================================================
            // TABLE VALUED PARAMETER (Emails)
            // =====================================================
            var emailTable = new DataTable();
            emailTable.Columns.Add("cToEmail", typeof(string));
            emailTable.Columns.Add("cTypeRecipient", typeof(string));

            foreach (var email in notification.cTo)
                emailTable.Rows.Add(email, "To");

            foreach (var email in notification.cToCC)
                emailTable.Rows.Add(email, "TCC");

            foreach (var email in notification.cToCCO)
                emailTable.Rows.Add(email, "ToCCO");

            var tvpParam = new SqlParameter("@Emails", SqlDbType.Structured)
            {
                TypeName = "EmailTableType",
                Value = emailTable
            };

            comando.Parameters.Add(tvpParam);

            // EXECUTE
            await comando.ExecuteNonQueryAsync();

            return Convert.ToInt32(comando.Parameters["@nNotificationCode"].Value);
        }
    }
}
