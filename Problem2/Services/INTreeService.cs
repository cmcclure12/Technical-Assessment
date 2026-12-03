using System;
using Problem2.Models;
namespace Problem2.Services;

public interface INTreeService
{
    Node AddSiblingToTree(Node node, string employeeName);
    Node AddChildToTree(Node node, string employeeName);
    List<string> FindSubordinates(Node rootOfHierarchy);
}
