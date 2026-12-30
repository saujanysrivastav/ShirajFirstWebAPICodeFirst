using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShirajFirstWebAPICodeFirst.Models;

[Route("api/[controller]")]
[ApiController]


public class EmployeesController : ControllerBase
{
    private readonly MyDbContext _context;
    public EmployeesController(MyDbContext context)
    {
        _context = context;
    }




    // GET: api/Employee
    [HttpGet]
   // [Authorize(Roles = "User")]

    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployee()
    {
        return await _context.Employees.ToListAsync();
    }

    // GET: api/Employee/5
    [HttpGet("{empid}")]
    public async Task<ActionResult<Employee>> GetEmployee(int empid)
    {
        var employee = await _context.Employees.FindAsync(empid);

        if (employee == null)
        {
            return NotFound();
        }

        return employee;
    }

    // PUT: api/Employee/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{empid}")]
    public async Task<IActionResult> PutEmployee(int? empid, Employee employee)
    {
        if (empid != employee.EmpId)
        {
            return BadRequest();
        }

        _context.Entry(employee).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmployeeExists(empid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Employee
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    //[Authorize(Roles = "Admin")]
    public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEmployee", new { empid = employee.EmpId }, employee);
    }

    // DELETE: api/Employee/5
    [HttpDelete("{empid}")]

   // [Authorize(Roles = "Admin")]

    public async Task<IActionResult> DeleteEmployee(int? empid)
    {
        var employee = await _context.Employees.FindAsync(empid);
        if (employee == null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmployeeExists(int? empid)
    {
        return _context.Employees.Any(e => e.EmpId == empid);
    }
}
