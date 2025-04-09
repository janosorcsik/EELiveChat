using EELiveChat.DAL.Interfaces.Services;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System;
using System.Threading.Tasks;
using System.Web;

namespace EELiveChat.WEB.Hubs
{
    /// <summary>
    /// ChatHub
    /// </summary>
    public class ChatHub : Hub
    {
        private readonly IMessageService _service;

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="service">Üzenet service</param>
        public ChatHub(IMessageService service)
        {
            _service = service;
        }

        /// <summary>
        /// Üzenet küldése
        /// </summary>
        /// <param name="message">Üzenet szövege</param>
        /// <param name="isOperatorMessage">Az üzenetet operátor küldte-e</param>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        [HubMethodName("sendMessage")]
        public async Task SendMessage(string message, bool isOperatorMessage, Guid? customerIdentifier)
        {
            var userId = Guid.Empty;

            if (isOperatorMessage && customerIdentifier.HasValue && customerIdentifier.Value != Guid.Empty)
            {
                userId = customerIdentifier.Value;
            }
            else
            {
                var cookie = HttpContext.Current.Request.Cookies[Properties.Settings.Default.CookieName];

                if (!isOperatorMessage && cookie != null)
                {
                    userId = new Guid(cookie.Value);
                }
            }

            if (userId != Guid.Empty)
            {
                await _service.CreateAsync(userId, message, isOperatorMessage);

                if (isOperatorMessage)
                {
                    await _service.SetSeenOnMessagesAsync(userId);
                }

                var context = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();

                context.Clients.All.updateMessages(userId);
            }
        }
    }
}
