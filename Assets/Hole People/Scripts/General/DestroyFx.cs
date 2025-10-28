using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyFx : MonoBehaviour
{
    [SerializeField] private float timer;
    public void CallStart()
    {
        Invoke("Destroy", timer);
    }

    private void Destroy()
    {
        gameObject.SetActive(false);
    }
}
