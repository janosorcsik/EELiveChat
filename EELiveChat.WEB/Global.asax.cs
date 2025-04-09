using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace EELiveChat.WEB
{
    /// <summary>
    /// Web alkalmazás osztály
    /// </summary>
    public class MvcApplication : HttpApplication
    {
        /// <summary>
        /// web alkalmazás indulása
        /// </summary>
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            MvcHandler.DisableMvcResponseHeader = true;
        }
    }
}
