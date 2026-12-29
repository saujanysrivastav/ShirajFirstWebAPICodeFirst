using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShirajFirstWebAPICodeFirst.Models;

namespace ShirajFirstWebAPICodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoredProcedureEmployeesController : ControllerBase
    {
        private readonly MyDbContext _context;

        //Dependency Injection done in constructor to get the instance of MyDbContext class

        public StoredProcedureEmployeesController(MyDbContext context)
        {
            _context = context;
        }



        [HttpGet]
        public async Task<IActionResult> GetAllEmployee()
        {
            using (var context = new MyDbContext())
            {
                var employee = await _context.Employees
                    .FromSqlRaw("EXEC sp_select_employees")
                    .ToListAsync();
                if (employee == null || employee.Count == 0)
                {
                    return NotFound();
                }
                return Ok(employee);
            }
        }
          
    
        [HttpGet("{empid}")]
        public async Task<IActionResult> GetEmployeeById(int empid)
        {
            using (var context = new MyDbContext())
            {

               
                var employee = await _context.Employees
                    .FromSqlRaw("EXEC sp_select_employees_ByEmpId  @EmpId = {0}", empid)
                    .ToListAsync();

             



                if (employee == null || employee.Count == 0)
                {
                    return NotFound();
                }
                return Ok(employee);
            }
        }   
    }
}
