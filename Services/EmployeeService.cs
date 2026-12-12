public class EmployeeService
{
    private readonly List<Employee> _employees = new();

    public List<Employee> GetAll()
    {
        return _employees;
    }

    public bool AddEmployee(Employee employee)
    {
        if(employee.Salary < 0)
        {
            return false;
        }

        _employees.Add(employee);

        return true;
    }

    public Employee? GetById(int id)
    {

        foreach(Employee e in _employees )
        {
            if(e.Id == id)
            {
                return e;
            }
        }

        return null;
    }


    public Employee? UpdateSalary(int id, double  salary)
    {
        
        Employee? result = GetById(id);
        if(result != null)
        {
            result.Salary = salary;
            return result;
        }
        
        return null;

    }


    public bool DeleteEmployee(int id)
    {
        Employee? result = GetById(id);

        if(result == null)
        {
            return false;
        }

       return _employees.Remove(result);
    }

}