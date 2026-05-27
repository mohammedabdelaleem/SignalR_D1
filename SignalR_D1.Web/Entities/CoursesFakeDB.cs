namespace SignalR_D1.Web.Entities;

public static class CoursesFakeDB
{

    private static List<Course> _courses = new List<Course>
    {
        new() { Id = 1001 , Name = "Database Fundementals", Hours=35},
        new() { Id = 1002 , Name = "Network Fundementals", Hours=30},
        new() { Id = 1003 , Name = "Backend Fundementals", Hours=22},
    };


    public static List<Course> Courses { get; set; }= _courses;
}
