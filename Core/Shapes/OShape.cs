namespace Core.Shapes;

public class OShape : Shape
{
    public OShape()
    {
        Blocks = new int[,] { { 1, 1 }, { 1, 1 } };
    }

    public override void Rotate()
    {
        return; //no need to rotate O shape
    }
}