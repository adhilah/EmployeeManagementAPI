using Microsoft.AspNetCore.Mvc;
using WebApplication7.Data;
using WebApplication7.Models;
using WebApplication7.DTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace WebApplication7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // CREATE Department + Employee
        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return Ok(emp);
        }

        // GET with DTO + Lazy Loading
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _context.Employees.ToList();

            var data = _mapper.Map<List<EmployeeDTO>>(employees);

            return Ok(data);
        }
    }
}