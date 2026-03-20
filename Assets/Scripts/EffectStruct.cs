using System;
using UnityEngine;
using UnityEngine.U2D;

[Serializable]
public struct EffectStruct
{
    /// <summary>
    /// 回饋特效圖集
    /// </summary>
    [Header("回饋特效圖集")]
    public Sprite[] Sprites;
    /// <summary>
    /// 回饋音效
    /// </summary>
    [Header("回饋音效")]
    public AudioClip Audio;
}
