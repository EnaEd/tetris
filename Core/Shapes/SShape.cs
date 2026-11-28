namespace Core.Shapes;

/// <summary>Представляет тетрамино-фигуру в форме буквы S.</summary>
public class SShape : Shape
{
    /// <summary>Создаёт фигуру S в исходном положении.</summary>
    public SShape()
    {
        Blocks = new int[,] { { 0, 1, 1 }, { 1, 1, 0 } };
    }
}