using EELiveChat.DAL.Interfaces.Repositories;

namespace EELiveChat.DAL.Interfaces.UnitOfWork
{
    /// <summary>
    /// DAL context interface
    /// </summary>
    public interface IDALContext : IUnitOfWork
    {
        /// <summary>
        /// Üzenet repository interface
        /// </summary>
        IMessageRepository Messages { get; }
    }
}
