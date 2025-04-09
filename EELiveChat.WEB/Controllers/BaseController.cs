using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace EELiveChat.WEB.Controllers
{
    /// <summary>
    /// Base controller
    /// </summary>
    [Authorize]
    public class BaseController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        /// <summary>
        /// Konstruktor
        /// </summary>
        public BaseController()
        {
        }

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="userManager">Felhasználó kezelő</param>
        /// <param name="signInManager">Bejelentkezés kezelő</param>
        public BaseController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        /// <summary>
        /// Bejelentkezés kezelő
        /// </summary>
        protected ApplicationSignInManager SignInManager
        {
            get => _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            private set => _signInManager = value;
        }

        /// <summary>
        /// Felhasználó kezelő
        /// </summary>
        protected ApplicationUserManager UserManager
        {
            get => _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            private set => _userManager = value;
        }

        /// <summary>
        /// hitelesítés kezelő
        /// </summary>
        protected IAuthenticationManager AuthenticationManager => HttpContext.GetOwinContext().Authentication;

        /// <summary>
        /// Hibák hozzáadása
        /// </summary>
        /// <param name="result">Eredmény</param>
        protected void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        // Used for XSRF protection when adding external logins
        /// <summary>
        /// Xsrf kulcs
        /// </summary>
        protected const string XsrfKey = "XsrfId";

        /// <summary>
        /// Művelet futása közbeni teendők
        /// </summary>
        /// <param name="filterContext">Filter context</param>
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            const string logOffAction = "LogOff";
            const string logOffController = "Account";

            var controller = filterContext.RouteData.Values["controller"].ToString();
            var action = filterContext.RouteData.Values["action"].ToString();

            if (action == logOffAction && controller == logOffController) return;

            var user = filterContext.HttpContext.User.Identity;

            if (user?.IsAuthenticated == true && !filterContext.IsChildAction)
            {
                if (user is ClaimsIdentity)
                {
                    var claimsIdentity = user as ClaimsIdentity;
                    var claimStamp = claimsIdentity.FindFirst("AspNet.Identity.SecurityStamp");

                    if (claimStamp != null)
                    {
                        var task = UserManager.GetSecurityStampAsync(user.GetUserId<string>());

                        if (task != null && claimStamp.Value != task.Result)
                        {
                            filterContext.Result = RedirectToAction(logOffAction, logOffController);
                            return;
                        }
                    }
                }
            }

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// Megsemmités
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
