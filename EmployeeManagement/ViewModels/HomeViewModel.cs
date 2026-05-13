using System;
using System.Collections.ObjectModel;
using EmployeeManagement.Commands;
using Domain.Models;
using Framework.Services;

namespace EmployeeManagement.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly IEmployeeService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Employee> Records { get; set; }
        public Employee? SelectedRecord { get; set; }
        public string? SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public HomeViewModel(IEmployeeService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Records = new ObservableCollection<Employee>(_service.GetAll());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddCommand = new RelayCommand(_ => _main.OpenAddCommand.Execute(null));
            RefreshCommand = new RelayCommand(_ => Refresh());
        }

        private void Search()
        {
            var result = _service.Search(SearchText ?? "");
            Records.Clear();
            foreach (var item in result)
                Records.Add(item);
        }

        private void Delete()
        {
            if (SelectedRecord == null || SelectedRecord.Id == null)
                return;

            _service.Remove(SelectedRecord.Id.Value);
            Records.Remove(SelectedRecord);
        }

        private void Update()
        {
            if (SelectedRecord == null)
                return;

            _service.Edit(SelectedRecord);
        }

        private void Refresh()
        {
            Records.Clear();
            foreach (var item in _service.GetAll())
                Records.Add(item);
        }
    }
}
