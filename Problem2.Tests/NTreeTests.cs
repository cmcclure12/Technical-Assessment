using Problem2.Models;
using Problem2.Services;
using Xunit;

namespace Problem2.Tests;

public class NTreeTests
{
    private readonly INTreeService _service = new NTreeService();
    [Fact]
    public void AddSiblingToTreeAddsSiblings()
    {
        var firstNode = new Node("First");
        _service.AddSiblingToTree(firstNode, "Second");
        Assert.Equal("Second", firstNode.NextSibling.EmployeeName);

    }

    [Fact]
    public void AddChildToTreeAddsChild()
    {
        var boss = new Node("Boss");
        _service.AddChildToTree(boss, "Worker");
        Assert.Equal("Worker", boss.FirstChild.EmployeeName);
    }

    [Fact]
    public void FindSubordinatesReturningAll()
    {
        var harry = new Node("Harry");
        _service.AddChildToTree(harry, "Chang");
        var mary = _service.AddChildToTree(harry, "Mary");
        _service.AddChildToTree(mary, "Alfonse");
        var result = _service.FindSubordinates(harry);
        Assert.Equal(new List<string>{"Chang", "Mary", "Alfonse"}, result);
    }
}
