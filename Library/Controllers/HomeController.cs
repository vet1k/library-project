using System.Web.Mvc;

namespace Library.Controllers
{
    public class HomeController : Controller
    {
        // GET: /
        // Головна сторінка
        public ActionResult Index()
        {
            return View();
        }
    }
}