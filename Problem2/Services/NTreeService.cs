using System;
using Problem2.Models;

namespace Problem2.Services;

public class NTreeService
{
    public static Node AddSiblingToTree(Node node, string employeeName)
    {
        if(node == null)
        {
            return null;
        }

        while(node.NextSibling != null)
        {
            node = node.NextSibling;
        }
        node.NextSibling = new Node(employeeName);
        return node.NextSibling;
    }
}
