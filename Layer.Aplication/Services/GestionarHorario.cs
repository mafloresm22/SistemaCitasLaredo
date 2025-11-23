using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarHorario(IHorarioRepositorio iHorarioRepositorio, IDoctorRepositorio iDoctorRepositorio,IDataAccess iDataAccess, ILogger<GestionarHorario> logger)
    {
        private readonly IHorarioRepositorio _iHorarioRepositorio = iHorarioRepositorio;
        private readonly IDoctorRepositorio _iDoctorRepositorio = iDoctorRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarHorario> _logger = logger;

        // ----------------------------------------------------------------------
        // C R E A R
        // ----------------------------------------------------------------------
        public async Task<int> CrearHorarioServicioAsync(HorarioCrearDto horarioCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            // 1. Validación de Traslape (usando la nueva firma con DateTime Fecha)
            var existeTraslape = await _iHorarioRepositorio.VerificarTraslapeAsync(
                horarioCrearDto.DoctorID,
                horarioCrearDto.Fecha, // Usamos Fecha en lugar de CalendarioId para la verificación de traslape.
                horarioCrearDto.TurnoConstanteID,
                horarioCrearDto.HoraInicio,
                horarioCrearDto.HoraFin
            );

            if (existeTraslape)
            {
                _logger.LogWarning("Ya existe un horario con traslape para DoctorID: {DoctorId} en Fecha: {Fecha}", horarioCrearDto.DoctorID, horarioCrearDto.Fecha.ToShortDateString());
                throw new ExcepcionHorario($"{ExcepcionHorario.ERROR_DE_DUPLICACION_DE_HORARIO} Doctor: {horarioCrearDto.DoctorID}");
            }

            // 2. Mapeo a Entidad y Validación de Dominio (HoraFin > HoraInicio)
            _logger.LogInformation("Creando un nuevo horario.");
            var horario = new Horario
            {
                // NOTA: Se mantiene CalendarioID en el mapeo aunque se use Fecha en la verificación.
                // Si la tabla Horario usa FOREIGN KEY (Fecha), Horario.Fecha debe ser mapeado.
                Fecha = horarioCrearDto.Fecha, // La entidad Horario usa la propiedad Fecha
                Doctor = new Doctor { DoctorID = horarioCrearDto.DoctorID },
                TurnoConstante = new TurnoConstante { TurnoConstanteID = horarioCrearDto.TurnoConstanteID },
                HoraInicio = horarioCrearDto.HoraInicio,
                HoraFin = horarioCrearDto.HoraFin
            };
            horario.ValidacionesHorario();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var horarioId = await _iHorarioRepositorio.CrearHorarioAsync(horario);
                await _iDataAccess.TerminarTransaccionAsync();
                return horarioId;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el horario, el error tiene relación con la base de datos");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_CREACION_HORARIO, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear el horario.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_CREACION_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CrearHorarioFullServicioAsync(HorarioCrearListaDto horarioCrearListaDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            //var doctorExistente = await _iDoctorRepositorio.BuscarDoctorAsync(horarioCrearListaDto.DoctorID);
            int horarioId = 0;
            foreach (var horarioDto in horarioCrearListaDto.Horarios)
            {
                var horario = new Horario
                {
                    Fecha = horarioDto.Fecha,
                    HoraInicio = horarioDto.HoraInicio,
                    HoraFin = horarioDto.HoraFin,
                    Doctor = new Doctor { DoctorID = horarioCrearListaDto.DoctorID },
                    TurnoConstante = new TurnoConstante { TurnoConstanteID = horarioCrearListaDto.TurnoID}
                };
                var hayTraslape = await _iHorarioRepositorio.VerificarTraslapeAsyncDos(horario);
                horarioId = await _iHorarioRepositorio.CrearHorarioAsync(horario);
            }
            return horarioId > 0;
        }

        // ----------------------------------------------------------------------
        // E D I T A R
        // ----------------------------------------------------------------------
        public async Task<bool> EditarHorarioServicioAsync(HorarioEditarDto horarioEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            // 1. Verificar existencia y traslape (unificado)

            // a) Verificar que el ID a editar exista (Buscamos por ID)
            var horarioExistente = await _iHorarioRepositorio.BuscarHorarioAsync(horarioEditarDto.HorarioID);
            var horarioUnico = horarioExistente?.FirstOrDefault();

            if (horarioUnico == null)
            {
                _logger.LogWarning("No se encontró el Horario con ID {HorarioID} para edición.", horarioEditarDto.HorarioID);
                await _iDataAccess.CerrarConexionAsync(); // Cierra la conexión antes de lanzar la excepción
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO);
            }

            // b) Verificar traslape (excluyendo el propio ID)
            var existeTraslape = await _iHorarioRepositorio.VerificarTraslapeAsync(
                horarioEditarDto.DoctorID,
                horarioEditarDto.Fecha, // Usamos Fecha del DTO para la verificación
                horarioEditarDto.TurnoConstanteID,
                horarioEditarDto.HoraInicio,
                horarioEditarDto.HoraFin,
                horarioEditarDto.HorarioID // ID a excluir
            );

            if (existeTraslape)
            {
                _logger.LogWarning("La edición del horario {HorarioID} resulta en traslape.", horarioEditarDto.HorarioID);
                await _iDataAccess.CerrarConexionAsync(); // Cierra la conexión antes de lanzar la excepción
                throw new ExcepcionHorario("La modificación del horario resulta en un traslape con otro horario existente.");
            }

            // 2. Mapeo a Entidad y Validación de Dominio
            var horario = new Horario
            {
                HorarioID = horarioEditarDto.HorarioID,
                Fecha = horarioEditarDto.Fecha,
                Doctor = new Doctor { DoctorID = horarioEditarDto.DoctorID },
                TurnoConstante = new TurnoConstante { TurnoConstanteID = horarioEditarDto.TurnoConstanteID },
                HoraInicio = horarioEditarDto.HoraInicio,
                HoraFin = horarioEditarDto.HoraFin,
            };
            horario.ValidacionesHorario();

            // 3. Persistencia con Transacción
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando el horario {HorarioID}...", horario.HorarioID);
                await _iHorarioRepositorio.EditarHorarioAsync(horario);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el horario, el error tiene relación con la base de datos.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_EDICION_HORARIO, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar el horario.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_EDICION_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // ----------------------------------------------------------------------
        // B U S C A R
        // ----------------------------------------------------------------------
        public async Task<IEnumerable<HorarioDTO>> BuscarHorarioServicioAsync(
            int? horarioId = null,
            int? turnoConstanteId = null,
            string? doctorNombreCompleto = null,
            DateTime? fecha = null)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                _logger.LogInformation("Buscando horarios con filtros...");

                // 1. BÚSQUEDA PRIMARIA: Usa los filtros compatibles con el SP
                var horarios = await _iHorarioRepositorio.BuscarHorarioAsync(horarioId, turnoConstanteId, doctorNombreCompleto, fecha);

                if (horarios != null && horarios.Any())
                {
                    // Mapeo y retorno de resultados
                    return horarios.Select(MapearADTO).ToList();
                }

                // 2. LÓGICA DE DIAGNÓSTICO (Simplificada y ajustada)
                // Tu lógica de diagnóstico es muy detallada. La simplificaremos para solo lanzar la excepción
                // general de búsqueda fallida si no hay resultados, a menos que se haya proporcionado
                // un HorarioID, en cuyo caso intentamos ser más específicos.

                if (horarioId.HasValue)
                {
                    // Si se buscó por ID y no se encontró, lanzar error específico.
                    var horariosSoloId = await _iHorarioRepositorio.BuscarHorarioAsync(horarioId, null, null, null);
                    if (horariosSoloId == null || !horariosSoloId.Any())
                    {
                        throw new ExcepcionHorario($"No se encontró ningún horario con ID {horarioId.Value}.");
                    }
                    else
                    {
                        // El ID existe, pero no coincidió con el resto de los filtros.
                        // Podemos asumir que existe un conflicto de filtros.
                        throw new ExcepcionHorario($"El horario ID {horarioId.Value} existe, pero no coincide con los filtros de búsqueda proporcionados.");
                    }
                }

                // FALLBACK: Si no se encontró nada.
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el horario, el error tiene relación con la base de datos.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO, sqlEx);
            }
            catch (ExcepcionHorario)
            {
                throw; // Relanza excepciones de negocio
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el horario.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // ----------------------------------------------------------------------
        // L I S T A R
        // ----------------------------------------------------------------------
        public async Task<IEnumerable<HorarioDTO>> ListarHorarioServicioAsync()
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                var horarios = await _iHorarioRepositorio.ListarHorariosAsync();

                if (horarios == null || !horarios.Any())
                {
                    _logger.LogInformation("No se encontraron horarios.");
                    throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_VISUALIZACION_HORARIO);
                }

                // Mapeo al DTO final
                return horarios.Select(MapearADTO).ToList();
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar los horarios, el error tiene relación con la base de datos.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_VISUALIZACION_HORARIO, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los horarios.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_VISUALIZACION_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<HorarioFiltroDto>> BuscarHorarioPorFiltroServicioAsync(
            int? horarioId = null,
            string? doctorBusqueda = null,
            DateTime? fecha = null,
            int? especialidadId = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando horarios por filtro de doctor y especialidad.");

                // 1. Llamada al Repositorio
                var horarios = await _iHorarioRepositorio.BuscarHorarioPorFiltroAsync(
                    horarioId,
                    doctorBusqueda,
                    fecha,
                    especialidadId
                );

                if (horarios == null || !horarios.Any())
                {
                    throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO);
                }

                // 2. Mapeo a DTO de salida
                var horariosDto = horarios.Select(h => new HorarioFiltroDto
                {
                    HorarioId = h.HorarioId,
                    NombreCompletoDoctor = h.NombreCompletoDoctor,
                    CargoTipoContrato = h.CargoTipoContrato,
                    Especialidad = h.Especialidad,
                    Fecha = h.Fecha,
                    Turno = h.Turno
                }).ToList();
                return horariosDto;
            }
            catch (ExcepcionHorario)
            {
                throw;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al buscar horarios.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar horarios.");
                throw new ExcepcionHorario(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // ----------------------------------------------------------------------
        // M É T O D O S   D E   M A P E O   Y   A U X I L I A R E S
        // ----------------------------------------------------------------------

        // Mapea HorarioCrearDto a Entidad Horario
        private static Horario MapearACreacion(HorarioCrearDto dto)
        {
            return new Horario
            {
                Fecha = dto.Fecha,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                Doctor = new Doctor { DoctorID = dto.DoctorID },
                TurnoConstante = new TurnoConstante { TurnoConstanteID = dto.TurnoConstanteID }
            };
        }

        // Mapea HorarioEditarDto a Entidad Horario
        private static Horario MapearAEdicion(HorarioEditarDto dto)
        {
            return new Horario
            {
                HorarioID = dto.HorarioID,
                Fecha = dto.Fecha,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                Doctor = new Doctor { DoctorID = dto.DoctorID },
                TurnoConstante = new TurnoConstante { TurnoConstanteID = dto.TurnoConstanteID }
            };
        }

        // Mapea Entidad Horario a HorarioDTO
        private static HorarioDTO MapearADTO(Horario horario)
        {
            // Nota: Se asume que HorarioDTO es tu DTO de listado (HorarioListarDto)
            return new HorarioDTO
            {
                HorarioID = horario.HorarioID,
                Fecha = horario.Fecha,
                HoraInicio = horario.HoraInicio,
                HoraFin = horario.HoraFin,

                DoctorID = horario.Doctor.DoctorID,
                DoctorNombreCompleto = $"{horario.Doctor.Nombres} {horario.Doctor.Paterno} {horario.Doctor.Materno}",

                TurnoConstanteID = horario.TurnoConstante.TurnoConstanteID,
                TurnoDescripcion = horario.TurnoConstante.Descripcion
            };
        }
    }
}
