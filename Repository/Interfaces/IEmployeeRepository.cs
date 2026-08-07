using EmployeeManagement.Models;

namespace EmployeeManagement.Repository.Interfaces
{
    public interface IEmployeeRepository
    {
        bool SaveEmployee(Employee employee);
        List<Employee> GetEmployees();
    }
}
