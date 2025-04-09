using EELiveChat.CodeFirstDB;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EELiveChat.DAL.Interfaces.Services
{
    /// <summary>
    /// Üzenet service interface
    /// </summary>
    public interface IMessageService : IDisposable
    {
        /// <summary>
        /// Üzenet létrehozása
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        /// <param name="text">Üzenet szövege</param>
        /// <param name="isOperatorMessage">Az üzenetet operátor küldte-e</param>
        Task CreateAsync(Guid customerIdentifier, string text, bool isOperatorMessage);

        /// <summary>
        /// Üzenetek lekérése ügyfélhez
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        Task<List<Message>> GetMessagesAsync(Guid customerIdentifier);

        /// <summary>
        /// Nem látott üzenetek lekérése
        /// </summary>
        Task<List<Message>> GetUnSeenMessagesAsync();

        /// <summary>
        /// Üzenetek látottra állítása
        /// </summary>
        /// <param name="customerIdentifier">Ügyfél azonosítója</param>
        Task SetSeenOnMessagesAsync(Guid customerIdentifier);
    }
}
