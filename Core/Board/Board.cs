using Ardalis.GuardClauses;
using Core.Shapes;
using Core.Shapes.ShapeGenerator;

namespace Core.Board;

/// <summary>Управляет игровым полем, текущей фигурой, столкновениями и начислением очков.</summary>
public class Board
{
    private readonly IShapeGenerator _shapeGenerator;
    /// <summary>Ширина игрового поля в клетках.</summary>
    public static readonly int Width = 10;
    /// <summary>Высота игрового поля в клетках.</summary>
    public static readonly int Height = 20;

    private const int LineScore = 100;
    /// <summary>Сетка закреплённых клеток; значение 1 обозначает занятую клетку.</summary>
    public int[,] Borders { get; } = new int[Height, Width];
    /// <summary>Текущая падающая фигура или <see langword="null"/>, если фигура ещё не создана.</summary>
    public Shape? CurrentShape { get; private set; }
    /// <summary>Общее количество очков, набранных за очищенные линии.</summary>
    public int TotalScore { get; private set; }

    /// <summary>Создаёт игровое поле с указанным генератором фигур.</summary>
    /// <param name="shapeGenerator">Сервис, создающий случайные фигуры.</param>
    /// <exception cref="ArgumentNullException"><paramref name="shapeGenerator"/> равен <see langword="null"/>.</exception>
    public Board(IShapeGenerator shapeGenerator)
    {
        Guard.Against.Null(shapeGenerator);
        _shapeGenerator = shapeGenerator;
    }
    
    /// <summary>Случайным образом выбирает фигуру и размещает её в верхней части поля.</summary>
    public void SpawnShape()
    {
        CurrentShape = _shapeGenerator.Generate();
        
        CurrentShape.X = Width / 2 - CurrentShape.Blocks.GetLength(1) / 2;
        CurrentShape.Y = 0;
    }

    /// <summary>Проверяет, столкнётся ли фигура с границей поля или закреплёнными клетками.</summary>
    /// <param name="nextX">Координата левого края предполагаемого положения.</param>
    /// <param name="nextY">Координата верхнего края предполагаемого положения.</param>
    /// <param name="shape">Проверяемая фигура; если не задана, используется текущая.</param>
    /// <returns><see langword="true"/>, если обнаружено столкновение; иначе <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Текущая или переданная фигура равна <see langword="null"/>.</exception>
    public bool CheckCollision(int nextX, int nextY, Shape? shape = null)
    {
        shape ??= CurrentShape;
        Guard.Against.Null(shape);
        
        int rows = shape.Blocks.GetLength(0);
        int cols = shape.Blocks.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                if (shape.Blocks[y, x] == 0)
                {
                    continue;
                }

                var borderX = nextX + x;
                var borderY = nextY + y;

                if (borderX < 0 || borderX >= Width || borderY < 0 || borderY >= Height)
                {
                    return true;
                }

                if (Borders[borderY, borderX] == 1)
                {
                    return true;
                }
            }
        }
        return false;
    }
    
    /// <summary>Закрепляет текущую фигуру, очищает заполненные линии и создаёт следующую.</summary>
    /// <returns><see langword="true"/>, если новая фигура помещается на поле; иначе <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Текущая фигура не создана.</exception>
    public bool LockAndSpawn()
    {
        Guard.Against.Null(CurrentShape);
        
        int rows = CurrentShape.Blocks.GetLength(0);
        int cols = CurrentShape.Blocks.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
                if (CurrentShape.Blocks[y, x] == 1 && CurrentShape.Y + y >= 0)
                    Borders[CurrentShape.Y + y, CurrentShape.X + x] = 1;
        }
        
        int cleared = ClearLines();
        TotalScore += CalculateScore(cleared);
        SpawnShape();
        
        return !CheckCollision(CurrentShape.X, CurrentShape.Y);
    }

    /// <summary>Поворачивает текущую фигуру, сдвигая её в сторону при необходимости избежать столкновения.</summary>
    /// <exception cref="ArgumentNullException">Текущая фигура не создана.</exception>
    public void RotateShape()
    {
        Guard.Against.Null(CurrentShape);
        var shape = CurrentShape.Copy();
        shape.Rotate();

        int[] kicks = [0, -1, 1, -2, 2];

        foreach (int offsetX in kicks)
        {
            if (!CheckCollision(shape.X + offsetX, shape.Y, shape))
            {
                CurrentShape = shape;
                CurrentShape.X += offsetX;
                return; 
            }
        }
    }
    
    private static int CalculateScore(int cleared)
    {
        return cleared * LineScore;
    }
    
    private int ClearLines()
    {
        int lines = 0;
        for (int y = Height - 1; y >= 0; y--)
        {
            bool full = true;
            for (int x = 0; x < Width; x++)
            {
                if (Borders[y, x] == 0)
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                lines++;
                for (int row = y; row > 0; row--)
                {
                    for (int col = 0; col < Width; col++)
                    {
                        Borders[row, col] = Borders[row - 1, col];
                    }
                }

                for (int col = 0; col < Width; col++)
                {
                    Borders[0, col] = 0;
                }
                y++;
            }
        }
        return lines;
    }
}