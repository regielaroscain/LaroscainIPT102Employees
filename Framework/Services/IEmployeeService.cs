using System.Collections.Generic;
using Domain.Models;

namespace Framework.Services
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAll();
        IEnumerable<Employee> Search(string keyword);
        void Create(Employee employee);
        void Edit(Employee employee);
        void Remove(int id);
    }
}
