using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventTrigger : MonoBehaviour
{
    [SerializeField] private UnityEngine.Events.UnityEvent Events;
    public void ActiveFalse()
    {
        gameObject.SetActive(false);
    }

    public void ActionEvent()
    {
        Events?.Invoke();
    }

    public AudioClip clip;
    public void PlayFx()
    {
        SoundManager.Instance.PlayFx(clip);
    }

    public void SetClip(AudioClip clip) { this.clip = clip; }
}
