using EmployeeManagementSequel.Model.Domain;

namespace EmployeeManagementSequel.Repository
{
    public interface IUserRepository
    {
        public Task<User?> LoginAsync(string userName, string password);
    }
}
