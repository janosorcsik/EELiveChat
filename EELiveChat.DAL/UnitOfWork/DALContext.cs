using System;
using EELiveChat.CodeFirstDB;
using EELiveChat.DAL.Interfaces.Repositories;
using EELiveChat.DAL.Interfaces.UnitOfWork;
using EELiveChat.DAL.Repositories;

namespace EELiveChat.DAL.UnitOfWork
{
    /// <summary>
    /// DAL context
    /// </summary>
    public class DALContext : IDALContext
    {
        private readonly DB dbContext;

        private IMessageRepository messages;

        /// <summary>
        /// Konstruktor
        /// </summary>
        public DALContext()
        {
            dbContext = new DB();
        }

        /// <summary>
        /// Üzenet repository interface
        /// </summary>
        public IMessageRepository Messages => messages ?? (messages = new MessageRepository(dbContext));

        /// <summary>
        /// Változások mentése
        /// </summary>
        public void SaveChanges()
        {
            dbContext.SaveChanges();
        }

        /// <summary>
        /// Megsemmités
        /// </summary>
        public void Dispose()
        {
            messages?.Dispose();

            dbContext?.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
