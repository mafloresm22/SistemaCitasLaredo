using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.Paciente;


namespace Persistence.Repositories.SqlServer
{
    public class PacienteSqlServer(IDataAccess iDataAccess) : IPacienteRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiPacienteExistePorNumeroDocumentoAsync(string numeroDocumento)
        {
            const string spVerificarPacienteExistente = "dbo.SpVerificarPacienteExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarPacienteExistente);
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = numeroDocumento });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<Paciente>> BuscarPacienteAsync(int? pacienteId = null, string? numeroDocumento = null, string? numeroHistoriaClinica = null, EstadoPaciente? estado = null)
        {
            const string spBuscarPaciente = "dbo.SpBuscarPaciente";
            List<Paciente> pacientes = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarPaciente);
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = (object?)pacienteId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = (object?)numeroDocumento ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 20) { Value = (object?)numeroHistoriaClinica ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // Obtener Ordinales para un mapeo robusto
                int ordPaterno = reader.GetOrdinal("Paterno");
                int ordMaterno = reader.GetOrdinal("Materno");
                int ordNombres = reader.GetOrdinal("Nombres");
                int ordTipoDocumento = reader.GetOrdinal("TipoDocumento");
                int ordNumeroDocumento = reader.GetOrdinal("NumeroDocumento");
                int ordSexo = reader.GetOrdinal("Sexo");
                int ordNumeroHistoriaClinica = reader.GetOrdinal("NumeroHistoriaClinica");
                int ordFechaNacimiento = reader.GetOrdinal("FechaNacimiento");
                int ordTelefono = reader.GetOrdinal("Telefono");
                int ordDireccion = reader.GetOrdinal("Direccion");
                int ordDivisionTerritorial = reader.GetOrdinal("DivisionTerritorial");
                int ordTipoDivision = reader.GetOrdinal("Tipo");


                pacientes.Add(new Paciente
                {
                    PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")),

                    // Manejo de strings nullable
                    Paterno = reader.IsDBNull(ordPaterno) ? string.Empty : reader.GetString(ordPaterno),
                    Materno = reader.IsDBNull(ordMaterno) ? string.Empty : reader.GetString(ordMaterno),
                    Nombres = reader.IsDBNull(ordNombres) ? string.Empty : reader.GetString(ordNombres),

                    // Mapeo de entidades (LEFT JOIN)
                    TipoDocumento = new TipoDocumento
                    {
                        // Si es NULL, la descripción es Empty
                        Descripcion = reader.IsDBNull(ordTipoDocumento) ? string.Empty : reader.GetString(ordTipoDocumento)
                    },
                    DivisionTerritorial = new DivisionTerritorial // Nueva entidad
                    {
                        // Mapeo seguro para DivisionTerritorial (DT.Nombre)
                        Nombre = reader.IsDBNull(ordDivisionTerritorial) ? string.Empty : reader.GetString(ordDivisionTerritorial),
                        // Mapeo seguro para Tipo (DT.Tipo)
                        Tipo = reader.IsDBNull(ordTipoDivision) ? string.Empty : reader.GetString(ordTipoDivision)
                        // Distrito no se selecciona en el SP, por lo que es string.Empty
                    },

                    // Manejo de otros campos nullable
                    NumeroDocumento = reader.IsDBNull(ordNumeroDocumento) ? string.Empty : reader.GetString(ordNumeroDocumento),
                    // Sexo (NCHAR(1) NULL) - Si es NULL, asignamos un espacio o un valor por defecto.
                    Sexo = reader.IsDBNull(ordSexo) ? ' ' : reader.GetString(ordSexo)[0],
                    NumeroHistoriaClinica = reader.IsDBNull(ordNumeroHistoriaClinica) ? string.Empty : reader.GetString(ordNumeroHistoriaClinica),

                    // FechaNacimiento (DATE NULL) - Asignamos DateTime.MinValue ya que la entidad es DateTime (no nullable)
                    FechaNacimiento = reader.IsDBNull(ordFechaNacimiento) ? DateTime.MinValue : reader.GetDateTime(ordFechaNacimiento),

                    Telefono = reader.IsDBNull(ordTelefono) ? string.Empty : reader.GetString(ordTelefono),
                    Direccion = reader.IsDBNull(ordDireccion) ? string.Empty : reader.GetString(ordDireccion),

                    Estado = (EstadoPaciente)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return pacientes;
        }

        public async Task<IEnumerable<Paciente>> BuscarPacienteParaRegistroAsync(
            string? numeroDocumento = null,
            string? numeroHistoriaClinica = null,
            DateTime? fechaNacimiento = null)
        {
            const string spBuscarPacienteParaRegistro = "dbo.SpBuscarPacienteParaRegistro";
            List<Paciente> pacientes = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarPacienteParaRegistro);

            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = (object?)numeroDocumento ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 200) { Value = (object?)numeroHistoriaClinica ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = (object?)fechaNacimiento ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // 1. Obtener ordinales de antemano para optimizar
                int ordPacienteTipoDocumentoID = reader.GetOrdinal("PacienteTipoDocumentoID");
                int ordPaterno = reader.GetOrdinal("Paterno");
                int ordMaterno = reader.GetOrdinal("Materno");
                int ordNombres = reader.GetOrdinal("Nombres");
                int ordFechaNacimiento = reader.GetOrdinal("FechaNacimiento");
                int ordNumeroDocumento = reader.GetOrdinal("NumeroDocumento");
                int ordNumeroHistoriaClinica = reader.GetOrdinal("NumeroHistoriaClinica");
                int ordSexo = reader.GetOrdinal("Sexo");
                int ordTelefono = reader.GetOrdinal("Telefono");
                int ordDivisionTerritorial = reader.GetOrdinal("DivisionTerritorial");
                int ordDireccion = reader.GetOrdinal("Direccion");

                // 2. Mapeo seguro con verificación IsDBNull()
                pacientes.Add(new Paciente
                {
                    PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")),
                    Paterno = reader.IsDBNull(ordPaterno) ? string.Empty : reader.GetString(ordPaterno),
                    Materno = reader.IsDBNull(ordMaterno) ? string.Empty : reader.GetString(ordMaterno),
                    Nombres = reader.IsDBNull(ordNombres) ? string.Empty : reader.GetString(ordNombres),
                    TipoDocumento = new TipoDocumento
                    {
                        // Manejo de INT NULL
                        TipoDocumentoID = reader.IsDBNull(ordPacienteTipoDocumentoID)
                                        ? 0
                                        : reader.GetInt32(ordPacienteTipoDocumentoID)
                    },
                    NumeroDocumento = reader.IsDBNull(ordNumeroDocumento) ? string.Empty : reader.GetString(ordNumeroDocumento),
                    Sexo = reader.IsDBNull(ordSexo) ? ' ' : reader.GetString(ordSexo)[0],
                    NumeroHistoriaClinica = reader.IsDBNull(ordNumeroHistoriaClinica) ? string.Empty : reader.GetString(ordNumeroHistoriaClinica),
                    // CLAVE: Corrección para DateTime no anulable
                    FechaNacimiento = reader.IsDBNull(ordFechaNacimiento)
                                        ? DateTime.MinValue // Asigna un valor no nulo seguro
                                        : reader.GetDateTime(ordFechaNacimiento),
                    Telefono = reader.IsDBNull(ordTelefono) ? string.Empty : reader.GetString(ordTelefono),
                    DivisionTerritorial = new DivisionTerritorial
                    {
                        DivisionTerritorialID = reader.IsDBNull(ordDivisionTerritorial) ? 0 : reader.GetInt32(ordDivisionTerritorial),
                    },
                    Direccion = reader.IsDBNull(ordDireccion) ? string.Empty : reader.GetString(ordDireccion)
                });
            }
            return pacientes;
        }

        public async Task<int> CrearPacienteAsync(Paciente paciente)
        {
            const string spCrearPaciente = "dbo.SpCrearPaciente";
            using var dbComando = _iDataAccess.CrearComando(spCrearPaciente);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteUsuarioID", SqlDbType.Int) { Value = paciente.Usuario.UsuarioID });
            comando.Parameters.Add(new SqlParameter("@PacienteTipoDocumentoID", SqlDbType.Int) { Value = paciente.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = paciente.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = paciente.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = paciente.Nombres });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = paciente.FechaNacimiento });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = paciente.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 10) { Value = paciente.NumeroHistoriaClinica });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1) { Value = paciente.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = paciente.Telefono });
            comando.Parameters.Add(new SqlParameter("@PacienteDivisionTerritorialID", SqlDbType.Int) { Value = paciente.DivisionTerritorial.DivisionTerritorialID });
            comando.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 300) { Value = paciente.Direccion });
            comando.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.Date) { Value = paciente.FechaRegistro });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)paciente.Estado });
            var idPaciente = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idPaciente);
        }

        public async Task EditarPacienteAsync(Paciente paciente)
        {
            const string spEditarPaciente = "dbo.SpEditarPaciente";
            using var dbComando = _iDataAccess.CrearComando(spEditarPaciente);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = paciente.PacienteID });
            comando.Parameters.Add(new SqlParameter("@PacienteTipoDocumentoID", SqlDbType.Int) { Value = paciente.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = paciente.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = paciente.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = paciente.Nombres });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = paciente.FechaNacimiento });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = paciente.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 10) { Value = paciente.NumeroHistoriaClinica });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1) { Value = paciente.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = paciente.Telefono });
            comando.Parameters.Add(new SqlParameter("@PacienteDivisionTerritorialID", SqlDbType.Int) { Value = paciente.DivisionTerritorial.DivisionTerritorialID });
            comando.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 300) { Value = paciente.Direccion });
            await comando.ExecuteNonQueryAsync();
        }


        public async Task EditarPacienteMovilAsync(int pacienteId, string? telefono = null, int? divisionTerritorialID = null, string? direccion = null, string? correo = null)
        {
            const string spEditarPacienteMovil = "dbo.SpEditarPacienteMovil";
            using var dbComando = _iDataAccess.CrearComando(spEditarPacienteMovil);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = pacienteId });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = (object?)telefono ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@PacienteDivisionTerritorialID", SqlDbType.Int) { Value = (object?)divisionTerritorialID ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 300) { Value = (object?)direccion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Correo", SqlDbType.NVarChar, 150) { Value = (object?)correo ?? DBNull.Value });
            await comando.ExecuteNonQueryAsync();
        }


        public async Task CambiarEstadoPacienteAsync(int pacienteId, EstadoPaciente nuevoEstado)
        {
            const string spCambiarEstadoPaciente = "dbo.SpCambiarEstadoPaciente";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoPaciente);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = pacienteId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Paciente>> ListarPacientesPorEstadoAsync(EstadoPaciente estado)
        {
            const string spListarPacientesPorEstado = "dbo.SpListarPacientesPorEstado";
            var pacientes = new List<Paciente>();
            using var dbComando = _iDataAccess.CrearComando(spListarPacientesPorEstado);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });
            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                pacientes.Add(new Paciente
                {
                    PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    TipoDocumento = new TipoDocumento
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("TipoDocumento"))
                    },
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),
                    Sexo = reader.GetString(reader.GetOrdinal("Sexo"))[0],
                    NumeroHistoriaClinica = reader.GetString(reader.GetOrdinal("NumeroHistoriaClinica")),
                    FechaNacimiento = reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                    DivisionTerritorial = new DivisionTerritorial
                    {
                        Nombre = reader.GetString(reader.GetOrdinal("DivisionTerritorial")),
                        Tipo = reader.GetString(reader.GetOrdinal("Tipo"))
                    },
                    Direccion = reader.GetString(reader.GetOrdinal("Direccion"))
                });
            }
            return pacientes;
        }
        public async Task<PacienteRegistroMovilResponse> ActivarPacienteMovilAsync(
            string numeroHistoriaClinica,
            DateTime fechaNacimiento,
            int pacienteTipoDocumentoID,
            string numeroDocumento,
            char sexo,
            string telefono,
            int divisionTerritorialID,
            string direccion,
            string correo,
            byte[] passwordHash,
            byte[] passwordSalt)
        {
            const string spRegistrarPacienteMovil = "dbo.SpRegistrarPacienteMovil";
            using var dbComando = _iDataAccess.CrearComando(spRegistrarPacienteMovil);
            var comando = (SqlCommand)dbComando;

            // --- Parámetros de entrada sincronizados con el SP ---

            // Validación de Identidad
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 200) { Value = numeroHistoriaClinica });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = fechaNacimiento });

            // Edición/Actualización de Paciente
            comando.Parameters.Add(new SqlParameter("@PacienteTipoDocumentoID", SqlDbType.Int) { Value = pacienteTipoDocumentoID });
            // NumeroDocumento ahora es obligatorio aquí, aunque fue opcional en la búsqueda.
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = numeroDocumento });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1) { Value = sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = telefono });
            comando.Parameters.Add(new SqlParameter("@PacienteDivisionTerritorialID", SqlDbType.Int) { Value = divisionTerritorialID });
            comando.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 300) { Value = direccion });

            // Creación de Usuario
            comando.Parameters.Add(new SqlParameter("@Correo", SqlDbType.NVarChar, 150) { Value = correo });
            comando.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.VarBinary, 255) { Value = passwordHash });
            comando.Parameters.Add(new SqlParameter("@PasswordSalt", SqlDbType.VarBinary, 255) { Value = passwordSalt });

            using var reader = await comando.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                // Mapeo del resultado del SELECT final del SP al DTO de Dominio (tipo anidado)
                var response = new Paciente.PacienteRegistroMovilResponse
                {
                    Success = reader.GetInt32(reader.GetOrdinal("Success")) == 1,
                    Message = reader.GetString(reader.GetOrdinal("Message")),

                    // Manejo de valores nulos para los IDs y UsuarioNombre
                    UsuarioID = reader.IsDBNull(reader.GetOrdinal("UsuarioID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                    UsuarioNombre = reader.IsDBNull(reader.GetOrdinal("UsuarioNombre")) ? null : reader.GetString(reader.GetOrdinal("UsuarioNombre")),
                    PacienteID = reader.IsDBNull(reader.GetOrdinal("PacienteID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("PacienteID")),

                    // Captura el ErrorNumber (se asume que existe en todos los SELECTs de error/éxito)
                    ErrorNumber = reader.FieldCount > reader.GetOrdinal("ErrorNumber") && !reader.IsDBNull(reader.GetOrdinal("ErrorNumber"))
                                    ? reader.GetInt32(reader.GetOrdinal("ErrorNumber"))
                                    : (int?)null
                };
                return response;
            }

            // Fallback en caso de que el SP no devuelva ninguna fila (situación inesperada)
            return new Paciente.PacienteRegistroMovilResponse
            {
                Success = false,
                Message = "Respuesta de la base de datos vacía o inesperada."
            };
        }

        public async Task<PacienteRegistroMovilResponse> RegistrarPacienteDependienteResponsableAsync(
            string numeroHistoriaClinica,
            DateTime fechaNacimiento,
            int pacienteTipoDocumentoID,
            string numeroDocumento,
            char sexo,
            string telefono,
            int divisionTerritorialID,
            string direccion,
            int responsableUsuarioID,     
            int tipoFamiliarID           
            )
        {
            const string spName = "dbo.SpRegistrarPacienteDependienteResponsable";

            using var dbComando = _iDataAccess.CrearComando(spName);
            var comando = (SqlCommand)dbComando;

            // 1. Parámetros de validación
            comando.Parameters.Add(new SqlParameter("@NumeroHistoriaClinica", SqlDbType.NVarChar, 200)
            { Value = numeroHistoriaClinica });

            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date)
            { Value = fechaNacimiento });

            // 2. Parámetros de actualización de Paciente
            comando.Parameters.Add(new SqlParameter("@PacienteTipoDocumentoID", SqlDbType.Int)
            { Value = pacienteTipoDocumentoID });

            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20)
            { Value = numeroDocumento });

            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1)
            { Value = sexo });

            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9)
            { Value = telefono });

            comando.Parameters.Add(new SqlParameter("@PacienteDivisionTerritorialID", SqlDbType.Int)
            { Value = divisionTerritorialID });

            comando.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 300)
            { Value = direccion });

            // 3. PARÁMETROS NUEVOS PARA LA TABLA ResponsablePaciente
            comando.Parameters.Add(new SqlParameter("@ResponsableUsuarioID", SqlDbType.Int)
            { Value = responsableUsuarioID });

            comando.Parameters.Add(new SqlParameter("@TipoFamiliarID", SqlDbType.Int)
            { Value = tipoFamiliarID });

            comando.Parameters.Add(new SqlParameter("@EstadoRelacion", SqlDbType.Int)
            {
                Value = DBNull.Value
            });


            // EJECUCIÓN
            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var response = new Paciente.PacienteRegistroMovilResponse
                {
                    Success = reader.GetInt32(reader.GetOrdinal("Success")) == 1,
                    Message = reader.GetString(reader.GetOrdinal("Message")),

                    UsuarioID = reader.IsDBNull(reader.GetOrdinal("UsuarioID"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("UsuarioID")),

                    UsuarioNombre = reader.IsDBNull(reader.GetOrdinal("UsuarioNombre"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("UsuarioNombre")),

                    PacienteID = reader.IsDBNull(reader.GetOrdinal("PacienteID"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("PacienteID")),

                    ErrorNumber = reader.IsDBNull(reader.GetOrdinal("ErrorNumber"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("ErrorNumber"))
                };

                return response;
            }

            return new Paciente.PacienteRegistroMovilResponse
            {
                Success = false,
                Message = "Respuesta de la base de datos vacía o inesperada."
            };
        }


        public async Task RegistrarResponsablePacienteAsync(int responsableUsuarioId, int pacienteACargoId, int parentesco)
        {
            const string spRegistrarResponsablePaciente = "dbo.SpRegistrarResponsablePaciente";

            using var dbComando = _iDataAccess.CrearComando(spRegistrarResponsablePaciente);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@ResponsableUsuarioID", SqlDbType.Int) { Value = responsableUsuarioId });
            comando.Parameters.Add(new SqlParameter("@PacienteACargoID", SqlDbType.Int) { Value = pacienteACargoId });
            comando.Parameters.Add(new SqlParameter("@Parentesco", SqlDbType.Int) { Value = parentesco });

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<bool> VerificarResponsablePacienteAsync(int responsableUsuarioId, int pacienteACargoId)
        {
            const string spVerificarResponsablePaciente = "dbo.SpVerificarResponsablePaciente";

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spVerificarResponsablePaciente);

            comando.Parameters.Add(new SqlParameter("@ResponsableUsuarioID", SqlDbType.Int) { Value = responsableUsuarioId });
            comando.Parameters.Add(new SqlParameter("@PacienteACargoID", SqlDbType.Int) { Value = pacienteACargoId });

            // Ejecutamos ExecuteScalarAsync() porque el SP devuelve un único valor (0 o 1)
            var resultado = await comando.ExecuteScalarAsync();

            // Convertimos el resultado (que es 0 o 1) a un booleano (true si es > 0)
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<int?> ObtenerUsuarioIdPorPacienteIdAsync(int pacienteId)
        {
            const string spName = "dbo.SpPaciente_ObtenerUsuarioIdPorPacienteId";

            using var comando = _iDataAccess.CrearComando(spName);

            comando.Parameters.Add(new SqlParameter("@PacienteId", SqlDbType.Int) { Value = pacienteId });

            // Ejecutamos ExecuteScalarAsync() para obtener un único valor
            var resultado = await comando.ExecuteScalarAsync();

            // Verificamos si el resultado es nulo (DBNull) o si no se encontró nada
            if (resultado == null || resultado == DBNull.Value)
            {
                return null; // Retornamos null (int?)
            }

            // Si se encontró, retornamos el valor convertido a int
            return Convert.ToInt32(resultado);
        }
    }
}
