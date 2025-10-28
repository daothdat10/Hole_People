using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem vfx;

    public void ShowFX()
    {
        vfx.Stop();
        vfx.Play();
    }
}
