using CajaSistema.Data;
using CajaSistema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace CajaSistema.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,ACADEMICO,TESORERO,CAJERO,MARKETING,SECRESEDE")]
    public class AutorizacionesController : Controller
    {
        public string idUsuarioActivo = "0000000001";
        private readonly ApplicationDbContext _appdbContext;

        public AutorizacionesController(ApplicationDbContext context)
        {
            _appdbContext = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var periodos = _appdbContext.listaPeriodosPeriodos.OrderByDescending(x => x.idPeriodoMatricula).ToList();
            
            var listaNiveles=_appdbContext.programacionNivels.OrderByDescending(x => x.Orden).Where(x=>x.EsCurso==true).ToList();

            ViewBag.periodo = periodos;
            ViewBag.niveles = listaNiveles;
            return View();
        }

        [HttpPost]
        public PartialViewResult TablaAutorizaciones(string periodo)
        {

            var parametro = new[]
            {
                new SqlParameter("@periodo",periodo)
            };
            var listaConceptosLibres = _appdbContext.autorizacionesListas.FromSqlRaw("[CajaWeb].[sp_ListarAutorizaciones] @periodo", parametro).ToList();
            ViewBag.Periodo = _appdbContext.listaPeriodosPeriodos.Where(x => x.periodoTexto == periodo).SingleOrDefault();
            return PartialView(listaConceptosLibres);

        }


        [HttpPost]
        public JsonResult BusquedaAlumnos(string cadena)
        {

            if (cadena is null)
            {
                cadena = "";
            }
            var parametro = new SqlParameter("@cadenabuscar", cadena);
            var listaAlumnos = _appdbContext.becadosListaALumnosBusqueda.FromSqlRaw("CajaWeb.sp_busquedaAlumnosPendientes @cadenabuscar", parametro).ToList();
            return Json(listaAlumnos);

        }

        [HttpPost]
        public JsonResult CargarAlumno(string idPersona)
        {

            var alumno = _appdbContext.personaPersona.Where(x => x.IdPersona == idPersona).SingleOrDefault();
            return Json(alumno);

        }



        [HttpPost]
        public JsonResult insertarRegistro(string idPersona,  string periodo, string curso)
        {

            idUsuarioActivo = HttpContext.Session.GetString("idPersona");
            var parameters = new[]
            {
                new SqlParameter("@opcion","insert"),
                new SqlParameter("@IdPersona",idPersona),
                new SqlParameter("@CodCurso",curso),
                new SqlParameter("@Periodo",periodo),
                new SqlParameter("@UsuarioAutorizacion",idUsuarioActivo),
                new SqlParameter("@UsuarioRegistro",idUsuarioActivo),
                new SqlParameter("@Observacion","")
            };
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    List<AuxiliarString> resultado = new List<AuxiliarString>();
                    resultado = _appdbContext.auxiliarStrings
                        .FromSqlRaw("CajaWeb.sp_RegistrarAutorizacion @opcion, @IdPersona, @CodCurso, @Periodo, @UsuarioAutorizacion, @UsuarioRegistro, @Observacion", parameters).ToList();

                    scope.Complete();
                    return Json(resultado);
                }
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }

        }

        [HttpDelete]
        public JsonResult eliminarRegistro(int idAutorizacion)
        {
            var parameters = new[]
           {
               // new SqlParameter("@returnopcion",System.Data.SqlDbType.Int) { Direction=System.Data.ParameterDirection.Output},
                new SqlParameter("@idAutorizacion",idAutorizacion),
            };
            try
            {
                _appdbContext.Database.ExecuteSqlRaw("exec CajaWeb.sp_eliminarAutorizacion @idAutorizacion", parameters);
                return Json("1");
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }
        }

        [HttpPost]
        public JsonResult obtenerListaCursos(string nivel)
        {
            //var parametro = new SqlParameter("@nivel", nivel);
            var listaCursos = _appdbContext.ProgramacionCursos.Where(x => x.CodNivelCurso == nivel&& x.Estado==1&& x.EsCurso==true).OrderBy(x => x.Orden).ToList();
            
            return Json(listaCursos);

        }

        

    }
}
