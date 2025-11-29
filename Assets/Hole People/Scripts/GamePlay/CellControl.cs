using UnityEngine;
using DG.Tweening;

public class CellControl : MonoBehaviour
{
    public int i;
    public int j;
    public CellType cellType;
    public Vector2Int gridPos;
    public Renderer render;
    public bool CanWalk { get; set; }
    private Tween currentTween;
    private float originalY; 

    public void CallStart(CellData cellData)
    {
        render.material.color = new Color32(0x4B, 0x75, 0x8C, 0xFF);
        this.cellType = cellData.cellType;
        CanWalk = (cellType == CellType.Cell || cellType == CellType.Door);
        originalY = transform.localPosition.y; 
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

        currentTween = transform.DOLocalMoveY(originalY - 0.15f, 0.1f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                OnStickmanExit(); 
            });
    }

    public void OnStickmanExit()
    {

        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        
        currentTween = transform.DOLocalMoveY(originalY, 0.15f)
            .SetEase(Ease.OutBack);
    }

    public void ChangeColor()
    {
        render.material.color = new Color32(0x11, 0x25, 0x30, 0xFF);
    }
    
    public void ResetColor()
    {
        render.material.color = new Color32(0x4B, 0x75, 0x8C, 0xFF);
    }


}
