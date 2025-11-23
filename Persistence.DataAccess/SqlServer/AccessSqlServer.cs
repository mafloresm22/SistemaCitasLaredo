using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Data.Common;


namespace Persistence.DataAccess.SqlServer
{
    public class AccessSqlServer(IConfiguration configuration, ILogger<AccessSqlServer> logger) : IDataAccess
    {
        private readonly string? _cadenaConexion = configuration.GetConnectionString("SqlServerConexion");
        private readonly ILogger<AccessSqlServer> _logger = logger;
        private SqlConnection? _conexion;
        private SqlTransaction? _transaccion;
        private bool _disposed = false;

        public async Task AbrirConexionAsync()
        {
            if (!_disposed) try
                {
                    if (_conexion == null)
                    {
                        _conexion = new SqlConnection(_cadenaConexion);
                        _logger.LogDebug("Conexión SQL Server creada");
                    }

                    if (_conexion.State != ConnectionState.Open)
                    {
                        await _conexion.OpenAsync();
                        _logger.LogInformation("Conexión SQL Server abierta");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error abriendo conexión SQL Server");
                    throw new ExceptionDataAccess("Error abriendo conexión", ex);
                }
            else
                throw new ObjectDisposedException(nameof(AccessSqlServer));
        }

        public async Task CerrarConexionAsync()
        {
            if (_disposed) return;

            try
            {
                if (_conexion?.State == ConnectionState.Open)
                {
                    await _conexion.CloseAsync();
                    _logger.LogDebug("Conexión SQL Server cerrada");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cerrando conexión SQL Server");
                throw new ExceptionDataAccess("Error cerrando conexión", ex);
            }
        }

        public async Task IniciarTransaccionAsync()
        {
            if (!_disposed)
            {
                if (_transaccion != null) throw new InvalidOperationException("Ya existe una transacción activa");

                try
                {
                    await AbrirConexionAsync();
                    _transaccion = _conexion!.BeginTransaction();
                    _logger.LogInformation("Transacción SQL Server iniciada");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error iniciando transacción SQL Server");
                    await CerrarConexionAsync();
                    throw new ExceptionDataAccess("Error iniciando transacción", ex);
                }
            }
            else
                throw new ObjectDisposedException(nameof(AccessSqlServer));
        }

        public async Task TerminarTransaccionAsync()
        {
            if (!_disposed)
            {
                if (_transaccion == null) throw new InvalidOperationException("No hay transacción activa");

                try
                {
                    await _transaccion.CommitAsync();
                    _logger.LogInformation("Transacción SQL Server confirmada");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error confirmando transacción SQL Server");
                    throw new ExceptionDataAccess("Error confirmando transacción", ex);
                }
                finally
                {
                    await LiberarRecursosTransaccionAsync();
                    await CerrarConexionAsync();
                }
            }
            else
                throw new ObjectDisposedException(nameof(AccessSqlServer));
        }

        public async Task CancelarTransaccionAsync()
        {
            if (_disposed) return;

            try
            {
                if (_transaccion != null)
                {
                    await _transaccion.RollbackAsync();
                    _logger.LogInformation("Transacción SQL Server cancelada");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelando transacción SQL Server");
                throw new ExceptionDataAccess("Error cancelando transacción", ex);
            }
            finally
            {
                await LiberarRecursosTransaccionAsync();
                await CerrarConexionAsync();
            }
        }

        public DbCommand CrearComando(string nombreProcedimientoAlmacenado)
        {
            if (!_disposed)
            {
                if (_conexion?.State != ConnectionState.Open)
                    throw new ExceptionDataAccess("La conexión no está abierta");

                try
                {
                    var comando = _conexion.CreateCommand();
                    comando.CommandText = nombreProcedimientoAlmacenado;
                    comando.CommandType = CommandType.StoredProcedure;

                    if (_transaccion != null)
                    {
                        comando.Transaction = _transaccion;
                    }

                    return comando;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creando comando SQL Server");
                    throw new ExceptionDataAccess("Error creando comando", ex);
                }
            }

            throw new ObjectDisposedException(nameof(AccessSqlServer));
        }

        private async Task LiberarRecursosTransaccionAsync()
        {
            if (_transaccion != null)
            {
                await _transaccion.DisposeAsync();
                _transaccion = null;
            }

            // No cerramos la conexión aquí, solo la transacción
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                // Liberar recursos administrados
                _transaccion?.Dispose();
                _conexion?.Dispose();
            }

            _transaccion = null;
            _conexion = null;
            _disposed = true;
        }

        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore();
            Dispose(disposing: false);
            GC.SuppressFinalize(this);
        }

        protected virtual async ValueTask DisposeAsyncCore()
        {
            if (_disposed) return;

            if (_transaccion != null)
            {
                await _transaccion.DisposeAsync();
                _transaccion = null;
            }

            if (_conexion != null)
            {
                await _conexion.DisposeAsync();
                _conexion = null;
            }

            _disposed = true;
        }
    }
}
