using Problem2.Models;
using Problem2.Services;

namespace Problem2;

public class Program
{
    public static void Main(string[] args)
    {
        INTreeService employmentTree = new NTreeService();

        Node Joe = new Node("Joe"); //seeding the route of the tree;
        //only needd to call addchild as addchild calls addsibling in it already
        var Harry = employmentTree.AddChildToTree(Joe, "Harry");
        var Chang = employmentTree.AddChildToTree(Harry, "Chang");
        var Mary = employmentTree.AddChildToTree(Harry, "Mary");
        var Alfonse = employmentTree.AddChildToTree(Mary, "Alfonse");

        List<string> allSub = employmentTree.FindSubordinates(Harry);
        
        
        foreach(var name in allSub)
        {
            System.Console.WriteLine(name);
        }

        //string userInput = string.Empty;
       // do
      //  {
            
      //  } while(userInput !="3");
    }
}