using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Linq;
using TMPro;

public class StickManControl : MonoBehaviour
{
    private StickManData resource;
   
    public Animator anim;
    public ColorType colorType;
    public StickManType stickManType;
    public Vector2Int currentCell;
    public bool isMoving = false;

    private Sequence moveSequence;
    public bool isWait;
    public bool isOutCell;
    public bool isPushDoorOut;
    public bool isSucking;
    public bool isUseUFO;
    public bool On;

    [SerializeField] private Renderer render;
    [SerializeField] private Material hidden;
    [SerializeField] private Material matBlack;
    [SerializeField] private Transform trfQuestion;
    [SerializeField] private ParticleSystem partSmoke;
    [SerializeField] private float moveSpeed = 6f;

    private bool isCell;
    private bool isHidden; 
    private bool isFrozen; 
    private bool isInTurnned;
    private int numBreak;
   


    public void CallStart(StickManData data)
    {
        resource = data;
        isInTurnned = data.isTurnned;
        numBreak = InItFrozen();
        On = false;
        isMoving = false;
        isCell = true;
        isWait = false;
        isOutCell = false;
        isPushDoorOut = false;
        isUseUFO = false;
        transform.localScale = Vector3.one;
        isSucking = false;
        colorType = data.colorType;
        stickManType = data.stickmanType;
        render.material = GameManager.Instance.listColor[(int)data.colorType];

        if (!isInTurnned)
        {
            currentCell = LevelControl.Instance.GetNearestCell(transform.localPosition);
            SetStickManCell(currentCell, true);
        }
        


        if (data.stickmanType == StickManType.Hidden)
        {
            render.sharedMaterial = hidden;
            isHidden = true;
            trfQuestion.gameObject.SetActive(true);
        }
        else
        {
            trfQuestion.gameObject.SetActive(false);
            isHidden = false;
        }
        

    }
    public int InItFrozen()
    {
        switch (resource.slotFrozen) {
            case SlotFrozen.Slot30: return 30;
            case SlotFrozen.Slot60: return 60;
            case SlotFrozen.Slot90: return 90;
        }
        return 30;
    }
    public void SetIsInTurnned(bool value)
    {
        isInTurnned = value;
    }

    public bool GetIsInTurnned()
    {
        return isInTurnned;
    }
    public void NumBreakFrozen(int amount)
    {
        numBreak -= amount;
       
    }


    private void OnMouseDown()
    {
        if (UIControl.Instance.userUFO)
        {
            if (!UIControl.Instance.tut && !UIControl.Instance.stateTut)
            {
                GameConfig.Data.UFOCount--;
                
            }
            UIControl.Instance.userUFO = false;
            UIControl.Instance.tut = false;
            
           
            LevelControl.Instance.ResetColorUFO();
           
            LevelControl.Instance.UseUFO(this);
            UIControl.Instance.OnShowUFO();

        }
    }

    public bool GetIsCell() => isCell;

    public int GetNumFrozen()
    {
        return numBreak;
    }
    public void SetStickManType(StickManType stickManType)
    {
        this.stickManType = stickManType;
    }
    public StickManType GetStickManType()
    {
        return this.stickManType;
    }
    public ColorType GetColor() => colorType;
    public bool IsHidden() => isHidden; 
    public bool IsFrozen() => isFrozen; 

    public void ChangeColor()
    {
        render.sharedMaterial = matBlack;
    }

    public void ResetColor()
    {
      
        render.material = GameManager.Instance.listColor[(int)colorType]; 
    }

    

    

    public bool TryFindAndMove(Vector3 targetPos, DoorInControl doorin)
    {
        
        if (isHidden) return false;
        if (isFrozen) return false;
        if(stickManType == StickManType.Frozen) return false;
       
        
        Vector2Int start = currentCell;
        
        Vector2Int doorCell = LevelControl.Instance.GetNearestCell(doorin.transform.localPosition);
        Vector2Int cellBeforeDoor = FindBestCellBeforeDoor(doorCell, start, doorin);

        if (cellBeforeDoor == Vector2Int.zero)
            return false;
        
        List<Vector2Int> path = FindPathBFS(start, cellBeforeDoor, doorin);
        if (path != null && path.Count > 0)
        {

            SetStickManCell(currentCell, false);
            On = true;
            isCell = false;
            isOutCell = true;
            
            MoveAlongPath(path, doorin);
           
            return true;
        }

        return false;
    }

    public void TryRevealIfPathClear()
    {
        

        Vector2Int[] directions = new Vector2Int[]
        {
        new Vector2Int(1, 0),   
        new Vector2Int(-1, 0),  
        new Vector2Int(0, 1),   
        new Vector2Int(0, -1)   
        };

        for(int i=0;i<directions.Length; i++)
        {
            Vector2Int checkCell = currentCell + directions[i];

            if (!IsInsideGrid(checkCell)) continue;

            if (!LevelControl.Instance.StickManOccupied[checkCell.x, checkCell.y])
            {
                trfQuestion.gameObject.SetActive(false);
                stickManType = StickManType.Normal;
                isHidden = false;
                ResetColor();
                break;
            }
        }

        /*foreach (var dir in directions)
        {
            Vector2Int checkCell = currentCell + dir;

            if (!IsInsideGrid(checkCell)) continue;

            if (!LevelControl.Instance.StickManOccupied[checkCell.x, checkCell.y])
            {
                trfQuestion.gameObject.SetActive(false);
                stickManType = StickManType.Normal;
                ResetMaterial();
                break;
            }
        }*/
    }


    private Vector2Int FindBestCellBeforeDoor(Vector2Int doorCell, Vector2Int currentPos, DoorInControl doorin, int radius = 2)
    {
        Vector2Int bestCell = Vector2Int.zero;
        float bestDist = float.MaxValue;

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                Vector2Int checkCell = doorCell + new Vector2Int(dx, dy);
                if (!IsInsideGrid(checkCell)) continue;

                int cellIndex = LevelControl.Instance.GridCell[checkCell.x, checkCell.y];
                if (cellIndex < 0 || cellIndex >= LevelControl.Instance.listCell.Count) continue;

                CellControl cell = LevelControl.Instance.listCell[cellIndex];
     

                if (cell.cellType == CellType.Door && !doorin.listDoorCellObjects.Contains(cell))
                    continue;

                if ((cell.cellType == CellType.Cell && cell.CanWalk) ||
                    (cell.cellType == CellType.Door && doorin.listDoorCellObjects.Contains(cell)))
                {
                    float dist = Vector2Int.Distance(checkCell, currentPos);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestCell = checkCell;
                    }
                }
            }
        }

        return bestCell;
    }


    private bool IsInsideGrid(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < LevelControl.Instance.height &&
               cell.y >= 0 && cell.y < LevelControl.Instance.width;
    }

    private List<Vector2Int> FindPathBFS(Vector2Int start, Vector2Int end, DoorInControl doorin)
    {
        int height = LevelControl.Instance.height;
        int width = LevelControl.Instance.width;
        int[,] gridCell = LevelControl.Instance.GridCell;
        List<CellControl> listCell = LevelControl.Instance.listCell;
        bool[,] stickManOccupied = LevelControl.Instance.StickManOccupied;

        if (!IsValidCell(start, height, width, gridCell, listCell))
            return null;
        if (!IsValidCell(end, height, width, gridCell, listCell))
            return null;

        int[,] dir = new int[,] { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        bool[,] visited = new bool[height, width];
        Dictionary<Vector2Int, Vector2Int> parent = new();

        Queue<Vector2Int> queue = new();
        queue.Enqueue(start);
        visited[start.x, start.y] = true;

        while (queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();

            if (cur == end)
            {
                List<Vector2Int> path = new();
                Vector2Int p = end;
                while (parent.ContainsKey(p))
                {
                    path.Add(p);
                    p = parent[p];
                }
                path.Reverse();
                return path;
            }

            for (int k = 0; k < 4; k++)
            {
                Vector2Int next = cur + new Vector2Int(dir[k, 0], dir[k, 1]);
                if (!IsInsideGrid(next)) continue;
                if (visited[next.x, next.y]) continue;

                int cellIndex = gridCell[next.x, next.y];
                if (cellIndex < 0 || cellIndex >= listCell.Count) continue;
                
                CellControl cell = listCell[cellIndex];
                if (cell == null) continue;

                bool canWalk = false;

                if (next == end)
                {
                    canWalk = true;
                }
               
                else if (cell.cellType == CellType.Cell && cell.CanWalk)
                {
                    canWalk = true;
                }
               
                else if (cell.cellType == CellType.StickMan)
                {
                    if (!stickManOccupied[next.x, next.y])
                    {
                     
                        canWalk = true;
                    }
                    else
                    {
                     
                        StickManControl otherStickman = GetStickmanAtCell(next);
                        if (otherStickman.GetColor() == this.colorType && otherStickman.stickManType == StickManType.Normal)
                        {
                            canWalk = true;
                        }
                    }
                }
             
                else if (cell.cellType == CellType.Door && doorin.listDoorCellObjects.Contains(cell))
                {
                    canWalk = true;
                }

                if (canWalk)
                {
                    visited[next.x, next.y] = true;
                    parent[next] = cur;
                    queue.Enqueue(next);
                }
            }
        }

        return null;
    }

 
    private StickManControl GetStickmanAtCell(Vector2Int cell)
    {
        
        var allStickmen = LevelControl.Instance.listStickMan;
        for(int i = 0;i< LevelControl.Instance.listStickMan.Count; i++)
        {
            if (LevelControl.Instance.listStickMan[i].currentCell == cell && LevelControl.Instance.listStickMan[i].GetIsCell())
            {
                return LevelControl.Instance.listStickMan[i];
            }
        }
        return null;
    }

    private bool IsValidCell(Vector2Int cell, int height, int width, int[,] gridCell, List<CellControl> listCell)
    {
        if (cell.x < 0 || cell.y < 0 || cell.x >= height || cell.y >= width)
            return false;

        int cellIndex = gridCell[cell.x, cell.y];
        if (cellIndex < 0 || cellIndex >= listCell.Count)
            return false;

        CellControl cellControl = listCell[cellIndex];
        return cellControl != null;
    }

    private void MoveAlongPath(List<Vector2Int> path, DoorInControl doorin)
    {
       
        if (LevelControl.Instance.isFrozen)
        {
            LevelControl.Instance.BreakFrozen();
        }

        if (LevelControl.Instance.isTurnned)
        {
            LevelControl.Instance.CheckPoolTurnned();
        }
        
        if (path == null || path.Count == 0) return;

        isOutCell = true;
        moveSequence?.Kill();
        isMoving = true;
        anim.SetTrigger("Run");
        moveSequence = DOTween.Sequence();

        Vector3 currentPos = transform.localPosition;
        Vector2Int finalCell = path[path.Count - 1];
        Vector3 finalPos = LevelControl.Instance.GetCellWorldPosition(finalCell);
        Vector3 doorPos = doorin.transform.localPosition;

        for (int i = 0; i < path.Count; i++)
        {
            Vector3 target = LevelControl.Instance.GetCellWorldPosition(path[i]);
            Vector3 dir = target - currentPos;
            dir.y = 0;
            float distance = Vector3.Distance(currentPos, target);
            float moveTime = distance / moveSpeed;
            Quaternion rot = dir != Vector3.zero ? Quaternion.LookRotation(dir) : transform.rotation;

            moveSequence.Append(transform.DOLocalMove(target, moveTime).SetEase(Ease.Linear));
            moveSequence.Join(transform.DOLocalRotateQuaternion(rot, moveTime).SetEase(Ease.Linear));

            int currentIndex = i;
            moveSequence.AppendCallback(() =>
            {
                Vector2Int prevCell = currentCell;
                currentCell = path[currentIndex];
                var cellList = LevelControl.Instance.listCell;
                int prevIndex = LevelControl.Instance.GridCell[prevCell.x, prevCell.y];
                int currIndex = LevelControl.Instance.GridCell[currentCell.x, currentCell.y];
                if (currIndex >= 0 && currIndex < cellList.Count)
                    cellList[currIndex].OnStickmanEnter();
            });
            currentPos = target;
        }
        
        Vector3 jumpStart = currentPos;
        Vector3 jumpEnd = doorPos - Vector3.up * Module.EasyRandom(5, 7);
        Vector3 midPoint = (jumpStart + jumpEnd) / 2f + Vector3.up * 18f;
        float jumpTime = 1.3f;
        Vector3 dirJump = (jumpEnd - jumpStart).normalized;
        Quaternion jumpRot = Quaternion.LookRotation(new Vector3(dirJump.x, 0, dirJump.z));

        moveSequence.AppendCallback(() =>
        {
            partSmoke.Play();
           
        });

        
        moveSequence.Append(
            DOVirtual.Float(0, 1, jumpTime, t =>
            {
                Vector3 a = Vector3.Lerp(jumpStart, midPoint, t);
                Vector3 b = Vector3.Lerp(midPoint, jumpEnd, t);
                transform.localPosition = Vector3.Lerp(a, b, t);
            })
            .SetEase(Ease.OutQuad)
        );

       


        moveSequence.Join(
         DOTween.Sequence()
             .Append(doorin.transform.DOScale(Vector3.one * 1.1f, 0.15f).SetEase(Ease.InBounce))
             .Append(doorin.transform.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutBounce))
     );
       
        moveSequence.Join(transform.DOLocalRotateQuaternion(jumpRot, 0.8f).SetEase(Ease.Linear));

        moveSequence.Append(transform.DOScale(Vector3.zero, 0.01f).SetEase(Ease.Linear));

        moveSequence.OnStart(() => doorin.IncreaseLocalMoving());
        moveSequence.OnComplete(() =>
        {

            LevelControl.Instance.CheckAllHiddenStickmen();
            isMoving = false;
            doorin.DecreaseLocalMoving();
            anim.SetTrigger("Jump");
        });
    }
    public void SetStickManCell(Vector2Int cell, bool hasStickMan)
    {
        if (cell.x < 0 || cell.y < 0 || cell.x >= LevelControl.Instance.height || cell.y >= LevelControl.Instance.width)
            return;

        LevelControl.Instance.StickManOccupied[cell.x, cell.y] = hasStickMan;

        int index = LevelControl.Instance.GridCell[cell.x, cell.y];
        if (index >= 0 && index < LevelControl.Instance.listCell.Count)
        {
            LevelControl.Instance.listCell[index].cellType = hasStickMan ? CellType.StickMan : CellType.Cell;
            LevelControl.Instance.listCell[index].CanWalk = !hasStickMan;
        }
    }
}