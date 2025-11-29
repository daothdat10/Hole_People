using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource sourceSound;
    [SerializeField] private AudioSource sourceMusic;

    [SerializeField] private List<AudioClip> sourceClipSounds;


   
    public void CallStart()
    {
    }

    public void PlayClickButton()
    {
        if (GameConfig.Data.VolumeSound)
        {
            sourceSound.PlayOneShot(sourceClipSounds[0]);
        }
    }

    public void PlayFx(int type = 0, float speed = 1)
    {
        if (GameConfig.Data.VolumeSound)
        {
            sourceSound.pitch = speed;
            sourceSound.PlayOneShot(sourceClipSounds[type]);
            sourceSound.pitch = 1;
        }
    }

    public void PlayOnCamera(int type = 0)
    {
        if (GameConfig.Data.VolumeSound)
        {
            AudioSource.PlayClipAtPoint(sourceClipSounds[type], Camera.main.transform.position);
        }
    }

    public void PlayVibration(float volume = 0.5f)
    {
        if (GameConfig.Data.VolumeVibration)
        {
            if (volume == 0.5f) Lofelt.NiceVibrations.HapticPatterns.PlayPreset(Lofelt.NiceVibrations.HapticPatterns.PresetType.MediumImpact);
            else
            {
                Lofelt.NiceVibrations.HapticPatterns.PlayPreset(Lofelt.NiceVibrations.HapticPatterns.PresetType.LightImpact);
            }
        }
    }
    public void PlayFx(AudioClip clip)
    {
        if (GameConfig.Data.VolumeSound && UIControl.Instance.gameObject.activeSelf)
        {
            sourceSound.PlayOneShot(clip);
        }
    }


}