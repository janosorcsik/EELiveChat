using EELiveChat.DAL.Interfaces.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace EELiveChat.WEB.Controllers
{
    /// <summary>
    /// Chat controller
    /// </summary>
    public class ChatController : Controller
    {
        private readonly IMessageService _service;

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="service">Üzenet service</param>
        public ChatController(IMessageService service)
        {
            _service = service;
        }

        /// <summary>
        /// Ügyfél nézet
        /// </summary>
        public ActionResult Customer()
        {
            var cookieName = Properties.Settings.Default.CookieName;

            var userId = Guid.Empty;

            if (!Request.Cookies.AllKeys.Contains(cookieName))
            {
                userId = Guid.NewGuid();

                var cookie = new HttpCookie(cookieName, userId.ToString())
                {
                    Expires = DateTime.UtcNow.AddYears(1),
                    HttpOnly = true
                };

                Response.Cookies.Add(cookie);
            }
            else
            {
                var cookie = Request.Cookies[Properties.Settings.Default.CookieName];

                if (cookie != null)
                {
                    userId = new Guid(cookie.Value);
                }
            }

            return View(userId);
        }

        /// <summary>
        /// Operátor nézet
        /// </summary>
        public ActionResult Operator()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new {returnUrl = "/Chat/Operator"});
            }

            return View();
        }

        /// <summary>
        /// Üzenetek lekérése ügyfélhez
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        public async Task<ActionResult> GetMessages(Guid? customerIdentifier)
        {
            var userId = Guid.Empty;

            if (customerIdentifier.HasValue && customerIdentifier.Value != Guid.Empty)
            {
                userId = customerIdentifier.Value;
            }
            else
            {
                var cookie = Request.Cookies[Properties.Settings.Default.CookieName];

                if (cookie != null)
                {
                    userId = new Guid(cookie.Value);
                }
            }

            var messages = await _service.GetMessagesAsync(userId);

            return PartialView("_Messages", messages);
        }

        /// <summary>
        /// Nem látott üzenetek lekérése
        /// </summary>
        public async Task<ActionResult> GetUnSeenMessages()
        {
            var messages = (await _service.GetUnSeenMessagesAsync())
                .GroupBy(m => m.CustomerIdentifier, m => m, (_, g) => g.LastOrDefault()).ToList();

            return PartialView("_UnSeenMessages", messages);
        }
    }
}
