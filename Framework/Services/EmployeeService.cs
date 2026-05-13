using System;
using System.Collections.Generic;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Employee> GetAll()
            => _repository.GetAll();

        public IEnumerable<Employee> Search(string keyword)
            => _repository.Search(keyword);

        public void Create(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.FirstName))
                throw new Exception("First Name is required");

            _repository.Add(employee);
        }

        public void Edit(Employee employee)
            => _repository.Update(employee);

        public void Remove(int id)
            => _repository.Delete(id);
    }
}
