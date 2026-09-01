using backendDemo.Services;

public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this WebApplication app)
    {
        app.MapGet("/employees", (IEmployeeService employeeService) => employeeService.GetAll())
            .WithName("GetEmployees")
            .WithOpenApi();
    }
}
