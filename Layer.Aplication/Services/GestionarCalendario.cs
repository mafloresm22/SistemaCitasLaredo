using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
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
    public class GestionarCalendario (ICalendario iCalendario, IDataAccess iDataAccess, ILogger<GestionarCalendario> logger)
    {
        private readonly ICalendario _iCalendario = iCalendario;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarCalendario> _logger = logger;

        public async Task<IEnumerable<CalendarioMesDTO>> ListarMesesPorAnioServicioAsync(int anio, int? mes = null)
        {
            if (mes.HasValue && mes.Value == 0)
            {
                mes = null;
            }
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var calendario = await _iCalendario.ListarMesesPorAnioAsync(anio, mes);

                if(calendario == null || !calendario.Any())
                {
                    _logger.LogWarning("No se encontraron meses para el año {Anio} y mes {Mes}", anio, mes);
                    throw new ExcepcionCalendario(ExcepcionCalendario.ERROR_DE_VISUALIZACION_CALENDARIO);
                }
                var listaCalendario = calendario.Select(c => new CalendarioMesDTO
                {
                    Anio = c.Anio,
                    Mes = c.Mes
                }).ToList();
                return listaCalendario;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar los roles, el error tiene relación con la base de datos.");
                throw new ExcepcionCalendario(ExcepcionCalendario.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los roles.");
                throw new ExcepcionCalendario(ExcepcionCalendario.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<CalendarioPeriodo>> ListarCalendarioPorPeriodoAsync(int periodoId)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var calendario = await _iCalendario.ListarCalendarioPorPeriodoAsync(periodoId);

                var listaCalendario = calendario.Select(c => new CalendarioPeriodo
                {
                    Fecha = c.Fecha,
                    Dia = c.Dia,
                    Mes = c.Mes,
                    Anio = c.Anio,
                    Periodo = c.Periodo.PeriodoID,
                }).ToList();
                return listaCalendario;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar el calendario por periodo, el error tiene relación con la base de datos.");
                throw new ExcepcionCalendario(ExcepcionCalendario.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar el calendario por periodo.");
                throw new ExcepcionCalendario(ExcepcionCalendario.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
