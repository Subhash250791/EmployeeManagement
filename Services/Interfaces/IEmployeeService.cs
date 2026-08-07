using EmployeeManagement.Models;
using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services.Interfaces
{
    public interface IEmployeeService
    {
        bool SaveEmployee(EmployeeVM model);
        List<Employee> GetEmployees();
    }
}
