using System.Web.Mvc;

namespace EELiveChat.WEB.Controllers
{
    /// <summary>
    /// Kezdőlap controller
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Kezdőléap nézet
        /// </summary>
        public ActionResult Index()
        {
            return View();
        }
    }
}
