using Owin;
using Microsoft.Owin;
using Microsoft.AspNet.SignalR;

[assembly: OwinStartup(typeof(EELiveChat.WEB.Startup))]

namespace EELiveChat.WEB
{
    /// <summary>
    /// Web alkalmazás indító osztály
    /// </summary>
    public partial class Startup
    {
        /// <summary>
        /// Beállítások elvégzése
        /// </summary>
        /// <param name="app">Alkalmazás</param>
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

            // Any connection or hub wire up and configuration should go here
            var hubConfiguration = new HubConfiguration
            {
#if DEBUG
                EnableDetailedErrors = true,
#endif
                EnableJavaScriptProxies = true
            };

            app.MapSignalR("/signalr", hubConfiguration);
        }
    }
}
