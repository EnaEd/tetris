namespace Core.Shapes;

/// <summary>Представляет прямую тетрамино-фигуру из четырёх клеток.</summary>
public class IShape : Shape
{
    /// <summary>Создаёт прямую фигуру, расположенную горизонтально.</summary>
    public IShape()
    {
        Blocks = new int[,] { { 1, 1, 1, 1 } };
    }
}