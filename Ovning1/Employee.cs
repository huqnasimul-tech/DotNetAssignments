using System;

namespace Ovning1;

public class Employee
{
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Employee(string name, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Namn får inte vara tomt.", nameof(name));
        }
        if (salary < 0)
        {
            throw new ArgumentException("Lönen kan inte vara negativ.", nameof(salary));
        }

        Name = name.Trim();
        Salary = salary;
    }
}
