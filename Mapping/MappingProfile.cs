using AutoMapper;
using WebApplication7.DTOs;
using WebApplication7.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplication7.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDTO>()
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.DepartmentName));
        }
    }
}