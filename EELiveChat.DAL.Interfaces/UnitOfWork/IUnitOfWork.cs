using System;

namespace EELiveChat.DAL.Interfaces.UnitOfWork
{
    /// <summary>
    /// Unit of Work interface
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Változások mentése
        /// </summary>
        void SaveChanges();
    }
}
