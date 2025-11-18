namespace GeometricShapesArea.Abstract;

/// <summary>
///  GeometricShapeArguments - кол-во входных данных, сторон, углов и т.д
/// </summary>
public abstract class Shape<T, K>
{
    protected K Area {get; set; }
    protected T ShapeArguments {get; set; } 

    public override string ToString()
    {
        return $"Площадь = {Area}";
    }
}