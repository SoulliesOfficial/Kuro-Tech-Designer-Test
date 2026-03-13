using Sirenix.OdinInspector;

[System.Serializable]
public class ColoredCell : LevelCell
{
    [LabelText("染色属性")]
    public ColorType color = ColorType.None;
    
    public ColoredCell()
    {
        
    }
    
    public ColoredCell(int x, int y) : base(x, y)
    {
        
    }
}

public interface IColoredElement
{
    public ColorType CurrentColor { get; set; }
    public void VisualUpdateColor();
}
