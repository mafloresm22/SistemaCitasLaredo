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
    public class GestionarEspecialidad(IEspecialidadRepositorio iEspecialidadRepositorio, IDataAccess iDataAccess, ILogger<GestionarEspecialidad> logger) : BaseService
    {
        private readonly IEspecialidadRepositorio _iEspecialidadRepositorio = iEspecialidadRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarEspecialidad> _logger = logger;

        public async Task<int> CrearEspecialidadServicioAsync(EspecialidadCrearDto especialidadCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionEspecialidadNormalizada = NormalizarCampo(especialidadCrearDto.Descripcion);

            var especialidadExistente = await _iEspecialidadRepositorio.VerificarSiEspecialidadExistePorDescripcionAsync(especialidadCrearDto.Descripcion);
            if (especialidadExistente)
            {
                _logger.LogInformation("La especialidad ya existe. La creación se finalizo");
                throw new ExcepcionEspecialidad($"{ExcepcionEspecialidad.ERROR_DE_DUPLICACION_DE_ESPECIALIDAD}{especialidadCrearDto.Descripcion}");
            }

            _logger.LogInformation("Creando especialidad...");
            var especialidad = new Especialidad
            {
                Servicio = new Servicio { ServicioID = especialidadCrearDto.ServicioId },
                Descripcion = descripcionEspecialidadNormalizada,
                MontoEspecialidad = especialidadCrearDto.MontoEspecialidad,
                LimiteCitasDiarias = especialidadCrearDto.LimiteCitasDiarias,
                Estado = (EstadoGeneral)especialidadCrearDto.Estado
            };
            especialidad.ValidacionesEspecialidad();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var id = await _iEspecialidadRepositorio.CrearEspecialidadAsync(especialidad);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear la especialidad, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_CREACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear la especialidad");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_CREACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<Especialidad>> BuscarEspecialidadAsync(int? especialidadId = null, int? servicioId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando especialidad con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                // NOTA: Esta llamada ya incluye el servicioId en los filtros de búsqueda iniciales.
                var especialidades = await _iEspecialidadRepositorio.BuscarEspecialidadAsync(especialidadId, servicioId, descripcion, estado);

                if (especialidades != null && especialidades.Any())
                {
                    return especialidades;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ID en conflicto con otros campos.
                if (especialidadId.HasValue)
                {
                    // Buscamos el especialidad SOLAMENTE por ID para verificar su existencia y obtener sus datos reales.
                    // La llamada debe pasar null a los otros parámetros. (Se asume que la firma fue ajustada)
                    var especialidadesSoloId = await _iEspecialidadRepositorio.BuscarEspecialidadAsync(especialidadId, null, null, null);
                    var especialidadUnico = especialidadesSoloId?.FirstOrDefault();

                    if (especialidadUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.

                        // Conflicto de Descripción
                        if (!string.IsNullOrEmpty(descripcion) && !especialidadUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {especialidadId.Value} existe, pero la descripción proporcionada '{descripcion}' no coincide con la real '{especialidadUnico.Descripcion}'.");
                            throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_ESPECIALIDAD);
                        }

                        // Conflicto de Estado
                        if (estado.HasValue && especialidadUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {especialidadId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{especialidadUnico.Estado}'.");
                            throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_ID_Y_ESTADO_ASOCIADO_ESPECIALIDAD);
                        }

                        // === NUEVA VALIDACIÓN: Conflicto de Servicio ===
                        //if (servicioId.HasValue)
                        //{
                        //    // Llamamos al repositorio para verificar la tabla intermedia ServicioEspecialidad
                        //    var estaAsociadaAlServicio = await _iEspecialidadRepositorio.VerificarAsociacionServicioAsync(especialidadId.Value, servicioId.Value);

                        //    if (!estaAsociadaAlServicio)
                        //    {
                        //        _logger.LogWarning($"El ID de especialidad {especialidadId.Value} existe, pero no está asociado al Servicio ID '{servicioId.Value}' proporcionado.");
                        //        // Se asume que esta constante de error existe o la crea
                        //        throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_ID_Y_SERVICIO_ASOCIADO_ESPECIALIDAD);
                        //    }
                        //}
                        // ===============================================

                        // Si el ID es válido y no hay conflictos con los demás filtros (descripción, estado, servicio), 
                        // el fallo debe haber sido que el filtro del servicioId en la búsqueda primaria devolvió 0.
                        // Ya no necesitamos retornar aquí, el código continuará para lanzar el FALLBACK si es necesario.
                    }
                }

                // 3. CASO 2: Descripción en conflicto con el Estado (Solo si no se usó el ID).
                // ... (el resto del código sigue igual)

                // 4. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar la especialidad, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_BUSQUEDA);
            }
            catch (ExcepcionEspecialidad)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar la especialidad.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_BUSQUEDA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarEspecialidadServicioAsync(EspecialidadEditarDto especialidadEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionEspecialidadNormalizada = NormalizarCampo(especialidadEditarDto.Descripcion);

            var especialidadExistente = await _iEspecialidadRepositorio.BuscarEspecialidadAsync(especialidadEditarDto.EspecialidadId);

            var especialidadUnica = especialidadExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (especialidadUnica == null)
            {
                _logger.LogWarning("No se encontró la especialidad con ID {EspecialidadId}.", especialidadEditarDto.EspecialidadId);
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_BUSQUEDA);
            }
            var especialidad = new Especialidad
            {
                EspecialidadID = especialidadEditarDto.EspecialidadId,
                Servicio = new Servicio { ServicioID = especialidadUnica.Servicio.ServicioID },
                Descripcion = descripcionEspecialidadNormalizada,
                MontoEspecialidad = especialidadEditarDto.MontoEspecialidad,
                LimiteCitasDiarias = especialidadEditarDto.LimiteCitasDiarias,
                Estado = especialidadUnica.Estado
            };
            especialidad.ValidacionesEspecialidad();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando especialidad...");
                await _iEspecialidadRepositorio.EditarEspecialidadAsync(especialidad);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar la especialidad, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_EDICION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar la especialidad");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoEspecialidadServicioAsync(int especialidadId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando especialidad...");
                await _iEspecialidadRepositorio.CambiarEstadoEspecialidadAsync(especialidadId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Especialidad Cambiada con éxito. ID de la especialidad: {especialidadId}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al Cambiar la especialidad, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al Cambiar la especialidad");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<EspecialidadListarDto>> ListarEspecialidadesPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando especialidades...");
                var especialidades = await _iEspecialidadRepositorio.ListarEspecialidadesPorEstadoAsync(estado);
                if (especialidades == null || especialidades.Count == 0)
                {
                    _logger.LogInformation("No se encontraron especialidades.");
                    throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
                }
                var listaEspecialidadesDto = especialidades.Select(c => new EspecialidadListarDto
                {
                    EspecialidadId = c.EspecialidadID,
                    Servicio = c.Servicio.Descripcion,
                    Descripcion = c.Descripcion,
                    LimiteCitasDiarias = c.LimiteCitasDiarias,
                    MontoEspecialidad = c.MontoEspecialidad,
                }).ToList();
                return listaEspecialidadesDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar las especialidades, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar las especialidades");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<List<EspecialidadListarPorNombreDto>> ListarEspecialidadesPorNombreServicioAsync()
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando especialidades...");
                var especialidades = await _iEspecialidadRepositorio.ListarEspecialidadesPorNombreAsync();
                if (especialidades == null || especialidades.Count == 0)
                {
                    _logger.LogInformation("No se encontraron especialidades.");
                    throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
                }
                var listaEspecialidadesDto = especialidades.Select(c => new EspecialidadListarPorNombreDto
                {
                    EspecialidadId = c.EspecialidadID,
                    Descripcion = c.Descripcion
                }).ToList();
                return listaEspecialidadesDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar las especialidades, el error tiene relación con la base de datos.");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar las especialidades");
                throw new ExcepcionEspecialidad(ExcepcionEspecialidad.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
