namespace GeometricShapesArea.Classes;
using GeometricShapesArea.Abstract;
using GeometricShapesArea.Interfaces;

public class Circle : Shape<double, double>, ICalculatingArea, IChekShapes
{
    public Circle(double argument)
    {
        if(!CheckShape(argument)) throw new ArgumentException("Радиус должен быть > 0");
        ShapeArguments = argument;
    }

    public double CalculateArea()
    {
        return Area = Math.PI * ShapeArguments * ShapeArguments;
    }

    public bool CheckShape(params double[] arguments)
    {
        foreach (var shapeArguments in arguments)
        {
            if(shapeArguments <= 0) return false;
        }

        return true;
    }
}