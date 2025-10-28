using UnityEngine;
using DG.Tweening;

public class Tester : MonoBehaviour
{
    [SerializeField] private Transform[] paths;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.DOKill();
            transform.position = paths[2].position;
            MoveOnPath(() => { }, 1, paths[1].position, paths[0].position);
        }
    }

    public void MoveOnPath(System.Action done, float duration, params Vector3[] paths)
    {
        if (done == null) transform.DOPath(paths, duration).SetEase(Ease.Linear);
        else transform.DOPath(paths, duration).SetEase(Ease.Linear);
    }
}
