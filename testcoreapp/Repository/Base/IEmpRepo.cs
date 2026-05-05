using testcoreapp.Models;

namespace testcoreapp.Repository.Base
{
    public interface IEmpRepo:IRepository<Employee>
    {
        void setpayroll(Employee employee);
        decimal getsalary(Employee employee);
    }
}
