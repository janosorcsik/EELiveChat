using EELiveChat.CodeFirstDB;
using EELiveChat.DAL.Interfaces.Repositories;

namespace EELiveChat.DAL.Repositories
{
    /// <summary>
    /// Üzenet repository
    /// </summary>
    public class MessageRepository : Repository<Message>, IMessageRepository
    {
        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="context">DB context</param>
        public MessageRepository(DB context) : base(context)
        {
        }
    }
}
