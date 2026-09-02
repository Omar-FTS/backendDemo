namespace backendDemo.Models;

public sealed class Employee
{
    public Employee(int id, string firstName, string lastName, string email, string jobTitle)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        JobTitle = jobTitle;
    }

    public int Id { get; }

    public string FirstName { get; }

    public string LastName { get; }

    public string Email { get; }

    public string JobTitle { get; }
}
