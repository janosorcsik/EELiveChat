using EELiveChat.CodeFirstDB;
using EELiveChat.DAL.Interfaces.Services;
using EELiveChat.DAL.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EELiveChat.DAL.Services
{
    /// <summary>
    /// Üzenet service
    /// </summary>
    public class MessageService : IMessageService
    {
        private readonly IDALContext context;

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="dalContext">DAL context</param>
        public MessageService(IDALContext dalContext)
        {
            context = dalContext;
        }

        /// <summary>
        /// Üzenet létrehozása
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        /// <param name="text">Üzenet szövege</param>
        /// <param name="isOperatorMessage">Az üzenetet operátor küldte-e</param>
        public async Task CreateAsync(Guid customerIdentifier, string text, bool isOperatorMessage)
        {
            var message = new Message
            {
                CustomerIdentifier = customerIdentifier,
                SentDate = DateTime.UtcNow,
                Text = text,
                HaveSeen = isOperatorMessage,
                IsOperatorMessage = isOperatorMessage
            };

            await context.Messages.CreateAsync(message);

            context.SaveChanges();
        }

        /// <summary>
        /// Üzenetek lekérése ügyfélhez
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        public Task<List<Message>> GetMessagesAsync(Guid customerIdentifier)
        {
            return context.Messages.FilterAsync(m => m.CustomerIdentifier == customerIdentifier, m => m.SentDate,
                m => m);
        }

        /// <summary>
        /// Nem látott üzenetek lekérése
        /// </summary>
        public Task<List<Message>> GetUnSeenMessagesAsync()
        {
            return context.Messages.FilterAsync(m => !m.HaveSeen && !m.IsOperatorMessage, m => m.SentDate, m => m);
        }

        /// <summary>
        /// Üzenetek látottra állítása
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        public async Task SetSeenOnMessagesAsync(Guid customerIdentifier)
        {
            foreach (var messageId in await context.Messages.FilterAsync(
                m => m.CustomerIdentifier == customerIdentifier && !m.HaveSeen, m => m.SentDate, m => m.Id))
            {
                var message = await context.Messages.FindAsync(messageId);
                message.HaveSeen = true;

                await context.Messages.UpdateAsync(message);

                context.SaveChanges();
            }
        }

        /// <summary>
        /// Megsemmités
        /// </summary>
        public void Dispose()
        {
            context?.Dispose();
        }
    }
}
