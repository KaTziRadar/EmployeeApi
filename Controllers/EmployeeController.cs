using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/employees")]



public class EmployeesController : ControllerBase

{

    private static readonly List<Employee> _employees = new();
    private readonly EmployeeService _employeeService;

    public EmployeesController(EmployeeService employeeService)
{
    _employeeService = employeeService;
}


    [HttpGet]
    public IActionResult GetEmployees()
    {
        
       List<Employee> result = _employeeService.GetAll();

       return Ok(result);
        
    }


    [HttpPost]
    public IActionResult CreateEmployee([FromBody] Employee employee)
    {
        if(_employeeService.AddEmployee(employee))
        {
            return StatusCode(201, employee);
        }
        
        return BadRequest("Salary cannot be negative");
    }

    [HttpGet("{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        Employee? result = _employeeService.GetById(id);
        if(result == null)
        {
            return NotFound();
        }

        return Ok(result);
        
        
    }

    [HttpPut("{id}")]
    public IActionResult UpdateSalary(
        int id ,
        [FromBody] UpdateSalaryRequest request
    )
    {
       Employee? result = _employeeService.UpdateSalary(id , request.Salary) ;
       if(result != null)
        {
            return Ok(result);
        }

        return NotFound();
        
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteEmployee(int id)
    {
       
       if(_employeeService.DeleteEmployee(id))
        {
            return NoContent();
        }
       
        return NotFound();
    }








}

