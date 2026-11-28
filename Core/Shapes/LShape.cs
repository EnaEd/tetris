namespace Core.Shapes;

/// <summary>Представляет тетрамино-фигуру в форме буквы L.</summary>
public class LShape : Shape
{
    /// <summary>Создаёт фигуру L в исходном положении.</summary>
    public LShape()
    {
        Blocks = new int[,] { { 0, 0, 1 }, { 1, 1, 1 } };
    }
}