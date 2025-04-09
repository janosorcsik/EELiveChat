using System.Data.Entity;

namespace EELiveChat.CodeFirstDB
{
    /// <summary>
    /// Adatbázis definiciója
    /// </summary>
    public class DB : DbContext
    {
        /// <summary>
        /// Üzenet típusú adathalmaz
        /// </summary>
        public DbSet<Message> Messages { get; set; }

        /// <summary>
        /// Konstruktor
        /// </summary>
        public DB() : base("name=EELiveChatDB")
        {
        }
    }
}
