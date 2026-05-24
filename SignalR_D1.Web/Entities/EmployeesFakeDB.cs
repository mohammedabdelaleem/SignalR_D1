namespace SignalR_D1.Web.Entities;

public static class EmployeesFakeDB
{
    private static readonly List<Employee> _employees = new List<Employee>
    {
        new() { Id = 1,Name="Limo" , Age=25 , Address="Cairo"},
        new() { Id = 2,Name="Ahmed" , Age=20 , Address="Alex"},
        new() { Id = 3,Name="Sasa" , Age=15 , Address="Qalub"},
    };
    public static List<Employee> Employees { get; set; } = _employees;
}