using Problem2.Models;
using Problem2.Services;

namespace Problem2;

public class Program
{
    public static void Main(string[] args)
    {
        INTreeService employmentTree = new NTreeService();

        //seeding tree data
        Node Joe = new Node("Joe");
        //only needd to call addchild as addchild calls addsibling in it already
        var Harry = employmentTree.AddChildToTree(Joe, "Harry");
        var Chang = employmentTree.AddChildToTree(Harry, "Chang");
        var Mary = employmentTree.AddChildToTree(Harry, "Mary");
        var Alfonse = employmentTree.AddChildToTree(Mary, "Alfonse");
       

        string? userInput = string.Empty;
        do
        {
            Console.WriteLine("Please select the number of the action you would like to perform\n 1. See employee subordinates\n 2. Exit");
            userInput =Console.ReadLine();
            if(userInput == "1")
            {
                Console.WriteLine("Which employees subordinates would you like to see?");
                Console.Write(Joe.EmployeeName);
                foreach(var name in employmentTree.FindSubordinates(Joe))
                {
                    Console.Write(", "+name);
                }
                Console.WriteLine();
                string? employeeName = Console.ReadLine()?.Trim().ToLower();
                
                
                if(employeeName== "joe")
                {
                    Console.WriteLine("All subordinates for Joe:");
                    Console.WriteLine(string.Join(", ", employmentTree.FindSubordinates(Joe)));

                }
                else if(employeeName == "harry")
                {
                    Console.WriteLine("All subordinates for Harry:");
                    Console.WriteLine(string.Join(", ", employmentTree.FindSubordinates(Harry)));

                }
                else if(employeeName == "chang")
                {
                    Console.WriteLine("All subordinates for Chang:");
                    Console.WriteLine(string.Join(", ", employmentTree.FindSubordinates(Chang)));

                }
                else if(employeeName == "mary")
                {
                    Console.WriteLine("All subordinates for Mary:");
                    Console.WriteLine(string.Join(", ", employmentTree.FindSubordinates(Mary)));

                }
                else if(employeeName == "alfonse")
                {
                    Console.WriteLine("All subordinates for Alfonse:");
                    Console.WriteLine(string.Join(", ", employmentTree.FindSubordinates(Alfonse)));

                }
                else
                {
                    Console.WriteLine("Please check the spelling of employee names");
                }
                Console.WriteLine();

            }
            else if(userInput != "2")
            {
                Console.WriteLine("Please enter a valid option");
            }
            
            
        } while(userInput != "2");
     
    }
}