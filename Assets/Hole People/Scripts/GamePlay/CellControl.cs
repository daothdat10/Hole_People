using UnityEngine;
using DG.Tweening;

public class CellControl : MonoBehaviour
{
    public int i;
    public int j;
    public CellType cellType;
    public Vector2Int gridPos;
    public bool CanWalk { get; set; }

    private Tween currentTween;
    private float originalY; // ✅ Lưu vị trí gốc theo trục Y

    public void CallStart(CellData cellData)
    {
        this.cellType = cellData.cellType;
        CanWalk = (cellType == CellType.Cell || cellType == CellType.Door);
        originalY = transform.localPosition.y; // ✅ Ghi nhớ vị trí ban đầu
    }

    public void Init(int _i, int _j)
    {
        i = _i;
        j = _j;
        gridPos = new Vector2Int(_i, _j);
    }


    public void OnStickmanEnter()
    {
      

        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        // ✅ Dựa trên vị trí gốc, không lấy localPosition hiện tại
        currentTween = transform.DOLocalMoveY(originalY - 0.1f, 0.1f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                OnStickmanExit(); // tự bật lại
            });
    }

    public void OnStickmanExit()
    {

        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        // ✅ Trả về đúng vị trí gốc
        currentTween = transform.DOLocalMoveY(originalY, 0.15f)
            .SetEase(Ease.OutBack);
    }
}
