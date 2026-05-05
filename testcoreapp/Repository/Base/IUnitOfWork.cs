using testcoreapp.Models;

namespace testcoreapp.Repository.Base
{
    public interface IUnitOfWork:IDisposable
    {
        IRepository<Items>items{ get; }
        IEmpRepo employees{ get; }
        int commitchanges();
        public Task<int> CommitChangesAsync();



    }
}
