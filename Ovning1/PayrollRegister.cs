namespace Ovning1;

public class PayrollRegister
{
    private List<Employee> employees;

    public PayrollRegister()
    {
        employees = new List<Employee>();
    }

    public void AddEmployee(Employee employee)
    {
        if (employee == null)
        {
            throw new ArgumentNullException(nameof(employee), "Anställd kan inte vara null.");
        }
        employees.Add(employee);
    }

    public void PrintRegister()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Inga anställda i registret.");
            return;
        }

        Console.WriteLine("\nPersonalregister:");
        foreach (var employee in employees)
        {
            Console.WriteLine($"Namn: {employee.Name}, Lön: {employee.Salary:C}");
        }
    }

    internal IEnumerable<object> GetEmployees()
    {
        throw new NotImplementedException();
    }
}
