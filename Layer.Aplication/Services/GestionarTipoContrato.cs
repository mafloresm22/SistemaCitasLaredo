using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarTipoContrato(ITipoContratoRepositorio iTipoContratoRepositorio, IDataAccess iDataAccess, ILogger<GestionarTipoContrato> logger) : BaseService
    {
        private readonly ITipoContratoRepositorio _iTipoContratoRepositorio = iTipoContratoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarTipoContrato> _logger = logger;

        public async Task<IEnumerable<TipoContratoBuscarDto>> BuscarTipoContratoServicioAsync(
            int? tipoContratoId = null,
            string? descripcion = null,
            EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                _logger.LogInformation("Buscando tipos de contrato con filtros.");

                var tiposContrato = await _iTipoContratoRepositorio.BuscarTipoContratoAsync(tipoContratoId, descripcion, estado);

                if (tiposContrato == null || !tiposContrato.Any())
                {
                    throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_BUSQUEDA_TIPO_CONTRATO);
                }

                // Mapeo a DTO de salida
                var tiposContratoDto = tiposContrato.Select(c => new TipoContratoBuscarDto
                {
                    TipoContratoId = c.TipoContratoID,
                    Descripcion = c.Descripcion,
                    Estado = (int)c.Estado
                }).ToList();

                return tiposContratoDto;
            }
            catch (ExcepcionTipoContrato)
            {
                throw;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al buscar tipos de contrato.");
                throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_BUSQUEDA_TIPO_CONTRATO, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar tipos de contrato.");
                throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_BUSQUEDA_TIPO_CONTRATO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<TipoContratoBuscarDto>> ListarTipoContratoPorEstadoServicioAsync(EstadoGeneral estado)
        {
            // Reutilizamos el método de búsqueda principal
            return await BuscarTipoContratoServicioAsync(estado: estado);
        }

        // =============================================================
        // Lógica de Creación
        // =============================================================

        public async Task<int> CrearTipoContratoServicioAsync(TipoContratoCrearDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionTipoContratoNormalizada = NormalizarCampo(dto.Descripcion);


                // 1. Validación de unicidad
                bool existe = await _iTipoContratoRepositorio.VerificarSiTipoContratoExisteAsync(dto.Descripcion);
                if (existe)
                {
                    _logger.LogWarning("Intento de crear tipo de contrato duplicado: {Descripcion}", dto.Descripcion);
                    throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_DUPLICACION_DE_TIPO_CONTRATO);
                }

                // 2. Mapeo a entidad de dominio (con validaciones de entidad si las tuviera)
                var tipoContrato = new TipoContrato
                {
                    Descripcion = descripcionTipoContratoNormalizada,
                    Estado = dto.Estado
                };
                // tipoContrato.ValidacionesTipoContrato(); // Llamar a validaciones del dominio si existen

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                int id = await _iTipoContratoRepositorio.CrearTipoContratoAsync(tipoContrato);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Tipo de contrato creado con ID: {Id}", id);
                return id;
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001) // Captura el THROW de unicidad del SP
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionTipoContrato(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear tipo de contrato.");
                throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_CREACION_TIPO_CONTRATO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarTipoContratoServicioAsync(TipoContratoEditarDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                string descripcionTipoContratoNormalizada = NormalizarCampo(dto.Descripcion);


                // 1. Validación de unicidad
                // Usamos el ID en la verificación para excluir el propio registro
                bool existe = await _iTipoContratoRepositorio.VerificarSiTipoContratoExisteAsync(dto.Descripcion);
                if (existe)
                {
                    _logger.LogWarning("Intento de editar el tipo de contrato {Id} con descripción duplicada: {Descripcion}", dto.TipoContratoId, dto.Descripcion);
                    throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_DUPLICACION_DE_TIPO_CONTRATO);
                }

                // 2. Mapeo a entidad de dominio (se asume que no se necesitan buscar todos los datos)
                var tipoContrato = new TipoContrato
                {
                    TipoContratoID = dto.TipoContratoId,
                    Descripcion = descripcionTipoContratoNormalizada,
                    Estado = dto.Estado
                };
                // tipoContrato.ValidacionesTipoContrato(); // Llamar a validaciones del dominio si existen

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iTipoContratoRepositorio.EditarTipoContratoAsync(tipoContrato);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Tipo de contrato editado con ID: {Id}", dto.TipoContratoId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002) // 50001: Duplicidad; 50002: No encontrado (si el SP lanza ese THROW)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionTipoContrato(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar tipo de contrato.");
                throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_EDICION_TIPO_CONTRATO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Cambio de Estado
        // =============================================================

        public async Task CambiarEstadoTipoContratoServicioAsync(int tipoContratoId, EstadoGeneral nuevoEstado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                // 1. Validación de Estado (opcional: validar que el nuevo estado sea válido)
                if (nuevoEstado != EstadoGeneral.Activo && nuevoEstado != EstadoGeneral.Inactivo)
                {
                    throw new ExcepcionTipoContrato("El estado proporcionado no es un estado general válido (Activo o Inactivo).");
                }

                // 2. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iTipoContratoRepositorio.CambiarEstadoTipoContratoAsync(tipoContratoId, nuevoEstado);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Estado del tipo de contrato {Id} cambiado a {Estado}", tipoContratoId, nuevoEstado);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50002) // 50002: No encontrado (si el SP lanza ese THROW)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionTipoContrato(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar el estado del tipo de contrato.");
                throw new ExcepcionTipoContrato(ExcepcionTipoContrato.ERROR_DE_EDICION_TIPO_CONTRATO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
