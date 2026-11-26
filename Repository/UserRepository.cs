using EmployeeManagementSequel.Data;
using EmployeeManagementSequel.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSequel.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly EmployeeDbContext _context;
        public UserRepository(EmployeeDbContext context)
        {
            _context = context;      
        }
        public async Task<User?> LoginAsync(string userName, string password)
        {
           return await _context.users.FirstOrDefaultAsync(
                        x => x.userName == userName &&
                           x.password==password);
            
        }
    }
}
