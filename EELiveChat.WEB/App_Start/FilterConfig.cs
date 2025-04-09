using System.Web.Mvc;

namespace EELiveChat.WEB
{
    /// <summary>
    /// Filter config
    /// </summary>
    public static class FilterConfig
    {
        /// <summary>
        /// Globalfilterek regisztrálása
        /// </summary>
        /// <param name="filters">Filterek</param>
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
