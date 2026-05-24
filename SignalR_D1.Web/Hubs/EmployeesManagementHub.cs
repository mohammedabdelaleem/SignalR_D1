using Microsoft.AspNetCore.SignalR;
using SignalR_D1.Web.Entities;

namespace SignalR_D1.Web.Hubs;

public class EmployeesManagementHub : Hub
{
    public void AddEmployee(Employee employee)
    {
        // adding into db
        EmployeesFakeDB.Employees.Add(employee);

        //broadcasting to all subscribers 
        Clients.All.SendAsync("RecievingNewEmp", employee);
    }
}
