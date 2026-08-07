using EmployeeManagement.ViewModels;
using EmployeeManagement.Models;
using EmployeeManagement.Repository.Interfaces;
using EmployeeManagement.Services.Interfaces;

namespace EmployeeManagement.Services.Implementations
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public bool SaveEmployee(EmployeeVM model)
        {
            Employee employee = new Employee
            {
                EmployeeName = model.EmployeeName,
                Email = model.Email,
                Mobile = model.Mobile,
                Gender = model.Gender,
                Department = model.Department,
                Salary = model.Salary,
                Address = model.Address
            };

            return _repo.SaveEmployee(employee);
        }
        public List<Employee> GetEmployees()
        {
            return _repo.GetEmployees();
        }
    }
}
