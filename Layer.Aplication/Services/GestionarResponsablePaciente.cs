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
    public class GestionarResponsablePaciente(IResponsablePaciente iResponsablePacienteRepositorio, IDataAccess iDataAccess, ILogger<GestionarResponsablePaciente> logger) : BaseService
    {
        private readonly IResponsablePaciente _iResponsablePacienteRepositorio = iResponsablePacienteRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarResponsablePaciente> _logger = logger;

        public async Task CrearResponsablePacienteServicioAsync(ResponsablePacienteCrearEditarDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. Validación de IDs
                if (dto.ResponsableUsuarioId <= 0 || dto.PacienteACargoId <= 0)
                {
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_ID_INVALIDO);
                }

                // 2. Normalización de Parentesco
                string? parentescoNormalizado = dto.Parentesco != null ? NormalizarCampo(dto.Parentesco) : null;

                // 3. Validación de unicidad (ResponsableID + PacienteID)
                // Se llama al repositorio que verifica la existencia con los IDs compuestos
                bool existe = await _iResponsablePacienteRepositorio.VerificarSiResponsablePacienteExisteAsync(
                    dto.ResponsableUsuarioId.ToString(),
                    dto.PacienteACargoId.ToString()
                );

                if (existe)
                {
                    _logger.LogWarning("Intento de crear relación duplicada: U:{UsuarioId}, P:{PacienteId}", dto.ResponsableUsuarioId, dto.PacienteACargoId);
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_DUPLICACION);
                }

                // 4. Mapeo a entidad
                var relacion = new ResponsablePaciente
                {
                    Usuario = new Usuario { UsuarioID = dto.ResponsableUsuarioId },
                    Paciente = new Paciente { PacienteID = dto.PacienteACargoId },
                    Parentesco = parentescoNormalizado,
                    Estado = dto.Estado
                };

                // 5. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iResponsablePacienteRepositorio.CrearResponsablePacienteAsync(relacion);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Relación Responsable-Paciente creada: U:{UsuarioId} -> P:{PacienteId}", dto.ResponsableUsuarioId, dto.PacienteACargoId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50001) // 50001: Duplicidad (si no se capturó antes)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionResponsablePaciente(sqlEx.Message, sqlEx);
            }
            catch (ExcepcionResponsablePaciente)
            {
                throw;
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear relación Responsable-Paciente.");
                throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_CREACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Búsqueda
        // =============================================================

        public async Task<IEnumerable<ResponsablePacienteBuscarDto>> BuscarResponsablePacienteServicioAsync(
            int? responsableId = null,
            int? pacienteId = null,
            EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando relaciones de responsabilidad.");

                var relaciones = await _iResponsablePacienteRepositorio.BuscarResponsablePacienteAsync(responsableId, pacienteId, estado);

                if (relaciones == null || !relaciones.Any())
                {
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_BUSQUEDA);
                }

                // Mapeo a DTO de salida
                return relaciones.Select(r => new ResponsablePacienteBuscarDto
                {
                    ResponsableUsuarioId = r.Usuario.UsuarioID,
                    ResponsableUsuarioNombre = r.Usuario.UsuarioNombre,
                    PacienteACargoId = r.Paciente.PacienteID,
                    // Se asume que la entidad Paciente tiene los campos para formar el nombre completo
                    PacienteNombreCompleto = $"{r.Paciente.Nombres} {r.Paciente.Paterno} {r.Paciente.Materno}",
                    Parentesco = r.Parentesco,
                    Estado = (int)r.Estado
                }).ToList();
            }
            catch (ExcepcionResponsablePaciente)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar relaciones de responsabilidad.");
                throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Edición
        // =============================================================

        public async Task EditarResponsablePacienteServicioAsync(ResponsablePacienteCrearEditarDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                if (dto.ResponsableUsuarioId <= 0 || dto.PacienteACargoId <= 0)
                {
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_ID_INVALIDO);
                }

                // 1. Normalización de Parentesco
                string? parentescoNormalizado = dto.Parentesco != null ? NormalizarCampo(dto.Parentesco) : null;

                // 2. Mapeo a entidad
                var relacion = new ResponsablePaciente
                {
                    Usuario = new Usuario { UsuarioID = dto.ResponsableUsuarioId },
                    Paciente = new Paciente { PacienteID = dto.PacienteACargoId },
                    Parentesco = parentescoNormalizado,
                    Estado = dto.Estado
                };

                // 3. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iResponsablePacienteRepositorio.EditarResponsablePacienteAsync(relacion);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Relación Responsable-Paciente editada: U:{UsuarioId} -> P:{PacienteId}", dto.ResponsableUsuarioId, dto.PacienteACargoId);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50002) // 50002: No encontrado (asumido del SP)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionResponsablePaciente(sqlEx.Message, sqlEx);
            }
            catch (ExcepcionResponsablePaciente)
            {
                throw;
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar relación Responsable-Paciente.");
                throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_EDICION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // =============================================================
        // Lógica de Cambio de Estado
        // =============================================================

        public async Task CambiarEstadoResponsablePacienteServicioAsync(int responsableId, int pacienteId, EstadoGeneral nuevoEstado)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                if (responsableId <= 0 || pacienteId <= 0)
                {
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_ID_INVALIDO);
                }

                // 1. Persistencia con transacción
                await _iDataAccess.IniciarTransaccionAsync();
                await _iResponsablePacienteRepositorio.CambiarEstadoResponsablePacienteAsync(responsableId, pacienteId, nuevoEstado);
                await _iDataAccess.TerminarTransaccionAsync();

                _logger.LogInformation("Estado de la relación U:{UsuarioId} -> P:{PacienteId} cambiado a {Estado}", responsableId, pacienteId, nuevoEstado);
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 50002) // 50002: No encontrado (asumido del SP)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionResponsablePaciente(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar el estado de la relación de responsabilidad.");
                throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_ESTADO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<IEnumerable<PacienteACargoDto>> ListarPacientesACargoServicio(int usuarioId)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var pacientes = await _iResponsablePacienteRepositorio.ListarPacientesACargoAsync(usuarioId);

                if (pacientes == null || !pacientes.Any())
                {
                    throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_BUSQUEDA);
                }

                // Mapeo a DTO de salida
                return pacientes.Select(c => new PacienteACargoDto
                {
                    PacienteID = c.PacienteID,
                    Nombres = c.Nombres,
                    Paterno = c.Paterno,
                    Materno = c.Materno
                }).ToList();
            }
            catch (ExcepcionResponsablePaciente)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar relaciones de responsabilidad.");
                throw new ExcepcionResponsablePaciente(ExcepcionResponsablePaciente.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}