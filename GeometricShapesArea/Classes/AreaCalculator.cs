using GeometricShapesArea.Interfaces;

namespace GeometricShapesArea.Classes;

public class AreaCalculator
{
    public static double CalculateArea(ICalculatingArea shapes)
    {
        return shapes.CalculateArea();
    }
}