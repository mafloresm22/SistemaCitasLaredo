using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IUsuarioRepositorio
    {
        // en caso escale de más sera muy recomendado crear objetos de filtro Usar un objeto de filtro (más limpio si crece la búsqueda)
        // Si vas a tener varios filtros en el futuro, esto escala mejor: crear una clase filtro y llamarla asi:
        //Task<IEnumerable<Usuario>> BuscarUsuariosAsync(FiltroUsuario filtro);

        Task<bool> VerificarSiUsuarioExistePorNombreAsync(string nombreUsuario);
        Task<IEnumerable<Usuario>> BuscarUsuariosAsync(
            int? usuarioId = null,
            string? nombreUsuario = null,
            EstadoGeneral? estado = null);
        Task<int> CrearUsuarioAsync(Usuario usuario);
        Task EditarUsuarioAsync(Usuario usuario);
        Task CambiarEstadoUsuarioAsync(int usuarioId, EstadoGeneral nuevoEstado);
        Task<List<Usuario>> ListarUsuariosPorEstadoAsync(EstadoGeneral estado);
        Task<Usuario?> ObtenerUsuarioParaLoginAsync(string usuarioNombre);
        Task<Paciente?> ObtenerUsuarioPacienteParaLoginAsync(string usuarioNombre);

        //Task<bool> VerificarCredencialesAsync(string nombreUsuario, string contrasena);

        //Task CambiarContrasenaAsync(int usuarioId, byte[] passwordHash, byte[] passwordSalt);

        //// 3. Helper para autenticación (necesario para obtener hash y salt del usuario)
        //Task<Usuario> ObtenerUsuarioPorNombreAsync(string nombreUsuario);
    }
}
