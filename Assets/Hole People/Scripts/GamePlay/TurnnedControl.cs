using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurnnedControl : MonoBehaviour
{
    public List<StickManControl> listStickMan = new List<StickManControl>();
    private TurnnedData data;
    [SerializeField] private List<Transform> points;
    [SerializeField] private TextMeshPro txtSlot;
    [SerializeField] private int slotTxt;

    public void ChangeColor()
    {
        for(int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].ChangeColor();
        }
    }
    public void ResetColor()
    {
        for(int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].ResetColor();
        }
    }


    public void CallStart(TurnnedData turnedData)
    {
        data = turnedData;

        LevelControl.Instance.isTurnned = true;
        for (int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].gameObject.SetActive(false);
        }
        listStickMan.Clear();

        for (int i = 0; i < data.listStickTurnned.Count; i++)
        {
            StickManControl stick = PoolingGame.Instance.SpawnStickMan(transform);
            stick.transform.localPosition = Module.ReturnVector3(
                data.listStickTurnned[i].posX,
                data.listStickTurnned[i].posY,
                data.listStickTurnned[i].posZ
            );
            stick.transform.localRotation = Quaternion.Euler(
                data.listStickTurnned[i].rotX,
                data.listStickTurnned[i].rotY,
                data.listStickTurnned[i].rotZ
            );
            stick.CallStart(data.listStickTurnned[i]);
       
            listStickMan.Add(stick);
        }
        slotTxt = listStickMan.Count;
        if(transform.localEulerAngles.y == 0)
        {
            txtSlot.transform.localRotation = Quaternion.Euler(90, 0, 0);
        }else if(transform.localEulerAngles.y == 90)
        {
            txtSlot.transform.localRotation = Quaternion.Euler(90, 0, 90);
        }else if(transform.localEulerAngles.y == -90 || transform.localEulerAngles.y == 270)
        {
            txtSlot.transform.localRotation = Quaternion.Euler(90, 0, -90);
        }else if(transform.localEulerAngles.y == 180)
        {
            txtSlot.transform.localRotation = Quaternion.Euler(90, 0, 180);
        }
        txtSlot.text = string.Concat(slotTxt);
        MarkNearbyCellsAsWall();
    }


    public void OnHide()
    {
        for (int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].gameObject.SetActive(false);
        }
        listStickMan.Clear();
        gameObject.SetActive(false);
    }
    private bool isSpawning = false;

    public void CheckSpawnStickMan()
    {
        StartCoroutine(IECheckSpawnStickMan());
        
    }
    public void MarkNearbyCellsAsWall()
    {

        Vector3[] offsets = new Vector3[]
        {
        new Vector3(-0.5f, 0, -0.5f),
        new Vector3(-0.5f, 0,  0.5f),
        new Vector3( 0.5f, 0, -0.5f),
        new Vector3( 0.5f, 0,  0.5f),
        };

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector3 worldPos = transform.position + transform.rotation * offsets[i];

            Vector2Int cell = LevelControl.Instance.GetNearestCell(worldPos);

            int cellId = LevelControl.Instance.GridCell[cell.x, cell.y];

            CellControl cellControl = LevelControl.Instance.listCell[cellId];

            cellControl.cellType = CellType.Wall;

        }
    }




    public IEnumerator IECheckSpawnStickMan()
    {
        int stickmanIndex = 0;
        HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
        List<StickManControl> removeStick = new List<StickManControl>();
        isSpawning = true;

        for (int i = 0; i < points.Count && stickmanIndex < listStickMan.Count; i++)
        {
            Vector2Int cell = LevelControl.Instance.GetNearestCell(points[i].position);

            StickManControl currentStickMan = listStickMan[stickmanIndex];

            if (LevelControl.Instance.IsCellFree(cell) && !occupiedCells.Contains(cell))
            {
                occupiedCells.Add(cell);

                if (!LevelControl.Instance.listStickMan.Contains(currentStickMan))
                {
                    currentStickMan.currentCell = cell;
                    currentStickMan.SetStickManCell(cell, false);
                    LevelControl.Instance.listStickMan.Add(currentStickMan);
                    currentStickMan.transform.SetParent(LevelControl.Instance.trfStickMan);
                    slotTxt--;
                    txtSlot.text = string.Concat(slotTxt);
                    currentStickMan.transform.DOMove(points[i].position, 0.25f)
                        .SetEase(Ease.OutQuad)
                        .OnComplete(() =>
                        {
                            currentStickMan.SetIsInTurnned(false);
                            currentStickMan.SetStickManCell(cell, true);
                        });

                    removeStick.Add(currentStickMan);
                }
               // stickmanIndex++;
            }

            stickmanIndex++;
            yield return null;
        }


        foreach (var stick in removeStick)
        {
            listStickMan.Remove(stick);
        }

        removeStick.Clear();
        isSpawning = false;
    }


}
