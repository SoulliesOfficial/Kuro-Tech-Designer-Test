using Sirenix.OdinInspector;

[System.Serializable]
public class TeleportCell : LevelCell
{
    [LabelText("传送门配对代号 (Teleport ID)")]
    public int teleportId = 1;
    
    public TeleportCell()
    {
        
    }
    
    public TeleportCell(int x, int y) : base(x, y)
    {
        
    }
}
