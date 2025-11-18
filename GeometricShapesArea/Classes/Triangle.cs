using GeometricShapesArea.Abstract;
using GeometricShapesArea.Interfaces;

namespace GeometricShapesArea.Classes;

public class Triangle : Shape<double[], double>, ICalculatingArea, IChekShapes
{

    public Triangle(double[] arguments)
    {

        if(!CheckShape(arguments)) throw new ArgumentException("Такого треугольника не существует");
        ShapeArguments = arguments;
    }
    
    public double CalculateArea()
    {
        var hP = (ShapeArguments[0] + ShapeArguments[1] + ShapeArguments[2])/2;
        return Area = Math.Sqrt(hP*(hP-ShapeArguments[0])*(hP - ShapeArguments[1])*(hP - ShapeArguments[2]));
    }
    
    /// <summary>
    ///  Метод, проверяющий корректность сторон треугольника
    /// </summary>
    /// <param name="arguments"></param>
    public bool CheckShape(double[] arguments)
    {
        foreach (var shapeArguments in arguments)
        {
            if(shapeArguments <= 0) throw new ArgumentException("Стороны должны быть > 0");
        }
        if(arguments.Length == 3)
        {
            return (arguments[0] +  arguments[1] > arguments[2]
                 && arguments[1] + arguments[2] > arguments[0]
                 && arguments[2] + arguments[0] > arguments[1]);
        }
        return false;
    }
}