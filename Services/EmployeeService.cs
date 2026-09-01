using backendDemo.Models;

namespace backendDemo.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IReadOnlyList<Employee> _employees;

    public EmployeeService()
    {
        _employees = Array.AsReadOnly(new[]
        {
            new Employee(1, "Ada", "Lovelace", "ada.lovelace@example.com", "Software Engineer"),
            new Employee(2, "Grace", "Hopper", "grace.hopper@example.com", "Engineering Manager"),
            new Employee(3, "Alan", "Turing", "alan.turing@example.com", "Principal Engineer"),
            new Employee(4, "Katherine", "Johnson", "katherine.johnson@example.com", "Data Analyst"),
            new Employee(5, "Linus", "Torvalds", "linus.torvalds@example.com", "Platform Engineer")
        });
    }

    public IReadOnlyList<Employee> GetAllEmployees() => _employees;
}
