using EmployeeManagementSequel.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSequel.Data
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> option) :base(option) { }

        public DbSet<Employee> employees { get; set; }
        public DbSet<User> users { get; set; }
    }
}
