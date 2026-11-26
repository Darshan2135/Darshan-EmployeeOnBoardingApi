using EmployeeManagementSequel.Data;
using EmployeeManagementSequel.Model.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSequel.Repository
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;
        public EmployeeRepository(EmployeeDbContext context)
        {
            _context = context;
        }


        public async Task<Employee> addEmployeeAsync(Employee employee)
        {
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }


        public async Task<List<Employee>> getAllEmployeeAsync() 
        { 
            return await _context.employees.ToListAsync();
        }

        public async Task<Employee?> getByIdAsync(Guid id) 
        {
           var employee =  await _context.employees.FirstOrDefaultAsync(x => x.id == id);
            return employee;
        }


        public async Task<Employee?> deleteEmployeeAsync(Guid id)
        {
            var employee = await _context.employees.FirstOrDefaultAsync(x => x.id == id);
            if (employee == null)
                return null;

            _context.employees.Remove(employee);
            await _context.SaveChangesAsync();
            return employee;
        }


        public async Task<Employee?> updateEmployeeAsync(Guid id, Employee updateEmp)
        {
            var emp = await _context.employees.FirstOrDefaultAsync(x => x.id == id);
            if (emp == null)
                return null;

            emp.name = updateEmp.name;
            emp.department = updateEmp.department;
            emp.salary = updateEmp.salary;

            await _context.SaveChangesAsync();
            return emp;    
        }

        public async Task<Employee?> isUnique(string name, string department)
        {
            return await _context.employees.FirstOrDefaultAsync(x =>
                                                    x.name.ToUpper() == name.ToUpper() &&
                                                    x.department.ToUpper() == department.ToUpper());
        }
    }
}
