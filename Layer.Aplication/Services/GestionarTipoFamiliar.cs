using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.Services
{
    public class GestionarTipoFamiliar (ITipoFamiliarRepositorio iTipoFamiliarRepositorio, IDataAccess iDataAccess, ILogger <GestionarTipoFamiliar> logger)
    {
        private readonly ITipoFamiliarRepositorio _iTipoFamiliarRepositorio = iTipoFamiliarRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarTipoFamiliar> _logger = logger;

        private string NormalizarCampo(string valor) => valor?.Trim().ToUpperInvariant() ?? string.Empty;

        public async Task<int> CrearTipoFamiliarServicioAsync(TipoFamiliarCrearDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionNormalizada = NormalizarCampo(dto.Descripcion);

            var existente = await _iTipoFamiliarRepositorio.VerificarExistenciaTipoFamiliarAsync(descripcionNormalizada);
            if (existente)
            {
                _logger.LogInformation("El tipo familiar ya existe. Se cancela la creación.");
                throw new ExcepcionTipoFamiliar($"Ya existe un tipo familiar con la descripción: {descripcionNormalizada}");
            }

            var entidad = new TipoFamiliar
            {
                Descripcion = descripcionNormalizada,
                Estado = (EstadoGeneral)dto.Estado
            };

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var id = await _iTipoFamiliarRepositorio.CrearAsync(entidad);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear tipo familiar (SQL).");
                throw new ExcepcionTipoFamiliar("Error al crear tipo familiar.");
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear tipo familiar.");
                throw new ExcepcionTipoFamiliar("Error al crear tipo familiar.");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<TipoFamiliar>> BuscarTipoFamiliarServicioAsync(int? tipoFamiliarId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando tipo familiar con filtros...");

                var resultados = await _iTipoFamiliarRepositorio.BuscarAsync(tipoFamiliarId, descripcion, estado.HasValue ? (int?)estado.Value : null);

                if (resultados != null && resultados.Any())
                {
                    return resultados;
                }

                throw new ExcepcionTipoFamiliar("No se encontraron registros de tipo familiar con los filtros aplicados.");
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al buscar tipo familiar.");
                throw new ExcepcionTipoFamiliar("Error al buscar tipo familiar.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar tipo familiar.");
                throw new ExcepcionTipoFamiliar("Error al buscar tipo familiar.");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarTipoFamiliarServicioAsync(TipoFamiliarEditarDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionNormalizada = NormalizarCampo(dto.Descripcion);

            var existente = await _iTipoFamiliarRepositorio.BuscarAsync(dto.TipoFamiliarID);
            var registro = existente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (registro == null)
            {
                _logger.LogWarning("No se encontró el tipo familiar con ID {TipoFamiliarID}.", dto.TipoFamiliarID);
                throw new ExcepcionTipoFamiliar("No se encontró el tipo familiar para editar.");
            }

            var entidad = new TipoFamiliar
            {
                TipoFamiliarID = dto.TipoFamiliarID,
                Descripcion = descripcionNormalizada,
                Estado = (EstadoGeneral)dto.Estado
            };

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando tipo familiar...");
                await _iTipoFamiliarRepositorio.EditarAsync(entidad);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error SQL al editar tipo familiar.");
                throw new ExcepcionTipoFamiliar("Error al editar tipo familiar.");
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar tipo familiar.");
                throw new ExcepcionTipoFamiliar("Error al editar tipo familiar.");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoTipoFamiliarServicioAsync(int tipoFamiliarId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // Validar existencia antes de cualquier cosa
                var existente = await _iTipoFamiliarRepositorio.BuscarAsync(tipoFamiliarId, null, null);
                var entidad = existente.FirstOrDefault();

                if (entidad == null)
                {
                    _logger.LogWarning("No se encontró el tipo familiar con ID {TipoFamiliarID}.", tipoFamiliarId);
                    throw new ExcepcionTipoFamiliar(ExcepcionTipoFamiliar.ERROR_DE_BUSQUEDA);
                }

                await _iDataAccess.IniciarTransaccionAsync();

                _logger.LogInformation("Cambiando estado del tipo familiar...");

                await _iTipoFamiliarRepositorio.CambiarEstadoTipoFamiliarAsync(tipoFamiliarId, estado);

                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Tipo familiar cambiado con éxito. ID: {Id}", tipoFamiliarId);

                return true;
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error SQL al cambiar el estado del tipo familiar.");
                throw new ExcepcionTipoFamiliar(ExcepcionTipoFamiliar.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar el estado del tipo familiar.");
                throw new ExcepcionTipoFamiliar(ExcepcionTipoFamiliar.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

    }
}
