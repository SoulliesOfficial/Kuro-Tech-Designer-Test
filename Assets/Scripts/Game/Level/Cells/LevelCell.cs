using Sirenix.OdinInspector;
using UnityEngine;

public enum LevelCellType
{
    [LabelText("Path (通路)")] Path = 0,
    [LabelText("Wall (墙壁)")] Wall = 1,
    [LabelText("Ice (冰面)")] Ice = 2,
    [LabelText("Player (玩家)")] Player = 3,
    [LabelText("Box (箱子)")] Box = 4,
    [LabelText("Dye Pool (染池)")] DyePool = 5,
    [LabelText("End Point (终点)")] EndPoint = 6,
    [LabelText("Teleport (传送门)")] Teleport = 7
}

[System.Serializable]
public class LevelCell
{
    [HideInInspector] public int x;
    [HideInInspector] public int y;

    [HideInInspector]
    public LevelCellType cellType = LevelCellType.Path;

    public LevelCell()
    {
        
    }
    
    public LevelCell(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}
