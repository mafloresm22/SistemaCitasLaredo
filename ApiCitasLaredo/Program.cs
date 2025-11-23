using ApiCitasLaredo.Middleware;
using Layer.Aplication.Services;
using Persistence.DataAccess;
using Persistence.DataAccess.SqlServer;
using Persistence.Repositories.Interfaces;
using Persistence.Repositories.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDataAccess, AccessSqlServer>();

builder.Services.AddScoped<IRolRepositorio, RolSqlServer>();
builder.Services.AddScoped<GestionarRol>();
builder.Services.AddScoped<ITipoDocumentoRepositorio, TipoDocumentoSqlServer>();
builder.Services.AddScoped<GestionarTipoDocumento>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioSqlServer>();
builder.Services.AddScoped<GestionarUsuario>();
builder.Services.AddScoped<IPacienteRepositorio, PacienteSqlServer>();
builder.Services.AddScoped<GestionarPaciente>();
builder.Services.AddScoped<ITipoConsultaRepositorio, TipoConsultaSqlServer>();
builder.Services.AddScoped<GestionarTipoConsulta>();
builder.Services.AddScoped<IMotivoConsultaRepositorio, MotivoConsultaSqlServer>();
builder.Services.AddScoped<GestionarMotivoConsulta>();
builder.Services.AddScoped<IEspecialidadRepositorio, EspecialidadSqlServer>();
builder.Services.AddScoped<GestionarEspecialidad>();
builder.Services.AddScoped<IDoctorRepositorio, DoctorSqlServer>();
builder.Services.AddScoped<GestionarDoctor>();
builder.Services.AddScoped<IConsultorioRepositorio, ConsultorioSqlServer>();
builder.Services.AddScoped<GestionarConsultorio>();
builder.Services.AddScoped<IPeriodoRepositorio, PeriodoSqlServer>();
builder.Services.AddScoped<GestionarPeriodo>();
builder.Services.AddScoped<IHorarioRepositorio, HorarioSqlServer>();
builder.Services.AddScoped<GestionarHorario>();
builder.Services.AddScoped<IDoctorConsultorioHorarioRepositorio, DoctorConsultorioHorarioSqlServer>();
builder.Services.AddScoped<GestionarDoctorConsultorioHorario>();
builder.Services.AddScoped<ICitaRepositorio, CitaSqlServer>();
builder.Services.AddScoped<GestionarCita>();
builder.Services.AddScoped<IDiagnosticoRepositorio, DiagnosticoSqlServer>();
builder.Services.AddScoped<GestionarDiagnostico>();
builder.Services.AddScoped<ICargoRepositorio, CargoSqlServer>();
builder.Services.AddScoped<GestionarCargo>();
builder.Services.AddScoped<IEmpleadoRepositorio, EmpleadoSqlServer>();
builder.Services.AddScoped<GestionarEmpleado>();
builder.Services.AddScoped<ITipoContratoRepositorio, TipoContratoSqlServer>();
builder.Services.AddScoped<GestionarTipoContrato>();
builder.Services.AddScoped<ITurnoConstanteRepositorio, TurnoConstanteSqlServer>();
builder.Services.AddScoped<GestionarTurnoConstante>();
builder.Services.AddScoped<IGrupoRepositorio, GrupoSqlServer>();
builder.Services.AddScoped<GestionarGrupo>();
builder.Services.AddScoped<IConstanteRepositorio, ConstanteSqlServer>();
builder.Services.AddScoped<GestionarConstante>();
builder.Services.AddScoped<IDivisionTerrritorial, DivisionTerritorialSql>();
builder.Services.AddScoped<GestionarDivisionTerritorial>();
builder.Services.AddScoped<IResponsablePaciente, ResponsablePacienteSql>();
builder.Services.AddScoped<GestionarResponsablePaciente>();
builder.Services.AddScoped<ICalendario, CalendarioSqlServer>();
builder.Services.AddScoped<GestionarCalendario>();
builder.Services.AddScoped<IServicioRepositorio, ServicioSqlServer>();
builder.Services.AddScoped<GestionarServicio>();
builder.Services.AddScoped<ITipoFamiliarRepositorio, TipoFamiliarSqlServer>();
builder.Services.AddScoped<GestionarTipoFamiliar>();

//
builder.Services.AddScoped<IAccountTypeRepositorio, AccountTypeSqlServer>();
builder.Services.AddScoped<GestionarAccountType>();
builder.Services.AddScoped<ISmtpConfigurationRepositorio, SmtpConfigurationSqlServer>();
builder.Services.AddScoped<GestionarSmtpConfiguration>();
builder.Services.AddScoped<INotificationRepositorio, NotificationSqlServer>();
builder.Services.AddScoped<GestionarNotification>();

var app = builder.Build();
app.UseMiddleware<ManejoErrores>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
