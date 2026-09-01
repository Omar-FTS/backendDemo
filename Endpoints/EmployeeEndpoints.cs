using backendDemo.Services;

namespace backendDemo.Endpoints;

public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/employees", (IEmployeeService employeeService) => employeeService.GetAllEmployees())
            .WithName("GetEmployees")
            .WithOpenApi();

        return endpoints;
    }
}
