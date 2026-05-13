using System.Collections.Generic;
using System.Data;
using Dapper;
using Domain.Models;
using Framework.Data;

namespace Framework.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Employee>(
                "GetAllEmployees",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Employee> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Employee>(
                "SearchEmployee",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Employee employee)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddEmployee",
                new
                {
                    employee.FirstName,
                    employee.LastName,
                    employee.Position,
                    employee.Salary
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Employee employee)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateEmployee",
                employee,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteEmployee",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
