using Assignment_17.DataContext;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Connecting to SQL.....");

// Your database connection details
var ConnectionString = "Server=127.0.0.1;Port=3306;Database=RecordsPortal;User=root;Password=Shubhi@123;";

try
{
    //Setup EF core
    var optionsBuilder = new DbContextOptionsBuilder<ManagementDataContext>();
    optionsBuilder.UseMySql(ConnectionString, ServerVersion.AutoDetect(ConnectionString));
    
    // Use context
    using (var context = new ManagementDataContext(optionsBuilder.Options))
    {
        // Fetch data from database
        
        //User
        var users = context.Users.ToList();
        Console.WriteLine("\n=== Users List ===");
        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Username: {user.Username}, Email: {user.Email}");
        }
        
        //Student
        var students = context.Students.ToList();
        Console.WriteLine("\n=== Students List ===");
        foreach (var student in students)
        {
            Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Email: {student.Email}");
        }
        
        //Employee
        var employees = context.Employees.ToList();
        Console.WriteLine("\n=== Employees List ===");
        foreach (var emp in employees)
        {
            Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Department: {emp.Department}, Salary: {emp.Salary}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("❌ Error: " + ex.Message);
}