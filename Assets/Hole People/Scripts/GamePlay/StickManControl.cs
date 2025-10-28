using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Linq;

public class StickManControl : MonoBehaviour
{
    [SerializeField] private Renderer render;
    public Animator anim;
    private ColorType colorType;
    public Vector2Int currentCell;
    public bool isMoving = false;

    private Sequence moveSequence;
    public bool isWait;
    public bool isOutCell;

    private bool isCell;

    [SerializeField] private float moveSpeed = 6f;

    public void CallStart(StickManData data)
    {
        if (moveSequence != null && moveSequence.IsActive())
        {
            moveSequence.Kill();
        }

        isMoving = false;
        isCell = true;
        isWait = false;
        isOutCell = false;


        transform.localScale = Vector3.one;

        colorType = data.colorType;
        render.material = GameManager.Instance.listColor[(int)data.colorType];
        currentCell = LevelControl.Instance.GetNearestCell(transform.localPosition);
        SetStickManCell(currentCell, true);
    }

    private void OnMouseDown()
    {
        if (UIControl.Instance.userUFO)
        {
            GameConfig.Data.UFOCount--;
            UIControl.Instance.userUFO = false;
            LevelControl.Instance.UseUFO(this);
        }
    }

    public bool GetIsCell() => isCell;
    public ColorType GetColor() => colorType;

   

   

    public bool TryFindAndMove(Vector3 targetPos, DoorInControl doorin)
    {
        Vector2Int start = currentCell;
        Vector2Int doorCell = LevelControl.Instance.GetNearestCell(doorin.transform.localPosition);
        Vector2Int cellBeforeDoor = FindBestCellBeforeDoor(doorCell, start, doorin);

        if (cellBeforeDoor == Vector2Int.zero)
            return false;

        List<Vector2Int> path = FindPathBFS(start, cellBeforeDoor, doorin);
        if (path != null && path.Count > 0)
        {
            isCell = false;
            isOutCell = true;
            SetStickManCell(currentCell, false);
            MoveAlongPath(path, doorin);
            return true;
        }

        return false;
    }

    private Vector2Int FindBestCellBeforeDoor(Vector2Int doorCell, Vector2Int currentPos, DoorInControl doorin, int radius = 2)
    {
        List<Vector2Int> candidateCells = new List<Vector2Int>();

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                Vector2Int checkCell = doorCell + new Vector2Int(dx, dy);
                if (!IsInsideGrid(checkCell)) continue;

                int cellIndex = LevelControl.Instance.GridCell[checkCell.x, checkCell.y];
                if (cellIndex < 0 || cellIndex >= LevelControl.Instance.listCell.Count) continue;

                CellControl cell = LevelControl.Instance.listCell[cellIndex];
                if (cell == null) continue;

                // ✅ Cho phép chọn cellDoor nếu thuộc doorIn hiện tại
                if (cell.cellType == CellType.Door && !doorin.listDoorCellObjects.Contains(cell))
                    continue;

                if ((cell.cellType == CellType.Cell && cell.CanWalk) ||
                    (cell.cellType == CellType.Door && doorin.listDoorCellObjects.Contains(cell)))
                    candidateCells.Add(checkCell);
            }
        }

        if (candidateCells.Count == 0)
            return Vector2Int.zero;

        candidateCells.Sort((a, b) =>
            Vector2Int.Distance(a, currentPos).CompareTo(Vector2Int.Distance(b, currentPos))
        );

        return candidateCells[0];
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

                bool canWalk = (next == end) || (cell.cellType == CellType.Cell && cell.CanWalk);

                // ✅ Cho phép đi qua cellDoor nếu thuộc doorIn hiện tại
                if (cell.cellType == CellType.Door && doorin.listDoorCellObjects.Contains(cell))
                    canWalk = true;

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

    // MoveAlongPath() giữ nguyên, chỉ format gọn lại
    private void MoveAlongPath(List<Vector2Int> path, DoorInControl doorin)
    {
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

        // Di chuyển từng cell trên path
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

            // Chỉ update cell khi đến target
            int currentIndex = i;
            moveSequence.AppendCallback(() =>
            {
                currentCell = path[currentIndex];
            });

            currentPos = target;
        }

        // Tạo đoạn nhảy vào door
        Vector3 jumpStart = currentPos;
        Vector3 jumpEnd = doorPos - Vector3.up * 10f;
        Vector3 midPoint = (jumpStart + jumpEnd) / 2f + Vector3.up * Random.Range(8f, 10f);
        Vector3[] curvePath = new Vector3[] { jumpStart, midPoint, jumpEnd };

        Vector3 dirJump = (jumpEnd - jumpStart).normalized;
        Quaternion jumpRot = Quaternion.LookRotation(new Vector3(dirJump.x, 0, dirJump.z));

        moveSequence.Append(transform.DOPath(curvePath, 0.8f, PathType.CatmullRom).SetEase(Ease.OutQuad));
        moveSequence.Join(transform.DOLocalRotateQuaternion(jumpRot, 0.8f).SetEase(Ease.Linear));
        moveSequence.AppendCallback(() =>
        {
            currentCell = finalCell;
            isCell = false;
        });

        // Hiệu ứng scale door và ẩn stickman
        moveSequence.Append(doorin.transform.DOScale(Vector3.one * 1.1f, 0.25f).SetEase(Ease.OutBack));
        moveSequence.Append(transform.DOScale(Vector3.zero, 0.01f).SetEase(Ease.Linear));

        // Sequence start & complete
        moveSequence.OnStart(() => doorin.IncreaseLocalMoving());
        moveSequence.OnComplete(() =>
        {
            isMoving = false;
            doorin.DecreaseLocalMoving();
            doorin.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack);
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
