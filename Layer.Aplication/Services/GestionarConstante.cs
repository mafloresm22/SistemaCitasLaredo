using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarConstante(IConstanteRepositorio iConstanteRepositorio, IDataAccess iDataAccess, ILogger<GestionarConstante> logger) : BaseService
    {
        private readonly IConstanteRepositorio _iConstanteRepositorio = iConstanteRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarConstante> _logger = logger;

        // =============================================================
        // Lógica de Búsqueda
        // =============================================================

        public async Task<IEnumerable<ConstanteBuscarDto>> BuscarConstanteServicioAsync(
            int? constanteId = null,
            int? grupoId = null,
            string? valor = null, // Se recibe como string desde la API
            string? descripcion = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando constantes con filtros.");

                var constantes = await _iConstanteRepositorio.BuscarConstanteAsync(constanteId, grupoId, valor, descripcion);

                if (constantes == null || !constantes.Any())
                {
                    throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_BUSQUEDA_CONSTANTE);
                }

                // Mapeo a DTO de salida
                var constantesDto = constantes.Select(c => new ConstanteBuscarDto
                {
                    ConstanteId = c.ConstanteID,
                    GrupoId = c.Grupo.GrupoID,
                    Valor = c.Valor,
                    Descripcion = c.Descripcion,
                    // Se asume que la entidad fue cargada con la descripción del grupo
                    GrupoDescripcion = c.Grupo.Descripcion,
                    FechaRegistro = c.FechaRegistro
                }).ToList();

                return constantesDto;
            }
            catch (ExcepcionConstante)
            {
                throw;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al buscar constantes.");
                throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_BUSQUEDA_CONSTANTE, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar constantes.");
                throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_BUSQUEDA_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Creación
        // =============================================================

        public async Task<int> CrearConstanteServicioAsync(ConstanteCrearDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionConstanteNormalizada = NormalizarCampo(dto.Descripcion);

                // 1. Validación de unicidad
                // El repositorio se encarga de convertir el valor INT a string para la verificación
                bool existe = await _iConstanteRepositorio.VerificarSiConstanteExisteAsync(dto.Descripcion, dto.Valor.ToString());
                if (existe)
                {
                    _logger.LogWarning("Intento de crear constante duplicada: {Descripcion} - {Valor}", dto.Descripcion, dto.Valor);
                    throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_DUPLICACION_DE_CONSTANTE);
                }

                // 2. Mapeo a entidad de dominio
                var constante = new Constante
                {
                    Grupo = new Grupo { GrupoID = dto.GrupoId },
                    Valor = dto.Valor,
                    Descripcion = descripcionConstanteNormalizada
                };
                // constante.ValidacionesConstante(); 

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                int id = await _iConstanteRepositorio.CrearConstanteAsync(constante);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Constante creada con ID: {Id}", id);
                return id;
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002) // 50001: Duplicidad, 50002: FK inválida (asumido del SP)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionConstante(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear constante.");
                throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_CREACION_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarConstanteServicioAsync(ConstanteEditarDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                string descripcionConstanteNormalizada = NormalizarCampo(dto.Descripcion);

                // 1. Validación de unicidad (excluyendo el registro actual)
                // Se asume que el SP del repositorio maneja la exclusión del ID en la verificación
                bool existe = await _iConstanteRepositorio.VerificarSiConstanteExisteAsync(descripcionConstanteNormalizada, dto.Valor.ToString());
                if (existe)
                {
                    _logger.LogWarning("Intento de editar la constante {Id} con datos duplicados.", dto.ConstanteId);
                    throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_DUPLICACION_DE_CONSTANTE);
                }

                // 2. Mapeo a entidad de dominio
                var constante = new Constante
                {
                    ConstanteID = dto.ConstanteId,
                    Grupo = new Grupo { GrupoID = dto.GrupoId },
                    Valor = dto.Valor,
                    Descripcion = descripcionConstanteNormalizada
                };
                // constante.ValidacionesConstante(); 

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iConstanteRepositorio.EditarConstanteAsync(constante);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Constante editada con ID: {Id}", dto.ConstanteId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002 || sqlEx.Number == 50003)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                // 50001: Duplicidad; 50002: FK inválida; 50003: No encontrado (asumido del SP)
                throw new ExcepcionConstante(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar constante.");
                throw new ExcepcionConstante(ExcepcionConstante.ERROR_DE_EDICION_CONSTANTE, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}