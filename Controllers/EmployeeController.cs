using AutoMapper;
using EmployeeManagementSequel.Model;
using EmployeeManagementSequel.Model.Dtos;
using EmployeeManagementSequel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSequel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _empService;
     
        public EmployeeController(EmployeeService empService)
        {
            _empService = empService;
        }


        [HttpPost]
        public async Task<IActionResult> addEmployee(RequestDto reqDto)
        {
            var resDto = await _empService.addEmployeeAsync(reqDto);

            if (resDto != null)
                return CreatedAtAction(
                             nameof(getById),
                             new { id = resDto.id },
                             resDto);
            else
                return NotFound("Employee Not Found");
        }


        [HttpGet]
        public async Task<IActionResult> getAllEmpoyees()
        {
            var resDto = await _empService.getAllEmployeeAsync();
            
            if (resDto == null || resDto.Count == 0)
                return NotFound("No Employee Found");

            return Ok(resDto);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> getById(Guid id)
        {
            var resDto = await _empService.getByIdAsync(id);
            if (resDto == null)
                return NotFound("ID not found");

            return Ok(resDto);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> deleteEmployee(Guid id)
        {
            var resDto = await _empService.deleteEmployeeAsync(id);
            if (resDto == null)
                return NotFound("Employee Not Deleted (Something went wrong)");

            return Ok(resDto);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> updateEmployeeAsync(Guid id , RequestDto empdto)
        {
            var updated= await _empService.updateEmployeeAsync(id, empdto);
            if (updated==null)
                return NotFound("Internal Error");

            return Ok(updated);
        }     
    }
} 
