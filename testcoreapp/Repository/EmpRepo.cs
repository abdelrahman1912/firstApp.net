using System.Linq.Expressions;
using testcoreapp.Data;
using testcoreapp.Models;
using testcoreapp.Repository.Base;

namespace testcoreapp.Repository
{
    public class EmpRepo : MainRepository<Employee>, IEmpRepo
    {
        private readonly AppDbContext _context;
        public EmpRepo(AppDbContext context) : base(context)
        {
            _context = context; 
        }

        public void setpayroll(Employee employee)
        {
            throw new NotImplementedException();
        }

        public decimal getsalary(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
