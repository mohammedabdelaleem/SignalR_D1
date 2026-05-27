using Microsoft.AspNetCore.SignalR;
using SignalR_D1.Web.Entities;

namespace SignalR_D1.Web.Hubs;

public class CoursesManagementHub : Hub
{

    //[HubMethodName("addCourse")]
    public void AddCourse(Course course)
    {
        // Add into Db
        CoursesFakeDB.Courses.Add(course);

        // broadcast to all invokers {clients}
        Clients.All.SendAsync("ReceiveNewCourse", course);
    }

}
