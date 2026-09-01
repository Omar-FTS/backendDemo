using backendDemo.Models;

namespace backendDemo.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IReadOnlyList<Employee> _employees;

    public EmployeeService()
    {
        _employees = Array.AsReadOnly(new[]
        {
            new Employee
            {
                Id = 1,
                FirstName = "Ada",
                LastName = "Lovelace",
                Email = "ada.lovelace@example.com",
                JobTitle = "Software Engineer"
            },
            new Employee
            {
                Id = 2,
                FirstName = "Grace",
                LastName = "Hopper",
                Email = "grace.hopper@example.com",
                JobTitle = "Engineering Manager"
            },
            new Employee
            {
                Id = 3,
                FirstName = "Alan",
                LastName = "Turing",
                Email = "alan.turing@example.com",
                JobTitle = "Principal Engineer"
            },
            new Employee
            {
                Id = 4,
                FirstName = "Katherine",
                LastName = "Johnson",
                Email = "katherine.johnson@example.com",
                JobTitle = "Data Analyst"
            },
            new Employee
            {
                Id = 5,
                FirstName = "Linus",
                LastName = "Torvalds",
                Email = "linus.torvalds@example.com",
                JobTitle = "Platform Engineer"
            }
        });
    }

    public IReadOnlyList<Employee> GetAll() => _employees;
}
