using EmployeeManagement.Commands;
using Domain.Models;
using Framework.Services;

namespace EmployeeManagement.ViewModels
{
    public class AddEmployeeViewModel : BaseViewModel
    {
        private readonly IEmployeeService _service;
        private readonly MainViewModel _main;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Position { get; set; }
        public decimal? Salary { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddEmployeeViewModel(IEmployeeService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var employee = new Employee
            {
                FirstName = FirstName,
                LastName = LastName,
                Position = Position,
                Salary = Salary
            };

            _service.Create(employee);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}
