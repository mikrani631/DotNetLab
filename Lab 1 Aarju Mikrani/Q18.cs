using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1_Aarju_Mikrani
{
    // Class inside the namespace
    public class MyClass
    {
        // Non-static method
        public void Greet(string name)
        {
            Console.WriteLine("Hello, " + name + "!");
        }

        // Static method
        public static void WelcomeMessage()
        {
            Console.WriteLine("Welcome to .NET programming!");
        }
    }
}

class Program18
{
    /*static void Main(string[] args)
    {
        // Calling static method directly using class name
        Lab_1_Aarju_Mikrani.MyClass.WelcomeMessage();

        // Creating object to call non-static method
        Lab_1_Aarju_Mikrani.MyClass obj = new Lab_1_Aarju_Mikrani.MyClass();
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        obj.Greet(name);

        Console.ReadLine();
    }*/
}
   