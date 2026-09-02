namespace backendDemo.Models;

public sealed class Employee
{
    public int Id { get; init; }

    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public required string Email { get; init; }

    public required string JobTitle { get; init; }
}
