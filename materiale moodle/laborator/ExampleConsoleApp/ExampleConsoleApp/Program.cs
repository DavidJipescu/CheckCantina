using ExampleConsoleApp.Geometry;
using ExampleConsoleApp.Lists;

namespace ExampleConsoleApp;

internal static class Program
{
    private static void Main()
    {
        var point = new Point2D(1, 2);
        Console.WriteLine("The original point is: {0}", point);
        var newPoint = point
            .Translate(2, 3)
            .Scale(1.2, 1.5)
            .Rotate(Math.PI / 2);
        Console.WriteLine("The original point is: {0}", point);
        Console.WriteLine("The new point is: {0}", newPoint);
        Console.WriteLine("The distance is: {0}", newPoint.Distance(point));
        Console.WriteLine("The distance is: {0}", Point2D.Distance(newPoint, point));

        var list = new List<Point2D>
        {
            new(1, 2),
            new(2, 3),
            new(3, 4)
        };

        foreach (var t in list)
        {
            var computed = t
                .Translate(2, 3)
                .Scale(1.2, 1.5)
                .Rotate(Math.PI / 2);
            Console.WriteLine("The element point is: {0}", t);
            Console.WriteLine("The computed point is: {0}", computed);
        }
        
        foreach (var t in list
                     .Select(e => e.Translate(2, 3).Scale(1.2, 1.5).Rotate(Math.PI / 2))
                     .Where(e => e.Norm > 10))
        {
            Console.WriteLine("The selected point is: {0}", t);
        }

        var myList = new ArrayList<Point2D>
        {
            new(1, 2),
            new(2, 3),
            new(3, 4),
            new(4, 5),
            new(5, 6)
        };

        Console.WriteLine("The capacity is {0}, the length is: {1}", myList.Capacity, myList.Length);
        
        foreach (var t in myList
                     .Select(e => e.Translate(2, 3).Scale(1.2, 1.5).Rotate(Math.PI / 2))
                     .Where(e => e.Norm > 10))
        {
            Console.WriteLine("The selected point is: {0}", t);
        }
    }
}