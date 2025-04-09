using EELiveChat.CodeFirstDB;
using EELiveChat.DAL.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EELiveChat.DAL.Repositories
{
    /// <summary>
    /// Repository
    /// </summary>
    /// <typeparam name="T">Entitás</typeparam>
    public class Repository<T> : IRepository<T> where T : class
    {
        /// <summary>
        /// DB context
        /// </summary>
        protected DB Context;

        /// <summary>
        /// Konstruktor
        /// </summary>
        public Repository()
        {
            Context = new DB();
        }

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="context">DB context</param>
        public Repository(DB context)
        {
            Context = context;
        }

        /// <summary>
        /// Adathalmaz
        /// </summary>
        protected DbSet<T> DbSet => Context.Set<T>();

        /// <summary>
        /// Entitás létrehozása
        /// </summary>
        /// <param name="obj">Entitás</param>
        public virtual Task<int> CreateAsync(T obj)
        {
            DbSet.Add(obj);

            return Context.SaveChangesAsync();
        }

        /// <summary>
        /// Entitás módosítása
        /// </summary>
        /// <param name="obj">Entitás</param>
        public virtual Task<int> UpdateAsync(T obj)
        {
            var entry = Context.Entry(obj);

            DbSet.Attach(obj);

            entry.State = EntityState.Modified;

            return Context.SaveChangesAsync();
        }

        /// <summary>
        /// Entitás keresése
        /// </summary>
        /// <param name="keys">Kulcsok</param>
        public virtual Task<T> FindAsync(params object[] keys)
        {
            return DbSet.FindAsync(keys);
        }

        /// <summary>
        /// Entitások lekérése
        /// </summary>
        /// <typeparam name="TValue">Projekció típusa</typeparam>
        /// <typeparam name="TOrder">Rendezés típusa</typeparam>
        /// <param name="where">Szűrési feltétel</param>
        /// <param name="order">Rendezési feltétel növekvőre</param>
        /// <param name="select">Projekciós feltétel</param>
        public virtual Task<List<TValue>> FilterAsync<TValue, TOrder>(Expression<Func<T, bool>> where,
            Expression<Func<T, TOrder>> order, Expression<Func<T, TValue>> select)
        {
            return DbSet.Where(where).OrderBy(order).Select(select).ToListAsync();
        }

        /// <summary>
        /// Megsemmités
        /// </summary>
        public void Dispose()
        {
            Context?.Dispose();
        }
    }
}
