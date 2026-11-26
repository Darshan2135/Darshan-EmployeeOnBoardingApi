using EmployeeManagementSequel.Model.Domain;
using EmployeeManagementSequel.Model.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSequel.Repository
{
    public interface IEmployeeRepository
    {
        public  Task<Employee> addEmployeeAsync(Employee employee);
        public Task<List<Employee>> getAllEmployeeAsync();
        public Task<Employee?> getByIdAsync(Guid id);
        public Task<Employee?> deleteEmployeeAsync(Guid id);
        public Task<Employee?> updateEmployeeAsync(Guid id, Employee updateEmp);
        public Task<Employee?> isUnique(string name, string department);
    }
}
