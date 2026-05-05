using System.Linq.Expressions;

namespace testcoreapp.Repository.Base
{
    public interface IRepository<T> where T:class
    {
        T FindbyId(int id);
        T SelectOne(Expression<Func<T, bool>> match);
        IEnumerable<T> FindAll();
        IEnumerable<T> FindAll(params string[] agers);

        Task<T> FindbyIdAsync(int id);
        Task<IEnumerable<T>> FindAllAsync();
        Task<IEnumerable<T>> FindAllAsync(params string[] agers);
        void AddOne(T myitem);
        void UpdateOne(T myitem);
        void DeleteOne(T myitem);
        void AddList(IEnumerable<T> myitems);
        void UpdateList(IEnumerable<T> myitems);
        void DeleteList(IEnumerable<T> myitems);

    }

}
