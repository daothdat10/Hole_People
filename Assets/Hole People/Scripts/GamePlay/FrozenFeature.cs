using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FrozenFeature : MonoBehaviour
{
    private FrozenData data;
    private int slotFrozen;
    private int maxSlotFrozen;
    [SerializeField] private TextMeshPro txtSlotNum;
    public Transform frozen1;
    public Transform frozen2;
    public Transform frozen3;
    [SerializeField] private ParticleSystem partIce;
    private bool hide1;
    private bool hide2;
    private bool hide3;

    public List<StickManControl> stickManFrozen = new List<StickManControl>();

    public int GetSlotFrozen()
    {
        return slotFrozen;
    }

    public void CallStart(FrozenData data)
    {
        LevelControl.Instance.isFrozen = true;
        stickManFrozen.Clear();
        this.data = data;
        hide1 = false;
        hide2 = false;
        hide3 = false;
        partIce.gameObject.SetActive(true);
        slotFrozen = Init();
        maxSlotFrozen = slotFrozen; 
        txtSlotNum.text = slotFrozen.ToString();
        txtSlotNum.gameObject.SetActive(true);
        frozen1.gameObject.SetActive(true);
        frozen2.gameObject.SetActive(true);
        frozen3.gameObject.SetActive(true);
        AddStickManFrozen();
    }

    public void OnHide()
    {
        gameObject.SetActive(false);
    }

    public int Init()
    {
        switch (data.slotFrozen)
        {
            case SlotFrozen.Slot30: return 30;
            case SlotFrozen.Slot60: return 60;
            case SlotFrozen.Slot90: return 90;
        }
        return 30;
    }

    public void ReduceSlot()
    {
        slotFrozen -= 1;
        partIce.Play();
        
        slotFrozen = Mathf.Max(slotFrozen, 0);
        txtSlotNum.text = slotFrozen.ToString();
        for (int i = 0; i < stickManFrozen.Count; i++)
        {
            stickManFrozen[i].NumBreakFrozen(1);

        }
        CheckDrop();
        
    }

    private void CheckDrop()
    {
        int break1 = maxSlotFrozen / 3;
        
        if (!hide1 && slotFrozen <= maxSlotFrozen - break1)
        {
            hide1 = true;
            frozen1.gameObject.SetActive(false);
        }

        if (!hide2 && slotFrozen <= maxSlotFrozen - break1 * 2)
        {
            hide2 = true;
            frozen2.gameObject.SetActive(false);
        }

        if (!hide3 && slotFrozen <= 0)
        {
            hide3 = true;
            txtSlotNum.gameObject.SetActive(false);
            frozen3.gameObject.SetActive(false);

            StartCoroutine(IEStickNorMal());  
            partIce.gameObject.SetActive(false);
        }
        
    }

    private IEnumerator IEStickNorMal()
    {
        yield return null;
        for (int i = 0; i < stickManFrozen.Count; i++)
        {
            if (stickManFrozen[i].GetNumFrozen() <= 0)
            {
                stickManFrozen[i].stickManType = StickManType.Normal;
            }
        }
    }

    public void AddStickManFrozen()
    {
        float startX = transform.position.x - 0.5f;
        float startZ = transform.position.z + 0.5f;

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Vector3 start = new Vector3(startX + j, 0, startZ - i);
                Vector2Int cell = LevelControl.Instance.GetNearestCell(start);

                for (int k = 0; k < LevelControl.Instance.listStickMan.Count; k++)
                {
                    var stick = LevelControl.Instance.listStickMan[k];
                    if (stick.currentCell == cell && stick.stickManType == StickManType.Frozen)
                    {
                        stickManFrozen.Add(stick);
                       
                    }
                }
            }
        }
    }

}
