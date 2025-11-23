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
    public class GestionarDivisionTerritorial(IDivisionTerrritorial iDivisionTerritorial, IDataAccess iDataAccess, ILogger<GestionarDivisionTerritorial> logger) : BaseService
    {
        private readonly IDivisionTerrritorial _iDivisionTerrritorialRepositorio = iDivisionTerritorial;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarDivisionTerritorial> _logger = logger;
        // =============================================================
        // Lógica de Creación
        // =============================================================

        public async Task<int> CrearDivisionTerritorialServicioAsync(DivisionTerritorialCrearDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. Normalización de campos para unicidad
                string nombreNormalizado = NormalizarCampo(dto.Nombre);
                string tipoNormalizado = NormalizarCampo(dto.Tipo);

                // 2. Validación de unicidad (Nombre + Tipo)
                bool existe = await _iDivisionTerrritorialRepositorio.VerificarSiDivisionTerritorialExisteAsync(nombreNormalizado, tipoNormalizado);
                if (existe)
                {
                    _logger.LogWarning("Intento de crear división territorial duplicada: {Nombre} - {Tipo}", nombreNormalizado, tipoNormalizado);
                    throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_DUPLICACION);
                }

                // 3. Mapeo a entidad
                var division = new DivisionTerritorial
                {
                    Nombre = nombreNormalizado,
                    Tipo = tipoNormalizado,
                    Distrito = NormalizarCampo(dto.Distrito),
                    Estado = dto.Estado
                };
                // division.ValidacionesDivisionTerritorial(); // Si existe validación de dominio

                // 4. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                int id = await _iDivisionTerrritorialRepositorio.CrearDivisionTerritorialAsync(division);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("División Territorial creada con ID: {Id}", id);
                return id;
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001) // Captura THROW de unicidad del SP
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionDivisionTerritorial(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear división territorial.");
                throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_CREACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Búsqueda
        // =============================================================

        public async Task<IEnumerable<DivisionTerritorialBuscarDto>> BuscarDivisionTerritorialServicioAsync(
            int? divisionTerritorialId = null,
            string? tipo = null,
            EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando divisiones territoriales.");

                // Opcional: Normalizar el tipo de búsqueda
                string? tipoNormalizado = tipo != null ? NormalizarCampo(tipo) : null;

                var divisiones = await _iDivisionTerrritorialRepositorio.BuscarDivisionTerritorialAsync(divisionTerritorialId, tipoNormalizado, estado);

                if (divisiones == null || !divisiones.Any())
                {
                    throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_BUSQUEDA);
                }

                // Mapeo a DTO de salida
                return divisiones.Select(d => new DivisionTerritorialBuscarDto
                {
                    DivisionTerritorialId = d.DivisionTerritorialID,
                    Nombre = d.Nombre,
                    Tipo = d.Tipo,
                    Distrito = d.Distrito,
                    Estado = (int)d.Estado
                }).ToList();
            }
            catch (ExcepcionDivisionTerritorial)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar divisiones territoriales.");
                throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarDivisionTerritorialServicioAsync(DivisionTerritorialEditarDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. Normalización de campos
                string nombreNormalizado = NormalizarCampo(dto.Nombre);
                string tipoNormalizado = NormalizarCampo(dto.Tipo);

                // 2. Validación de unicidad (excluyendo el propio ID)
                bool existe = await _iDivisionTerrritorialRepositorio.VerificarSiDivisionTerritorialExisteAsync(nombreNormalizado, tipoNormalizado);
                if (existe)
                {
                    throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_DUPLICACION);
                }

                // 3. Mapeo a entidad
                var division = new DivisionTerritorial
                {
                    DivisionTerritorialID = dto.DivisionTerritorialId,
                    Nombre = nombreNormalizado,
                    Tipo = tipoNormalizado,
                    Distrito = NormalizarCampo(dto.Distrito)
                    // Nota: El SP de Edición no suele cambiar el Estado
                };

                // 4. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iDivisionTerrritorialRepositorio.EditarDivisionTerritorialAsync(division);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("División Territorial editada con ID: {Id}", dto.DivisionTerritorialId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001 || sqlEx.Number == 50002) // 50001: Duplicidad; 50002: No encontrado
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionDivisionTerritorial(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar división territorial.");
                throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_EDICION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Cambio de Estado
        // =============================================================

        public async Task CambiarEstadoDivisionTerritorialServicioAsync(int divisionTerritorialId, EstadoGeneral nuevoEstado)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iDivisionTerrritorialRepositorio.CambiarEstadoDivisionTerritorialAsync(divisionTerritorialId, nuevoEstado);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Estado de División Territorial {Id} cambiado a {Estado}", divisionTerritorialId, nuevoEstado);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50002) // 50002: No encontrado (asumido del SP)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionDivisionTerritorial(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar el estado de la división territorial.");
                throw new ExcepcionDivisionTerritorial(ExcepcionDivisionTerritorial.ERROR_DE_ESTADO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
