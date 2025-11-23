using System.Data.Common;

namespace Persistence.DataAccess
{
    public interface IDataAccess : IDisposable, IAsyncDisposable
    {
        //abrir,cerrar,,iniciar,terminar,cancelar,comando para SQL
        Task AbrirConexionAsync();
        Task CerrarConexionAsync();
        Task IniciarTransaccionAsync();
        Task TerminarTransaccionAsync();
        Task CancelarTransaccionAsync();
        public DbCommand CrearComando(string nombreProcedimientoAlmacenado);
    }
}
