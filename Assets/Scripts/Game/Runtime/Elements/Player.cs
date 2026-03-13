using UnityEngine;

public class Player : EntityElementBase
{
    public static Player Instance { get; private set; }

    #region 生命周期

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsAnimating) return;

        Vector2Int inputDir = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W))
        {
            inputDir = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            inputDir = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            inputDir = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            inputDir = Vector2Int.right;
        }

        if (inputDir != Vector2Int.zero)
        {
            inputDir = CameraController.Instance.GetRelativeDirection(inputDir);
            TryMove(inputDir);
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            GameManager.Instance.Undo();
        }
    }

    #endregion

    #region 移动演算

    /// <summary>
    /// 尝试让玩家向指定方向移动，同时产生相应的回溯命令。
    /// 包含对于前方实体和地板的探测。
    /// </summary>
    /// <param name="dir">移动轴向向量</param>
    private void TryMove(Vector2Int dir)
    {
        Vector2Int targetPos = GridPosition + dir;

        if (!GameManager.Instance.IsInBounds(targetPos)) // 越界处理
        {
            return;
        }

        EntityElementBase obstacle = GameManager.Instance.GetEntityAt(targetPos);
        CommandGroup turnGroup = new CommandGroup();

        if (obstacle != null) // 前方有实体，可能是箱子或者墙
        {
            if (obstacle is Box box)
            {
                if (box.TrySlide(dir, turnGroup, this)) // 让箱子模拟它的整条路线，如果可以推动，玩家再进行行动
                {
                    turnGroup.Add(new Command.Move(this, GridPosition, targetPos)); // 玩家跟上一步
                    FloorElementBase floor = GameManager.Instance.GetFloorAt(targetPos);
                    if (floor != null) // 地板决定玩家后续的行动
                    {
                        Vector2Int currentPos = targetPos;
                        floor.OnEntityStepOn(this, turnGroup, ref currentPos, dir);
                    }
                }
                else
                {
                    return; // 没推动箱子
                }
            }
            else
            {
                return; // 撞墙
            }
        }
        else
        {

            turnGroup.Add(new Command.Move(this, GridPosition, targetPos)); // 前方无实体，玩家自己移动

            FloorElementBase floor = GameManager.Instance.GetFloorAt(targetPos);
            if (floor != null) // 地板决定玩家后续的行动
            {
                Vector2Int currentPos = targetPos;
                floor.OnEntityStepOn(this, turnGroup, ref currentPos, dir);
            }
        }

        GameManager.Instance.PlayCommandGroup(turnGroup); //执行命令，开始动画
    }

    #endregion
}