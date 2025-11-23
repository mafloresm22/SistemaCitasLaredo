using Microsoft.Data.SqlClient;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class SmtpConfigurationSqlServer(IDataAccess dataAccess) : ISmtpConfigurationRepositorio
    {
        private readonly IDataAccess _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
        public async Task<int> CreateSmtpConfigurationAsync(SmtpConfigurationEntity smtpConfiguration)
        {
            const string sp = "Usp_SmtpConfiguration_Insert";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@nSmtpConfCode", SqlDbType.Int) { Direction = ParameterDirection.Output });
            comando.Parameters.Add(new SqlParameter("@cDescription", SqlDbType.NVarChar, 250) { Value = smtpConfiguration.cDescription });
            comando.Parameters.Add(new SqlParameter("@cHost", SqlDbType.NVarChar, 250) { Value = smtpConfiguration.cHost });
            comando.Parameters.Add(new SqlParameter("@nPort", SqlDbType.Int) { Value = smtpConfiguration.nPort });
            comando.Parameters.Add(new SqlParameter("@bUseSsl", SqlDbType.Bit) { Value = smtpConfiguration.bUseSsl });
            comando.Parameters.Add(new SqlParameter("@cUser", SqlDbType.VarChar, 250) { Value = smtpConfiguration.cUser });
            comando.Parameters.Add(new SqlParameter("@cPassword", SqlDbType.NVarChar) { Value = smtpConfiguration.cPassword });
            comando.Parameters.Add(new SqlParameter("@cFromDisplayName", SqlDbType.VarChar, 100) { Value = smtpConfiguration.cFromDisplayName });
            comando.Parameters.Add(new SqlParameter("@cFromEmail", SqlDbType.VarChar, 250) { Value = smtpConfiguration.cFromEmail });
            comando.Parameters.Add(new SqlParameter("@bIsActive", SqlDbType.Bit) { Value = smtpConfiguration.bIsActive });
            comando.Parameters.Add(new SqlParameter("@cCreatedByUser", SqlDbType.VarChar, 50) { Value = smtpConfiguration.cCreatedByUser });
            comando.Parameters.Add(new SqlParameter("@cCreatedByHost", SqlDbType.VarChar, 50) { Value = smtpConfiguration.cCreatedByHost });
            comando.Parameters.Add(new SqlParameter("@nAccountTypeCode", SqlDbType.Int) { Value = smtpConfiguration.nAccountTypeCode });
            comando.Parameters.Add(new SqlParameter("@nDailyLimit", SqlDbType.Int) { Value = smtpConfiguration.nDailyLimit });

            var filaAfectada = await comando.ExecuteNonQueryAsync();
            int idAccount = Convert.ToInt32(comando.Parameters["@nSmtpConfCode"].Value);
            return filaAfectada > 0 ? idAccount : 0;
        }
        public async Task<SmtpConfigurationEntity?> GetSmtpConfigurationAsync(int nSmtpConfigurationCode)
        {
            const string sp = "Usp_SmtpConfiguration_Get";

            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@nSmtpConfCode", SqlDbType.Int) { Value = nSmtpConfigurationCode });

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new SmtpConfigurationEntity
                {
                    nSmtpConfCode = reader.GetInt32(reader.GetOrdinal("nSmtpConfCode")),
                    cDescription = reader.GetString(reader.GetOrdinal("cDescription")),
                    cHost = reader.GetString(reader.GetOrdinal("cHost")),
                    nPort = reader.GetInt32(reader.GetOrdinal("nPort")),
                    bUseSsl = reader.GetBoolean(reader.GetOrdinal("bUseSsl")),
                    cUser = reader.GetString(reader.GetOrdinal("cUser")),
                    cPassword = reader.GetString(reader.GetOrdinal("cPassword")),
                    cFromDisplayName = reader.GetString(reader.GetOrdinal("cFromDisplayName")),
                    cFromEmail = reader.GetString(reader.GetOrdinal("cFromEmail")),
                    bIsActive = reader.GetBoolean(reader.GetOrdinal("bIsActive")),
                    dRegistrationDate = reader.GetDateTime(reader.GetOrdinal("dRegistrationDate")),
                    cCreatedByUser = reader.GetString(reader.GetOrdinal("cCreatedByUser")),
                    cCreatedByHost = reader.GetString(reader.GetOrdinal("cCreatedByHost")),
                    nAccountTypeCode = reader.GetInt32(reader.GetOrdinal("nAccountTypeCode")),
                    nDailyLimit = reader.GetInt32(reader.GetOrdinal("nDailyLimit"))
                };
            }

            return null;
        }
    }
}
