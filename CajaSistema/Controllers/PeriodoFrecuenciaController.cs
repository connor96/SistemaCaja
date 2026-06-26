using CajaSistema.Data;
using CajaSistema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CajaSistema.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR")]
    public class PeriodoFrecuenciaController : Controller
    {
        private readonly ApplicationDbContext _appdbContext;

        public PeriodoFrecuenciaController(ApplicationDbContext context)
        {
            _appdbContext = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var listaperiodos = _appdbContext.listaPeriodosPeriodos.Where(x => x.visible == true).OrderByDescending(x => x.idPeriodoMatricula).ToList();

            return View(listaperiodos);
        }


        [HttpPost]
        public PartialViewResult TablaModalidadFrecuencia(int idPeriodo)
        {

            var parametro = new[]
            {
               // new SqlParameter("@returnopcion",System.Data.SqlDbType.Int) { Direction=System.Data.ParameterDirection.Output},
                new SqlParameter("@periodo",idPeriodo),
                
            };


            //var modalidades= _appdbContext.listaProgramacionModalidads.Where(x => x.Estado == 1).ToList();
            //var frecuencias = _appdbContext.listaProgramacionFrecuencia.Where(x => x.Estado == 1).ToList();
            //var modalidadFrecuencia = _appdbContext.listaPeriodoMatriculaFrecuencias.ToList();

            var listaModalidadFrecuencia = (from modalidadfrecuencia in _appdbContext.listaPeriodoMatriculaFrecuencias.Where(x => x.idPeriodoMatricula == idPeriodo).ToList()
                                            join modalidad in _appdbContext.listaProgramacionModalidads
                                            on modalidadfrecuencia.idModalidad equals modalidad.IdModalidad
                                            join frecuencia in _appdbContext.listaProgramacionFrecuencia
                                            on modalidadfrecuencia.idFrecuencia equals frecuencia.idFrecuencia
                                            select new
                                            {
                                                modalidadfrecuencia.idPeriodoMatriculaFrecuencia,
                                                modalidad.DesModalidad,
                                                frecuencia.DesFrecuencia,
                                                modalidadfrecuencia.fInicio,
                                                modalidadfrecuencia.fFinal
                                            });

            //var listaModalidadFrecuencia = _appdbContext.alumnoBusquedas.FromSqlRaw("CajaWeb.sp_listaFrecuenciaModalidad @periodo", parametro).ToList();


            ViewBag.Periodo = _appdbContext.listaPeriodosPeriodos.Where(x => x.idPeriodoMatricula == idPeriodo).SingleOrDefault();
            return PartialView(listaModalidadFrecuencia);
        }

        [HttpPost]
        public PartialViewResult ModalModalidadFrecuencia(int periodo)
        {
            
            var listaModalidad= _appdbContext.listaProgramacionModalidads.Where(x => x.Estado == 1).ToList();
            var listaFrecuencias = _appdbContext.listaProgramacionFrecuencia.Where(x => x.Estado == 1).ToList();

            
            ViewBag.listaModalidad = listaModalidad;
            ViewBag.listaFrecuencias = listaFrecuencias;

            return PartialView();
        }

        [HttpPost]
        public JsonResult RegistrarFrecuencia(PeriodoMatriculaFrecuencia frecuencia)
        {

            _appdbContext.listaPeriodoMatriculaFrecuencias.Add(frecuencia);

            try
            {
                _appdbContext.SaveChanges();
                return Json(new { success = true, message = "Se ha registrado exitosamente" });
               
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = "Error al registrar la frecuencia" +e.Message });
            }

           
        }


        [HttpPost]
        public JsonResult EliminarFrecuencia(int idPeriodoMatriculaFrecuencia)
        {
            PeriodoMatriculaFrecuencia _periodo=new PeriodoMatriculaFrecuencia { idPeriodoMatriculaFrecuencia= idPeriodoMatriculaFrecuencia
            };
            
            try
            {
                _appdbContext.listaPeriodoMatriculaFrecuencias.Attach(_periodo);
                _appdbContext.listaPeriodoMatriculaFrecuencias.Remove(_periodo);
                _appdbContext.SaveChanges();
                return Json(new { success = true, message = "Se ha eliminado exitosamente" });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = "Error al eliminar el registro" +e.Message });
            }
        }

        [HttpPost]
        public PartialViewResult ModalEditarFrecuencia(int idPeriodoModalidadFrecuencia)
        {
            var periodomodalidadfrecuencia = _appdbContext.listaPeriodoMatriculaFrecuencias.Where(x => x.idPeriodoMatriculaFrecuencia == idPeriodoModalidadFrecuencia).SingleOrDefault();
            var listaModalidad = _appdbContext.listaProgramacionModalidads.Where(x => x.Estado == 1).ToList();
            var listaFrecuencias = _appdbContext.listaProgramacionFrecuencia.Where(x => x.Estado == 1).ToList();
            ViewBag.listaModalidad = listaModalidad;
            ViewBag.listaFrecuencias = listaFrecuencias;
            return PartialView(periodomodalidadfrecuencia);
        }

        [HttpPost]
        public JsonResult EditarFrecuencia(PeriodoMatriculaFrecuencia frecuencia)
        {
            _appdbContext.listaPeriodoMatriculaFrecuencias.Update(frecuencia);
            try
            {
                _appdbContext.SaveChanges();
                return Json(new { success = true, message = "Se ha editado exitosamente" });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = "Error al editar la frecuencia" + e.Message });
            }

        }
}
}
