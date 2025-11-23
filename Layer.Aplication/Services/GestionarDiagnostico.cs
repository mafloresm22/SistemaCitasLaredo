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
    public class GestionarDiagnostico(IDiagnosticoRepositorio iDiagnosticoRepositorio, IDataAccess iDataAccess, ILogger<GestionarDiagnostico> logger)
    {
        private readonly IDiagnosticoRepositorio _iDiagnosticoRepositorio = iDiagnosticoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarDiagnostico> _logger = logger;

        public async Task<int> CrearDiagnosticoServicioAsync(DiagnosticoCrearDto diagnosticoCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            _logger.LogInformation("Creando diagnostico");
            var diagnostico = new Diagnostico
            {
                // 1. ASIGNAR CLAVE PRIMITIVA (SOLUCIÓN AL ERROR SQL)
                CitaID = diagnosticoCrearDto.CitaId,

                // 2. INICIALIZAR GRAFO DE NAVEGACIÓN COMPLETO (SOLUCIÓN A POSIBLES NRE EN VALIDACIÓN)
                Cita = new Cita
                {
                    CitaID = diagnosticoCrearDto.CitaId,
                    // Inicializar DetalleCita y Paciente para que ValidarPaciente() no falle
                    DetalleCita = new DetalleCita
                    {
                        Paciente = new Paciente { PacienteID = diagnosticoCrearDto.PacienteId }
                    }
                },

                // 3. ASIGNAR PACIENTE (para la validación que requiere la propiedad Paciente)
                Paciente = new Paciente { PacienteID = diagnosticoCrearDto.PacienteId },

                Descripcion = diagnosticoCrearDto.Descripcion,
                FechaRegistro = diagnosticoCrearDto.FechaRegistro,
                Estado = (EstadoGeneral)diagnosticoCrearDto.Estado
            };
            diagnostico.ValidacionesDiagnostico();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var idDiagnostico = await _iDiagnosticoRepositorio.CrearDiagnosticoAsync(diagnostico);
                await _iDataAccess.TerminarTransaccionAsync();
                return idDiagnostico;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al crear diagnostico: {Message}", SqlEx.Message);
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_CREACION_DIAGNOSTICO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear diagnostico: {Message}", ex.Message);
                throw new ExcepcionDiagnostico($"{ExcepcionDiagnostico.ERROR_DE_CREACION_DIAGNOSTICO} {ex.Message}");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        private static List<DiagnosticoBuscarDto> MapearADiagnosticoBuscarDto(IEnumerable<Diagnostico> diagnosticos)
        {
            return diagnosticos.Select(d => new DiagnosticoBuscarDto
            {
                DiagnosticoId = d.DiagnosticoID,

                // Uso de operadores seguros para evitar NRE:
                CitaId = d.Cita?.CitaID ?? 0,
                PacienteId = d.Cita?.DetalleCita?.Paciente?.PacienteID ?? 0,
                PacienteNombre = d.Cita?.DetalleCita?.Paciente?.Nombres ?? string.Empty,
                PacientePaterno = d.Cita?.DetalleCita?.Paciente?.Paterno ?? string.Empty,
                PacienteMaterno = d.Cita?.DetalleCita?.Paciente?.Materno ?? string.Empty,
                DoctorId = d.Cita?.DoctorConsultorioHorario?.Doctor?.DoctorID ?? 0,
                DoctorNombre = d.Cita?.DoctorConsultorioHorario?.Doctor?.Nombres ?? string.Empty,
                DoctorPaterno = d.Cita?.DoctorConsultorioHorario?.Doctor?.Paterno ?? string.Empty,
                DoctorMaterno = d.Cita?.DoctorConsultorioHorario?.Doctor?.Materno ?? string.Empty,

                Descripcion = d.Descripcion,
                FechaRegistro = d.FechaRegistro,
                Estado = (int)d.Estado
            }).ToList();
        }

        public async Task<IEnumerable<DiagnosticoBuscarDto>> BuscarDiagnosticoServicioAsync(
        int? diagnosticoId = null,
        int? citaId = null,
        int? pacienteId = null,
        DateTime? fechaRegistro = null,
        EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando diagnóstico con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                var diagnosticos = await _iDiagnosticoRepositorio.BuscarDiagnosticoAsync(
                    diagnosticoId,
                    citaId,
                    pacienteId,
                    fechaRegistro,
                    estado);

                if (diagnosticos != null && diagnosticos.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    return MapearADiagnosticoBuscarDto(diagnosticos);
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: DiagnosticoId está presente. Verificamos si existe SÓLO por ID.
                if (diagnosticoId.HasValue)
                {
                    // Búsqueda solo por ID. Los otros filtros son NULL.
                    var diagnosticoSoloId = await _iDiagnosticoRepositorio.BuscarDiagnosticoAsync(diagnosticoId, null, null, null, null);
                    var diagnosticoUnico = diagnosticoSoloId?.FirstOrDefault();

                    if (diagnosticoUnico != null)
                    {
                        // Conflicto 2a: ID vs CitaID
                        if (citaId.HasValue && diagnosticoUnico.Cita.CitaID != citaId.Value)
                        {
                            _logger.LogWarning($"El ID {diagnosticoId.Value} existe, pero el CitaID proporcionado '{citaId.Value}' no coincide.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_ID_Y_CITA_ASOCIADO_DIAGNOSTICO);
                        }

                        // Conflicto 2b: ID vs PacienteID
                        // Asumiendo que el campo PacienteID se carga en el mapeo de la Entidad.
                        if (pacienteId.HasValue && diagnosticoUnico.Cita.DetalleCita.Paciente.PacienteID != pacienteId.Value)
                        {
                            _logger.LogWarning($"El ID {diagnosticoId.Value} existe, pero el PacienteID proporcionado '{pacienteId.Value}' no coincide con el real '{diagnosticoUnico.Cita.DetalleCita.Paciente.PacienteID}'.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_ID_Y_PACIENTE_ASOCIADO_DIAGNOSTICO);
                        }

                        // Conflicto 2c: ID vs FechaRegistro
                        if (fechaRegistro.HasValue && diagnosticoUnico.FechaRegistro.Date != fechaRegistro.Value.Date)
                        {
                            _logger.LogWarning($"El ID {diagnosticoId.Value} existe, pero la Fecha de Registro proporcionada '{fechaRegistro.Value.Date}' no coincide.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_ID_Y_FECHA_ASOCIADO_DIAGNOSTICO);
                        }

                        // Conflicto 2d: ID vs Estado
                        if (estado.HasValue && diagnosticoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {diagnosticoId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{diagnosticoUnico.Estado}'.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_ID_Y_ESTADO_ASOCIADO_DIAGNOSTICO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado (el diagnóstico soloId)
                        return MapearADiagnosticoBuscarDto(diagnosticoSoloId);
                    }
                }

                // 3. CASO 2: DiagnosticoId y CitaId NO están presentes, pero PacienteId SÍ está presente.
                if (!diagnosticoId.HasValue && !citaId.HasValue && pacienteId.HasValue)
                {
                    // Búsqueda solo por PacienteID.
                    var diagnosticoSoloPaciente = await _iDiagnosticoRepositorio.BuscarDiagnosticoAsync(null, null, pacienteId, null, null);
                    var diagnosticoUnico = diagnosticoSoloPaciente?.FirstOrDefault();

                    if (diagnosticoUnico != null)
                    {
                        // Conflicto 3a: PacienteID vs FechaRegistro
                        if (fechaRegistro.HasValue && diagnosticoUnico.FechaRegistro.Date != fechaRegistro.Value.Date)
                        {
                            _logger.LogWarning($"El PacienteID '{pacienteId.Value}' existe, pero la Fecha de Registro proporcionada '{fechaRegistro.Value.Date}' no coincide.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_PACIENTE_Y_FECHA_ASOCIADO_DIAGNOSTICO);
                        }

                        // Conflicto 3b: PacienteID vs Estado
                        if (estado.HasValue && diagnosticoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El PacienteID '{pacienteId.Value}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_PACIENTE_Y_ESTADO_ASOCIADO_DIAGNOSTICO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado
                        return MapearADiagnosticoBuscarDto(diagnosticoSoloPaciente);
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el diagnóstico, el error tiene relación con la base de datos.");
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO, sqlEx);
            }
            catch (ExcepcionDiagnostico)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el diagnóstico.");
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarDiagnosticoServicioAsync(DiagnosticoEditarDto diagnosticoEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            var diagnosticoExistente = await _iDiagnosticoRepositorio.BuscarDiagnosticoAsync(diagnosticoEditarDto.DiagnosticoId);
            var diagnosticoUnico = diagnosticoExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (diagnosticoUnico == null)
            {
                _logger.LogWarning("No se encontró el Diagnostico con ID {DiagnosticoID}.", diagnosticoEditarDto.DiagnosticoId);
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO);
            }
            var diagnostico = new Diagnostico
            {
                DiagnosticoID = diagnosticoEditarDto.DiagnosticoId,
                Paciente = new Paciente { PacienteID = diagnosticoEditarDto.PacienteId },
                Cita = new Cita { CitaID = diagnosticoEditarDto.CitaId },
                Descripcion = diagnosticoEditarDto.Descripcion,
                FechaRegistro = diagnosticoUnico.FechaRegistro,
                Estado = diagnosticoUnico.Estado
            };
            diagnostico.ValidacionesDiagnostico();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando diagnostico");
                await _iDiagnosticoRepositorio.EditarDiagnosticoAsync(diagnostico);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al editar diagnostico: {Message}", SqlEx.Message);
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_EDICION_DIAGNOSTICO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar diagnostico: {Message}", ex.Message);
                throw new ExcepcionDiagnostico($"{ExcepcionDiagnostico.ERROR_DE_EDICION_DIAGNOSTICO} {ex.Message}");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarDiagnosticoPorEstadoServicioAsync(int diagnosticoId, EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Eliminando diagnostico");
                await _iDiagnosticoRepositorio.CambiarEstadoDiagnosticoAsync(diagnosticoId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al eliminar diagnostico: {Message}", SqlEx.Message);
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_ELIMINACION_DIAGNOSTICO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al eliminar diagnostico: {Message}", ex.Message);
                throw new ExcepcionDiagnostico($"{ExcepcionDiagnostico.ERROR_DE_ELIMINACION_DIAGNOSTICO} {ex.Message}");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<DiagnosticoListarDto>> ListarDiagnosticosPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var diagnosticos = await _iDiagnosticoRepositorio.ListarDiagnosticosPorEstadoAsync(estado);
                if (diagnosticos == null || diagnosticos.Count == 0)
                {
                    _logger.LogInformation("No se encontraron diagnosticos por el estado elegido.");
                    throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_VISUALIZACION_DIAGNOSTICO);
                }
                var listaDiagnosticosDto = diagnosticos.Select(c => new DiagnosticoListarDto
                {
                    DiagnosticoId = c.DiagnosticoID,
                    CitaId = c.Cita.CitaID,
                    PacienteId = c.Paciente.PacienteID,
                    Descripcion = c.Descripcion
                }).ToList();
                return listaDiagnosticosDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error SQL al listar diagnosticos inactivos: {Message}", sqlEx.Message);
                throw new ExcepcionDiagnostico(ExcepcionDiagnostico.ERROR_DE_VISUALIZACION_DIAGNOSTICO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar diagnosticos inactivos: {Message}", ex.Message);
                throw new ExcepcionDiagnostico($"{ExcepcionDiagnostico.ERROR_DE_VISUALIZACION_DIAGNOSTICO} {ex.Message}");
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
