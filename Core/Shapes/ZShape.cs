namespace Core.Shapes;

/// <summary>Представляет тетрамино-фигуру в форме буквы Z.</summary>
public class ZShape : Shape
{
    /// <summary>Создаёт фигуру Z в исходном положении.</summary>
    public ZShape()
    {
        Blocks = new int[,] { { 1, 1, 0 }, { 0, 1, 1 } };
    }
}