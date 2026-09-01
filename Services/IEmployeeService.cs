using backendDemo.Models;

namespace backendDemo.Services;

public interface IEmployeeService
{
    IReadOnlyList<Employee> GetAllEmployees();
}
