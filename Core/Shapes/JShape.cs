namespace Core.Shapes;

/// <summary>Представляет тетрамино-фигуру в форме буквы J.</summary>
public class JShape : Shape
{
    /// <summary>Создаёт фигуру J в исходном положении.</summary>
    public JShape()
    {
        Blocks = new[,] { { 1, 0, 0 }, { 1, 1, 1 } };
    }
}