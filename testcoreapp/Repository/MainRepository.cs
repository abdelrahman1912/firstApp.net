using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using testcoreapp.Data;
using testcoreapp.Repository.Base;

namespace testcoreapp.Repository
{
    public class MainRepository<T> : IRepository<T> where T : class
    {
        protected AppDbContext context;

        public MainRepository(AppDbContext context)
        {
            this.context = context;
        }

        public T FindbyId(int id)
        {
            return context.Set<T>().Find(id);
        }

        public async Task<T> FindbyIdAsync(int id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public T SelectOne(Expression<Func<T, bool>> match)
        {
            return context.Set<T>().FirstOrDefault(match);
        }

        public IEnumerable<T> FindAll()
        {
            return context.Set<T>().ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public IEnumerable<T> FindAll(params string[] includes)
        {
            IQueryable<T> query = context.Set<T>();

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync(params string[] includes)
        {
            IQueryable<T> query = context.Set<T>();

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.ToListAsync();
        }

        public void AddOne(T myitem)
        {
            context.Set<T>().Add(myitem);
        }

        public void UpdateOne(T myitem)
        {
            context.Set<T>().Update(myitem);
        }

        public void DeleteOne(T myitem)
        {
            context.Set<T>().Remove(myitem);
        }

        public void AddList(IEnumerable<T> myitems)
        {
            context.Set<T>().AddRange(myitems);
        }

        public void UpdateList(IEnumerable<T> myitems)
        {
            context.Set<T>().UpdateRange(myitems);
        }

        public void DeleteList(IEnumerable<T> myitems)
        {
            context.Set<T>().RemoveRange(myitems);
        }
    }
}