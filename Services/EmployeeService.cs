using backendDemo.Models;

namespace backendDemo.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IReadOnlyList<Employee> employees;

    public EmployeeService()
    {
        employees = new List<Employee>
        {
            new()
            {
                Id = 1,
                FirstName = "Ada",
                LastName = "Lovelace",
                Email = "ada.lovelace@example.com",
                JobTitle = "Software Engineer"
            },
            new()
            {
                Id = 2,
                FirstName = "Grace",
                LastName = "Hopper",
                Email = "grace.hopper@example.com",
                JobTitle = "Engineering Manager"
            },
            new()
            {
                Id = 3,
                FirstName = "Alan",
                LastName = "Turing",
                Email = "alan.turing@example.com",
                JobTitle = "Principal Engineer"
            },
            new()
            {
                Id = 4,
                FirstName = "Katherine",
                LastName = "Johnson",
                Email = "katherine.johnson@example.com",
                JobTitle = "Data Analyst"
            },
            new()
            {
                Id = 5,
                FirstName = "Linus",
                LastName = "Torvalds",
                Email = "linus.torvalds@example.com",
                JobTitle = "Platform Engineer"
            }
        }.AsReadOnly();
    }

    public IReadOnlyList<Employee> GetEmployees() => employees;
}
