using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Assignment_17.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Assignment_17.DataContext;

public class ManagementDataContext: DbContext
{
    public ManagementDataContext()
    {
        
    }
    
    public ManagementDataContext (DbContextOptions<ManagementDataContext> options): base(options){}
    
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = "Server=127.0.0.1;Port=3306;Database=RecordsPortal;User=root;Password=Shubhi@123;";
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Shubhi Singhal", Email = "shubhi@gmail.com", Age = 23 },
                new Student { Id = 2, Name = "Alice Jocas", Email = "alice@gmail.com", Age = 24 }
            );
        
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Email = "admin@example.com", Password = "admin123" },
                new User { Id = 2, Username = "private", Email = "private@example.com", Password = "private123" }
            );
        
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "Mukul", Department = "HR", Salary = 50000 },
                new Employee { Id = 2, Name = "James", Department = "Developer", Salary = 70000 }
            );
        }
}