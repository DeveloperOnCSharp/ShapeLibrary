using GeometricShapesArea.Classes;

namespace Example;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var triangle = new Triangle([1, 1, 1]);
            triangle.CalculateArea();
            Console.WriteLine(triangle.ToString());
            
            var circle = new Circle(0);
            circle.CalculateArea();
            Console.WriteLine(circle.ToString());

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}