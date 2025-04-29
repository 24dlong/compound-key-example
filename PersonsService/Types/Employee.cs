namespace PersonsService.Types;

public class Employee
{
    public int EmployerId { get; set; }
    public int EmployeeId { get; set; }
    public Person Person { get; set; }
    
    public string Email { get; set; }
}
