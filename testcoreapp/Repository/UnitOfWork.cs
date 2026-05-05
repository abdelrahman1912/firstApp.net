using testcoreapp.Data;
using testcoreapp.Models;
using testcoreapp.Repository.Base;

namespace testcoreapp.Repository
{
    public class UnitOfWork:IUnitOfWork
    {
        public UnitOfWork(AppDbContext context) { 
            _appDbContext=context;
            items=new MainRepository<Items>(context);
            employees=new EmpRepo(context);
        }
        private readonly AppDbContext _appDbContext;

        public IRepository<Items> items { get; private set; }

        public IEmpRepo employees { get; private set; }

        public int commitchanges()
        {
            return _appDbContext.SaveChanges();
        }

        public void Dispose()
        {
            _appDbContext.Dispose();
        }
        public async Task<int> CommitChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }
    }
}
