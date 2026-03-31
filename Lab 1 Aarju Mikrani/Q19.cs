using System;

// Outer namespace
namespace Company
{
    // Nested namespace
    namespace Department
    {
        public class Employee
        {
            // Non-static method
            public void ShowDetails(string name, string position)
            {
                Console.WriteLine($"Employee Name: {name}");
                Console.WriteLine($"Position     : {position}");
            }

            // Static method
            public static void WelcomeMessage()
            {
                Console.WriteLine("Welcome to the Department of the Company!");
            }
        }
    }
}

class Program19
{
    static void Main(string[] args)
    {
        // Call static method
        Company.Department.Employee.WelcomeMessage();

        // Create object for non-static method
        Company.Department.Employee emp = new Company.Department.Employee();

        Console.Write("Enter employee name: ");
        string name = Console.ReadLine();

        Console.Write("Enter position: ");
        string position = Console.ReadLine();

        emp.ShowDetails(name, position);

        Console.ReadLine();
    }
}