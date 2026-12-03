using System;
using Problem2.Models;

namespace Problem2.Services;

public class NTreeService
{
    //adding a sibling node to the end of a level in an n ary tree
    public static Node AddSiblingToTree(Node node, string employeeName)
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

    public static Node AddChildToTree(Node node, string employeeName)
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
}
