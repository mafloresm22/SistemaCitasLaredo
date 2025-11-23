using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
namespace Layer.Aplication.Services
{
    public class GestionarGrupo(IGrupoRepositorio iGrupoRepositorio, IDataAccess iDataAccess, ILogger<GestionarGrupo> logger) : BaseService
    {
        private readonly IGrupoRepositorio _iGrupoRepositorio = iGrupoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarGrupo> _logger = logger;

        // =============================================================
        // Lógica de Búsqueda
        // =============================================================

        public async Task<IEnumerable<GrupoBuscarDto>> BuscarGrupoServicioAsync(
            int? grupoId = null,
            string? descripcion = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando grupos con filtros.");

                var grupos = await _iGrupoRepositorio.BuscarGrupoAsync(grupoId, descripcion);

                if (grupos == null || !grupos.Any())
                {
                    throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_BUSQUEDA_GRUPO);
                }

                // Mapeo a DTO de salida
                var gruposDto = grupos.Select(c => new GrupoBuscarDto
                {
                    GrupoId = c.GrupoID,
                    Descripcion = c.Descripcion,
                    FechaRegistro = c.FechaRegistro
                }).ToList();

                return gruposDto;
            }
            catch (ExcepcionGrupo)
            {
                // Relanza excepciones de negocio
                throw;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al buscar grupos.");
                throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_BUSQUEDA_GRUPO, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar grupos.");
                throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_BUSQUEDA_GRUPO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Creación
        // =============================================================

        public async Task<int> CrearGrupoServicioAsync(GrupoCrearDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionGrupoNormalizada = NormalizarCampo(dto.Descripcion);


                // 1. Validación de unicidad
                bool existe = await _iGrupoRepositorio.VerificarSiGrupoExisteAsync(dto.Descripcion);
                if (existe)
                {
                    _logger.LogWarning("Intento de crear grupo duplicado: {Descripcion}", dto.Descripcion);
                    throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_DUPLICACION_DE_GRUPO);
                }

                // 2. Mapeo a entidad de dominio
                var grupo = new Grupo
                {
                    Descripcion = descripcionGrupoNormalizada
                    // FechaRegistro se maneja en el SP/BD
                };
                // grupo.ValidacionesGrupo(); // Llamar a validaciones del dominio si existen

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                int id = await _iGrupoRepositorio.CrearGrupoAsync(grupo);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Grupo creado con ID: {Id}", id);
                return id;
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001) // Captura THROW de unicidad del SP
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionGrupo(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear grupo.");
                throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_CREACION_GRUPO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarGrupoServicioAsync(GrupoEditarDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionGrupoNormalizada = NormalizarCampo(dto.Descripcion);


                // 1. Validación de unicidad (se asume que el repositorio ya maneja la exclusión del ID)
                bool existe = await _iGrupoRepositorio.VerificarSiGrupoExisteAsync(dto.Descripcion);
                if (existe)
                {
                    _logger.LogWarning("Intento de editar el grupo {Id} con descripción duplicada.", dto.GrupoId);
                    throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_DUPLICACION_DE_GRUPO);
                }

                // 2. Mapeo a entidad de dominio
                var grupo = new Grupo
                {
                    GrupoID = dto.GrupoId,
                    Descripcion = descripcionGrupoNormalizada
                };
                // grupo.ValidacionesGrupo(); 

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iGrupoRepositorio.EditarGrupoAsync(grupo);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Grupo editado con ID: {Id}", dto.GrupoId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002) // 50001: Duplicidad; 50002: No encontrado
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionGrupo(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar grupo.");
                throw new ExcepcionGrupo(ExcepcionGrupo.ERROR_DE_EDICION_GRUPO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
