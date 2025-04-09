using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EELiveChat.DAL.Interfaces.Repositories
{
    /// <summary>
    /// Repository interface
    /// </summary>
    /// <typeparam name="T">Entitás</typeparam>
    public interface IRepository<T> : IDisposable where T : class
    {
        /// <summary>
        /// Entitás létrehozása
        /// </summary>
        /// <param name="obj">Entitás</param>
        Task<int> CreateAsync(T obj);

        /// <summary>
        /// Entitás módosítása
        /// </summary>
        /// <param name="obj">Entitás</param>
        Task<int> UpdateAsync(T obj);

        /// <summary>
        /// Entitás keresése
        /// </summary>
        /// <param name="keys">Kulcsok</param>
        Task<T> FindAsync(params object[] keys);

        /// <summary>
        /// Entitások lekérése
        /// </summary>
        /// <typeparam name="TValue">Projekció típusa</typeparam>
        /// <typeparam name="TOrder">Rendezés típusa</typeparam>
        /// <param name="where">Szűrési feltétel</param>
        /// <param name="order">Rendezési feltétel növekvőre</param>
        /// <param name="select">Projekciós feltétel</param>
        Task<List<TValue>> FilterAsync<TValue, TOrder>(Expression<Func<T, bool>> where,
            Expression<Func<T, TOrder>> order, Expression<Func<T, TValue>> select);
    }
}
