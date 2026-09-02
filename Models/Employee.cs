namespace backendDemo.Models;

public sealed record Employee(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string JobTitle);
