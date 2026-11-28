namespace Core.Shapes;

/// <summary>Содержит расположение и геометрию фигуры на игровом поле.</summary>
public class BaseShape
{
    /// <summary>Матрица клеток фигуры; единицы обозначают заполненные клетки.</summary>
    public int[,] Blocks { get; protected set; } = new int[0, 0];
    /// <summary>Матрица клеток фигуры, зарезервированная для повёрнутого положения.</summary>
    public int[,] RotatedBlocks { get; protected set; } = new int[0, 0];
    /// <summary>Горизонтальная координата левого края фигуры на поле.</summary>
    public int X { get; set; }
    /// <summary>Вертикальная координата верхнего края фигуры на поле.</summary>
    public int Y { get; set; }
}

/// <summary>Предоставляет стандартное перемещение и поворот игровой фигуры.</summary>
public class Shape : BaseShape, IMovable, IRotatable
{
    /// <summary>Перемещает фигуру на одну клетку вниз.</summary>
    public void MoveDown()
    {
        Y++;
    }

    /// <summary>Перемещает фигуру на одну клетку влево.</summary>
    public void MoveLeft()
    {
        X--;
    }

    /// <summary>Перемещает фигуру на одну клетку вправо.</summary>
    public void MoveRight()
    {
        X++;
    }

    /// <summary>Поворачивает матрицу фигуры на 90 градусов по часовой стрелке.</summary>
    public virtual void Rotate()
    {
        var rows = Blocks.GetLength(0);
        var cols = Blocks.GetLength(1);
        var rotated = new int[cols, rows];
        for (var y = 0; y < rows; y++)
        {
            for (var x = 0; x < cols; x++)
            {
                rotated[x, rows - 1 - y] = Blocks[y, x];
            }
        }
        
        Blocks = rotated;
    }

    /// <summary>Создаёт копию фигуры с отдельной копией матрицы клеток.</summary>
    /// <returns>Копия этой фигуры с теми же координатами и геометрией.</returns>
    public Shape Copy()
    {
        var shape = (Shape)MemberwiseClone();
        shape.Blocks = (int[,])Blocks.Clone();
        return shape;
    }
    
};