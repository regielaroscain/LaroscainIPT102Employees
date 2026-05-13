using System.Collections.Generic;
using Domain.Models;

namespace Framework.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        IEnumerable<Employee> Search(string keyword);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
