using Microsoft.Data.SqlClient;
using NotiBridge.Entities.Model;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class AccountTypeSqlServer(IDataAccess dataAccess) : IAccountTypeRepositorio
    {
        private readonly IDataAccess _dataAccess = dataAccess ?? throw new ArgumentNullException(nameof(dataAccess));
        public async Task<int> CreateAccountTypeAsync(AccountTypeEntity accountType)
        {
            const string sp = "USP_AccountType_Insert";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@nAccountTypeCode", SqlDbType.Int) { Direction = ParameterDirection.Output });
            comando.Parameters.Add(new SqlParameter("@cDescription", SqlDbType.VarChar, size: 50) { Value = accountType.cDescription });
            comando.Parameters.Add(new SqlParameter("@nState", SqlDbType.Int) { Value = accountType.nState });
            comando.Parameters.Add(new SqlParameter("@cCreatedByUser", SqlDbType.VarChar, 50) { Value = accountType.cCreatedByUser });
            comando.Parameters.Add(new SqlParameter("@cCreatedByHost", SqlDbType.VarChar, 50) { Value = accountType.cCreatedByHost });
            var filaAfectada = await comando.ExecuteNonQueryAsync();
            int idAccount = Convert.ToInt32(comando.Parameters["@nAccountTypeCode"].Value);
            return filaAfectada > 0 ? idAccount : 0;
        }
        public async Task<bool> UpdateAccountTypeAsync(AccountTypeEntity accountType)
        {
            const string sp = "USP_AccountType_Update";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@nAccountTypeCode", SqlDbType.Int) { Value = accountType.nAccountTypeCode });
            comando.Parameters.Add(new SqlParameter("@cDescription", SqlDbType.VarChar, size: 50) { Value = accountType.cDescription });
            comando.Parameters.Add(new SqlParameter("@nState", SqlDbType.Int) { Value = accountType.nState });
            comando.Parameters.Add(new SqlParameter("@cUpdatedByUser", SqlDbType.VarChar, 50) { Value = accountType.cCreatedByUser });
            comando.Parameters.Add(new SqlParameter("@cUpdatedByHost", SqlDbType.VarChar, 50) { Value = accountType.cCreatedByHost });
            comando.Parameters.Add(new SqlParameter("@Error", SqlDbType.VarChar, 30) { Direction = ParameterDirection.Output, Value = "" });
            var filaAfectada = await comando.ExecuteNonQueryAsync();
            string error = Convert.ToString(comando.Parameters["@Error"].ToString());

            if (!string.IsNullOrEmpty(error)) throw new Exception(error);

            return filaAfectada > 0;
        }
        public async Task<bool> DeleteAccountTypeAsync(int nAccountTypeCode)
        {
            const string sp = "USP_AccountType_Delete_Fisico";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@nAccountTypeCode", SqlDbType.Int) { Value = nAccountTypeCode });
            comando.Parameters.Add(new SqlParameter("@Error", SqlDbType.VarChar, 30) { Direction = ParameterDirection.Output, Value = "" });
            var filaAfectada = await comando.ExecuteNonQueryAsync();
            string error = Convert.ToString(comando.Parameters["@Error"].ToString());

            if (!string.IsNullOrEmpty(error)) throw new Exception(error);

            return filaAfectada > 0;
        }
        public async Task<AccountTypeEntity?> GetAccountTypeAsync(int nAccountTypeCode)
        {
            const string sp = "USP_AccountType_Delete_Fisico";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@nAccountTypeCode", SqlDbType.Int) { Value = nAccountTypeCode });

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new AccountTypeEntity
                {
                    nAccountTypeCode = reader.GetInt32(reader.GetOrdinal("nAccountTypeCode")),
                    cDescription = reader.GetString(reader.GetOrdinal("cDescription")),
                    nState = reader.GetInt32(reader.GetOrdinal("nState")),
                    dRegistrationDate = reader.GetDateTime(reader.GetOrdinal("dRegistrationDate")),
                    cCreatedByUser = reader.GetString(reader.GetOrdinal("cCreatedByUser")),
                    cCreatedByHost = reader.GetString(reader.GetOrdinal("cCreatedByHost")),
                    dUpdatedDate = reader.GetDateTime(reader.GetOrdinal("dUpdatedDate")),
                    cUpdatedByUser = reader.GetString(reader.GetOrdinal("cUpdatedByUser")),
                    cUpdatedByHost = reader.GetString(reader.GetOrdinal("cUpdatedByHost")),
                };
            }
            return null;
        }
        public async Task<IEnumerable<AccountTypeEntity>> GetAccountTypesAsync()
        {
            const string sp = "dbo.SpListarConsultoriosPorEstado";
            using var dbComando = _dataAccess.CrearComando(sp);
            var comando = (SqlCommand)dbComando;
            using var reader = await comando.ExecuteReaderAsync();
            var listAccountTypes = new List<AccountTypeEntity>();
            while (await reader.ReadAsync())
            {
                var account = new AccountTypeEntity
                {
                    nAccountTypeCode = reader.GetInt32(reader.GetOrdinal("nAccountTypeCode")),
                    cDescription = reader.GetString(reader.GetOrdinal("cDescription")),
                    nState = reader.GetInt32(reader.GetOrdinal("nState")),
                    dRegistrationDate = reader.GetDateTime(reader.GetOrdinal("dRegistrationDate")),
                    cCreatedByUser = reader.GetString(reader.GetOrdinal("cCreatedByUser")),
                    cCreatedByHost = reader.GetString(reader.GetOrdinal("cCreatedByHost")),
                    dUpdatedDate = reader.GetDateTime(reader.GetOrdinal("dUpdatedDate")),
                    cUpdatedByUser = reader.GetString(reader.GetOrdinal("cUpdatedByUser")),
                    cUpdatedByHost = reader.GetString(reader.GetOrdinal("cUpdatedByHost")),
                };
                listAccountTypes.Add(account);
            }
            return listAccountTypes;
        }
    }
}
