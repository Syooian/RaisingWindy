using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 跑序列圖
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[Obsolete("這個腳本已過時，請改用ImageRunner")]
public class SpritesRunner : MonoBehaviour
{
    /// <summary>
    /// 序列圖
    /// </summary>
    public Sprite[] Sprites;

    SpriteRenderer SR;

    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// 開始跑序列圖
    /// </summary>
    public void Run()
    {
        StartCoroutine(IE_RunSprites());
    }

    /// <summary>
    /// 圖切換的時間間隔
    /// </summary>
    [SerializeField, Header("圖切換的時間間隔")]
    float Interval = 0.5f;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator IE_RunSprites()
    {
        int ID = 0;

        yield return new WaitUntil(() => SR != null);

        while (true)
        {
            SR.sprite = Sprites[ID];

            yield return new WaitForSeconds(Interval);

            if (ID + 1 == Sprites.Length)
            {
                ID = 0;
            }
            else
            {
                ID++;
            }
        }
    }
}
