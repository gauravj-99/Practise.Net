using Microsoft.EntityFrameworkCore;
using EmployeeMabagementApi.Model;
using System.Security.Cryptography.X509Certificates;
namespace EmployeeMabagementApi.data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }
        public DbSet<Student> Students { get; set; }
    }
}