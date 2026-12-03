using System;

namespace Problem2.Models;

public class Node
{
    public string EmployeeName{get;set;} = string.Empty;

    public Node? FirstChild {get;set;} 
    public Node? NextSibling{get;set;}
    
    public Node(string EmployeeName)
    {
        this.EmployeeName = EmployeeName;
        
    }
}
