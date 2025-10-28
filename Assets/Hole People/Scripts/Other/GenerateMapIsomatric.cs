using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class GenerateMapIsomatric : MonoBehaviour
{
    [SerializeField] private Sprite sprMap;
    [SerializeField] private int Row, Col;
    [SerializeField] private Transform trfParent;

    [Button]
    private void GenerateMap()
    {
        for (int i = 0; i < Row; i++)
        {
            for (int j = 0; j < Col; j++)
            {
                if (Mathf.Abs(i) % 2 == 0)
                {
                    if (j == 0)
                    {
                        GameObject go = new GameObject(i + "-" + j);
                        go.transform.position = Module.ReturnVector3(0, 0.085f * i, 0.085f * i);
                        SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                        render.sprite = sprMap;
                        go.transform.SetParent(trfParent);
                        go.tag = "MapIsomatric";
                    }
                    else
                    {
                        GameObject go = new GameObject(i + "-" + j);
                        go.transform.position = Module.ReturnVector3(0.33f * j, 0.085f * i, 0.085f * i);
                        SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                        render.sprite = sprMap;
                        go.transform.SetParent(trfParent);
                        go.tag = "MapIsomatric";

                        GameObject go2 = new GameObject(i + "-" + j);
                        go2.transform.position = Module.ReturnVector3(-0.33f * j, 0.085f * i, 0.085f * i);
                        SpriteRenderer render2 = go2.AddComponent<SpriteRenderer>();
                        render2.sprite = sprMap;
                        go2.transform.SetParent(trfParent);
                        go2.tag = "MapIsomatric";
                    }
                }
                else
                {
                    GameObject go = new GameObject(i + "-" + j);
                    go.transform.position = Module.ReturnVector3(0.165f + 0.33f * j, 0.085f * i, 0.085f * i);
                    SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                    render.sprite = sprMap;
                    go.transform.SetParent(trfParent);
                    go.tag = "MapIsomatric";

                    GameObject go2 = new GameObject(i + "-" + j);
                    go2.transform.position = Module.ReturnVector3(-0.165f - 0.33f * j, 0.085f * i, 0.085f * i);
                    SpriteRenderer render2 = go2.AddComponent<SpriteRenderer>();
                    render2.sprite = sprMap;
                    go2.transform.SetParent(trfParent);
                    go2.tag = "MapIsomatric";
                }
            }

            if (i == 0) continue;

            for (int j = 0; j < Col; j++)
            {
                if (Mathf.Abs(i) % 2 == 0)
                {
                    if (j == 0)
                    {
                        GameObject go = new GameObject(i + "-" + j);
                        go.transform.position = Module.ReturnVector3(0, -0.085f * i, -0.085f * i);
                        SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                        render.sprite = sprMap;
                        go.transform.SetParent(trfParent);
                        go.tag = "MapIsomatric";
                    }
                    else
                    {
                        GameObject go = new GameObject(i + "-" + j);
                        go.transform.position = Module.ReturnVector3(0.33f * j, -0.085f * i, -0.085f * i);
                        SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                        render.sprite = sprMap;
                        go.transform.SetParent(trfParent);
                        go.tag = "MapIsomatric";

                        GameObject go2 = new GameObject(i + "-" + j);
                        go2.transform.position = Module.ReturnVector3(-0.33f * j, -0.085f * i, -0.085f * i);
                        SpriteRenderer render2 = go2.AddComponent<SpriteRenderer>();
                        render2.sprite = sprMap;
                        go2.transform.SetParent(trfParent);
                        go2.tag = "MapIsomatric";
                    }
                }
                else
                {
                    GameObject go = new GameObject(i + "-" + j);
                    go.transform.position = Module.ReturnVector3(0.165f + 0.33f * j, -0.085f * i, -0.085f * i);
                    SpriteRenderer render = go.AddComponent<SpriteRenderer>();
                    render.sprite = sprMap;
                    go.transform.SetParent(trfParent);
                    go.tag = "MapIsomatric";

                    GameObject go2 = new GameObject(i + "-" + j);
                    go2.transform.position = Module.ReturnVector3(-0.165f - 0.33f * j, -0.085f * i, -0.085f * i);
                    SpriteRenderer render2 = go2.AddComponent<SpriteRenderer>();
                    render2.sprite = sprMap;
                    go2.transform.SetParent(trfParent);
                    go2.tag = "MapIsomatric";
                }
            }
        }
    }
}
