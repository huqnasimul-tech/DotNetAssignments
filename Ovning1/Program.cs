using System;
namespace Ovning1;

// Uppgift 1 
// Vilka klasser bör ingå i programmet? 
// Employee Klass och PayrollRegister klass 



class Program
{
    static void Main(string[] args)
    {
       
        Console.WriteLine("Välkommen till Payroll Register");
       
        PayrollRegister register = new PayrollRegister();
        bool runApp = true;
        string choice = Console.ReadLine();
        while (runApp)
        {
            Console.WriteLine("\nVälj ett alternativ:");
            Console.WriteLine("1. Lägg till anställd");
            Console.WriteLine("2. Skriv ut personalregister");
            Console.WriteLine("3. Avsluta");
            Console.Write("Ditt val: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployeeu(register);
                    break;
                case "2":
                    PrintRegister(register);
                    break;
                case "3":
                    runApp = false;
                    Console.WriteLine("Avslutar programmet...");
                    break;
                default:
                    Console.WriteLine("Ogiltigt val. Försök igen med 1, 2 eller 3.");
                    break;
            }
        }
       

    }


    private static void AddEmployeeu(PayrollRegister register)
    {
        
        string name;
        decimal salary;
        while (true)
        {
            Console.Write("Ange den anställdes namn: ");
            name = Console.ReadLine();
           

            if (!string.IsNullOrWhiteSpace(name))
            {
                break;
            }
            Console.WriteLine("Fel: Du måste ange ett namn.");

            Console.Write("Ange lön (kr): ");
            string salaryInput = Console.ReadLine();
            salary = Decimal.Parse(salaryInput);

            if (salary >= 0)
            {
                break;
            }
            Console.WriteLine("Fel: Ange en giltig siffra (0 eller högre).");
            Employee newEmployee = new Employee(name, salary);
            register.AddEmployee(newEmployee);
            Console.WriteLine($"'{newEmployee.Name}' har lagts till i registret!");
            
        }
        
       
    }

    
    private static void PrintRegister(PayrollRegister register)
        {
            var employees = register.GetEmployees();

           
        }
}
