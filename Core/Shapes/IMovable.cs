namespace Core.Shapes;

/// <summary>Определяет операции перемещения фигуры по игровому полю.</summary>
public interface IMovable
{
    /// <summary>Перемещает объект на одну клетку вниз.</summary>
    void MoveDown();
    /// <summary>Перемещает объект на одну клетку влево.</summary>
    void MoveLeft();
    /// <summary>Перемещает объект на одну клетку вправо.</summary>
    void MoveRight();
}