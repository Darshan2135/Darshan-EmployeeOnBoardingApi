using AutoMapper;
using EmployeeManagementSequel.Data;
using EmployeeManagementSequel.Model.Domain;
using EmployeeManagementSequel.Model.Dtos;
using EmployeeManagementSequel.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSequel.Services
{
    public class EmployeeService 
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }


        public async Task<ResponseDto> addEmployeeAsync(RequestDto reqDto)
        {
            var emp =await _employeeRepository.isUnique(reqDto.name, reqDto.department);
            if (emp != null)
                throw new InvalidOperationException("Employee Already Exist Add Different employee");


            var employee =await _employeeRepository.addEmployeeAsync(_mapper.Map<Employee>(reqDto));
            return _mapper.Map<ResponseDto>(employee);  
        }


        public async Task<List<ResponseDto>> getAllEmployeeAsync()
        {
            var employee = await _employeeRepository.getAllEmployeeAsync();
            return _mapper.Map<List<ResponseDto>>(employee);
        }


        public async Task<ResponseDto> getByIdAsync(Guid id)
        {
            var employee = await _employeeRepository.getByIdAsync(id);
            return _mapper.Map<ResponseDto>(employee);
        }
                                          

        public async Task<ResponseDto> deleteEmployeeAsync(Guid id)
        {
            var employee = await _employeeRepository.deleteEmployeeAsync(id);
            if (employee == null)
                return null;

            return  _mapper.Map<ResponseDto>(employee);
        }


        public async Task<ResponseDto> updateEmployeeAsync(Guid id, RequestDto empdto)
        {
            var emp = await _employeeRepository.updateEmployeeAsync(id, _mapper.Map<Employee>(empdto));
            if (emp == null)
                return null;

            return _mapper.Map<ResponseDto>(emp);
        }
    }
}
