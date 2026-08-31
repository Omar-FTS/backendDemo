using backendDemo.Models;

namespace backendDemo.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IReadOnlyList<Employee> _employees = new List<Employee>
    {
        new(1, "Ada",       "Lovelace", "ada.lovelace@example.com",       "Software Engineer"),
        new(2, "Grace",     "Hopper",   "grace.hopper@example.com",       "Engineering Manager"),
        new(3, "Alan",      "Turing",   "alan.turing@example.com",        "Principal Engineer"),
        new(4, "Katherine", "Johnson",  "katherine.johnson@example.com",  "Data Analyst"),
        new(5, "Linus",     "Torvalds", "linus.torvalds@example.com",     "Platform Engineer"),
    }.AsReadOnly();

    public IReadOnlyList<Employee> GetAll() => _employees;
}
