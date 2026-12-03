using System;
using Problem2.Models;

namespace Problem2.Services;

public class NTreeService: INTreeService
{
    //adding a sibling node to the end of a level in an n ary tree
    public Node AddSiblingToTree(Node node, string employeeName)
    {
        //node is referring to the person whose sibling chain is to be added onto
        //checking if there is a starting node to attach a sibling onto and returning null if there isnt
        if(node == null)
        {
            return null;
        }
        //while loop to go to the end of the sibling line and add the new sibling without overwriting any original data
        while(node.NextSibling != null)
        {
            node = node.NextSibling;
        }
        node.NextSibling = new Node(employeeName);
        return node.NextSibling;
    }

    public Node AddChildToTree(Node node, string employeeName)
    {
        //checking if the entered parent node exists
        if(node == null)
        {
            return null;
        }
        //checking if the parent node already has a child
        //if it does have a child then adding the new child as a sibling next to the original child
        if(node.FirstChild != null)
        {
            return AddSiblingToTree(node.FirstChild, employeeName);
        }
        else
        {
            //if its the first child for that parent then adding it to the parent
            return node.FirstChild = new Node(employeeName);
        }
    }

    public List<string> FindSubordinates(Node? rootOfHierarchy)
    {
        //creating a list to store all the subordinates of the chosen root(boss)
        List<string> subordinates = new List<string>();
        
        //checking if rootOfHierarchy is null or has no children
        if(rootOfHierarchy == null || rootOfHierarchy.FirstChild == null)
        {
            return subordinates;
        }
        //the pointer that goes from one sibling through to all siblings of the parent nodes children
        Node? currentNode = rootOfHierarchy.FirstChild;

        //collecting all siblings of a parent nodes children and diving into individual siblings children
        //to collect all subordinates and add them to the list
        while(currentNode != null)
        {


            subordinates.Add(currentNode.EmployeeName);
            //if current node has a child
            if(currentNode.FirstChild!= null)
            {
                //recursively collecting the child node and all of its children before going onto next sibling
                subordinates.AddRange(FindSubordinates(currentNode));
            }
            currentNode = currentNode.NextSibling;
        }

        return subordinates;
        
    }
}
