namespace Core.Shapes;

/// <summary>Представляет тетрамино-фигуру в форме буквы T.</summary>
public class TShape : Shape
{
    /// <summary>Создаёт фигуру T в исходном положении.</summary>
    public TShape()
    {
        Blocks = new int[,] { { 1, 1, 1 }, { 0, 1, 0 } };
    }
}