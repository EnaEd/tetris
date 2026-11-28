namespace Core.Shapes;

/// <summary>Представляет квадратную тетрамино-фигуру O.</summary>
public class OShape : Shape
{
    /// <summary>Создаёт квадратную фигуру O.</summary>
    public OShape()
    {
        Blocks = new int[,] { { 1, 1 }, { 1, 1 } };
    }

    /// <summary>Оставляет фигуру без изменений, поскольку поворот квадрата не меняет его вид.</summary>
    public override void Rotate()
    {
        return; //no need to rotate O shape
    }
}