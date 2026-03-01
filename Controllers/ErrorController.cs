using System.Web.Mvc;

namespace MedicalApp.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult Index(int? code)
        {
            ViewBag.ErrorCode = code ?? 500;
            return View();
        }

        public ActionResult NotFound()
        {
            return View();
        }
    }
}
