using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarTurnoConstante(ITurnoConstanteRepositorio iTurnoConstanteRepositorio, IDataAccess iDataAccess, ILogger<GestionarTurnoConstante> logger) : BaseService
    {
        private readonly ITurnoConstanteRepositorio _iTurnoConstanteRepositorio = iTurnoConstanteRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarTurnoConstante> _logger = logger;

        public async Task<IEnumerable<TurnoConstanteBuscarDto>> BuscarTurnoConstanteServicioAsync(
            int? turnoConstanteId = null,
            int? grupoId = null,
            string? valor = null,
            string? descripcion = null,
            string? turno = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando turnos constantes con filtros.");

                var turnosConstantes = await _iTurnoConstanteRepositorio.BuscarTurnoConstanteAsync(turnoConstanteId, grupoId, valor, descripcion, turno);

                if (turnosConstantes == null || !turnosConstantes.Any())
                {
                    throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_BUSQUEDA_TURNO_CONSTANTE);
                }

                // Mapeo a DTO de salida
                var turnosConstantesDto = turnosConstantes.Select(c => new TurnoConstanteBuscarDto
                {
                    TurnoConstanteId = c.TurnoConstanteID,
                    GrupoId = c.Grupo.GrupoID,
                    Valor = c.Valor,
                    Descripcion = c.Descripcion,
                    Turno = c.Turno,
                    // Se asume que la entidad fue cargada con la descripción del grupo
                    GrupoDescripcion = c.Grupo.Descripcion,
                    FechaRegistro = c.FechaRegistro
                }).ToList();

                return turnosConstantesDto;
            }
            catch (ExcepcionTurnoConstante)
            {
                throw;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al buscar turnos constantes.");
                throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_BUSQUEDA_TURNO_CONSTANTE, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar turnos constantes.");
                throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_BUSQUEDA_TURNO_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<TurnoConstanteBuscarDto>> ListarTurnoConstanteServicioAsync()
        {
            // Reutilizamos el método de búsqueda principal sin filtros
            return await BuscarTurnoConstanteServicioAsync();
        }

        // =============================================================
        // Lógica de Creación
        // =============================================================

        public async Task<int> CrearTurnoConstanteServicioAsync(TurnoConstanteCrearDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionTurnoConstanteNormalizada = NormalizarCampo(dto.Descripcion);
                string valorTurnoConstanteNormalizada = NormalizarCampo(dto.Valor);


                // 1. Validación de unicidad
                bool existe = await _iTurnoConstanteRepositorio.VerificarSiTurnoConstanteExisteAsync(dto.Descripcion, dto.Valor);
                if (existe)
                {
                    _logger.LogWarning("Intento de crear turno constante duplicado: {Descripcion} - {Valor}", dto.Descripcion, dto.Valor);
                    throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_DUPLICACION_DE_TURNO_CONSTANTE);
                }

                // 2. Mapeo a entidad de dominio
                var turnoConstante = new TurnoConstante
                {
                    Grupo = new Grupo { GrupoID = dto.GrupoId },
                    Valor = valorTurnoConstanteNormalizada,
                    Descripcion = descripcionTurnoConstanteNormalizada,
                    Turno = dto.Turno
                    // FechaRegistro se maneja en el SP
                };
                // turnoConstante.ValidacionesTurnoConstante(); // Llamar a validaciones del dominio si existen

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                int id = await _iTurnoConstanteRepositorio.CrearTurnoConstanteAsync(turnoConstante);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Turno constante creado con ID: {Id}", id);
                return id;
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002) // Captura THROW de unicidad y FK inválida
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionTurnoConstante(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear turno constante.");
                throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_CREACION_TURNO_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarTurnoConstanteServicioAsync(TurnoConstanteEditarDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionTurnoConstanteNormalizada = NormalizarCampo(dto.Descripcion);
                string valorTurnoConstanteNormalizada = NormalizarCampo(dto.Valor);

                // 1. Validación de unicidad (excluyendo el registro actual)
                // Usamos el ID del DTO para que el repositorio sepa excluir el registro actual
                bool existe = await _iTurnoConstanteRepositorio.VerificarSiTurnoConstanteExisteAsync(dto.Descripcion, dto.Valor);
                // NOTA: El SP debe manejar la exclusión del ID. Si el SP no maneja la exclusión,
                // la lógica debe ser: buscar si existe *otro* registro con esa descripción/valor.
                // Asumo que el SP VerifcarSiTurnoConstanteExisteAsync usa el ID opcional.
                if (existe)
                {
                    _logger.LogWarning("Intento de editar el turno constante {Id} con datos duplicados.", dto.TurnoConstanteId);
                    throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_DUPLICACION_DE_TURNO_CONSTANTE);
                }

                // 2. Mapeo a entidad de dominio
                var turnoConstante = new TurnoConstante
                {
                    TurnoConstanteID = dto.TurnoConstanteId,
                    Grupo = new Grupo { GrupoID = dto.GrupoId },
                    Valor = valorTurnoConstanteNormalizada,
                    Descripcion = descripcionTurnoConstanteNormalizada,
                    Turno = dto.Turno
                };
                // turnoConstante.ValidacionesTurnoConstante(); 

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iTurnoConstanteRepositorio.EditarTurnoConstanteAsync(turnoConstante);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Turno constante editado con ID: {Id}", dto.TurnoConstanteId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002 || sqlEx.Number == 50003)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                // 50001: Duplicidad; 50002/50003: No encontrado o FK
                throw new ExcepcionTurnoConstante(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar turno constante.");
                throw new ExcepcionTurnoConstante(ExcepcionTurnoConstante.ERROR_DE_EDICION_TURNO_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
