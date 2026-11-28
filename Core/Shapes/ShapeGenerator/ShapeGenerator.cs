namespace Core.Shapes.ShapeGenerator;

/// <summary>Определяет сервис для создания случайных игровых фигур.</summary>
public interface IShapeGenerator
{
    /// <summary>Создаёт случайную фигуру.</summary>
    /// <returns>Новая фигура с независимой матрицей блоков.</returns>
    Shape Generate();
}

/// <summary>Создаёт случайные фигуры из набора стандартных тетрамино.</summary>
public class ShapeGenerator : IShapeGenerator
{
    private List<Shape> Shapes { get; } =
    [
        new IShape(),
        new JShape(),
        new LShape(),
        new OShape(),
        new SShape(),
        new TShape(),
        new ZShape()
    ];


    /// <summary>Выбирает случайную фигуру и возвращает её копию.</summary>
    /// <returns>Копия случайно выбранной фигуры.</returns>
    public Shape Generate()
    {
        return Random.Shared.GetItems([.. Shapes], 1).First().Copy();
    }
}