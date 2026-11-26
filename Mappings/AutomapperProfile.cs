using AutoMapper;
using EmployeeManagementSequel.Model.Domain;
using EmployeeManagementSequel.Model.Dtos;

namespace EmployeeManagementSequel.Mappings
{
    public class AutomapperProfile:Profile
    {
        public AutomapperProfile()
        {
            CreateMap<Employee, RequestDto>().ReverseMap();
            CreateMap<ResponseDto, Employee>().ReverseMap();
            
        }
    }
}
