namespace ExampleConsoleApp.Geometry;

public class Point2D
{
    public Point2D(double x = 0, double y = 0)
    {
        X = x;
        Y = y;
    }
    
    public double X { get; init; }
    public double Y { get; init; }
    public double Norm => Math.Sqrt(X * X + Y * Y);
    public override string ToString() => $"Point(X = {X}, Y = {Y}, Norm = {Norm})";
    public double Distance(Point2D other) => Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
    public static double Distance(Point2D point, Point2D other) => Math.Sqrt(Math.Pow(point.X - other.X, 2) + Math.Pow(point.Y - other.Y, 2));
    public Point2D Translate(double dx, double dy) => new(X + dx, Y + dy);
    public Point2D Scale(double sx, double sy) => new(X * sx, Y * sy);
    public Point2D Rotate(double angle) => new(X * Math.Cos(angle) - Y * Math.Sin(angle), X * Math.Sin(angle) + Y * Math.Cos(angle));
}