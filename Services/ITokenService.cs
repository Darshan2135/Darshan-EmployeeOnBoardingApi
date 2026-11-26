using EmployeeManagementSequel.Model.Dtos;

namespace EmployeeManagementSequel.Services
{
    public interface ITokenService
    {
        Task<string?> GenerateTokenAsync(LoginDto dto);
    }
}
