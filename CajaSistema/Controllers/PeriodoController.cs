using CajaSistema.Data;
using CajaSistema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CajaSistema.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,ACADEMICO,SECRESEDE")]
    public class PeriodoController : Controller
    {
        ListaPeriodo _periodoLista;

        private readonly ApplicationDbContext _appdbContext;
        //private string idUsuarioActivo = "0000000001";
        public PeriodoController(ApplicationDbContext context)
        {
            _appdbContext = context;
        }

        [HttpGet]
        public IActionResult Index()
        {

            var periodoLista = _appdbContext.listaPeriodosPeriodos.OrderByDescending(x=>x.idPeriodoMatricula).ToList();

            return View(periodoLista);
        }


        [HttpPost]
        public JsonResult eliminarPeriodo(int idPeriodo)
        {
            _periodoLista = new ListaPeriodo { idPeriodoMatricula = idPeriodo };
            try
            {
                _appdbContext.listaPeriodosPeriodos.Attach(_periodoLista);
                _appdbContext.listaPeriodosPeriodos.Remove(_periodoLista);
                _appdbContext.SaveChanges();
                return Json("1");
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }
        }

        [HttpPost]
        public PartialViewResult detallePeriodo(int idPeriodo)
        {
            ListaPeriodo periodo = new ListaPeriodo();

            periodo = _appdbContext.listaPeriodosPeriodos.Where(p => p.idPeriodoMatricula == idPeriodo).FirstOrDefault();

            return PartialView(periodo);
           
        }

        [HttpPost]
        public JsonResult actualizarPeriodo(ListaPeriodo periodo)
        {
            _appdbContext.listaPeriodosPeriodos.Update(periodo);
            try
            {
                _appdbContext.SaveChanges();
                return Json("1");
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }

        }

        [HttpPost]
        public JsonResult registrarPeriodo(ListaPeriodo periodo)
        {
            _appdbContext.listaPeriodosPeriodos.Add(periodo);

            try
            { 
                _appdbContext.SaveChanges();
                return Json("1");
            }
            catch (Exception e)
            {
                return Json(e.Message);
            }
        }

        
    }
}

