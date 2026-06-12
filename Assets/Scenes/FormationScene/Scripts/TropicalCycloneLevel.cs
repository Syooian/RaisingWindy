using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 熱帶氣旋等級
/// </summary>
[Serializable]
public struct TropicalCycloneLevel
{
    /// <summary>
    /// 熱帶氣旋類型
    /// </summary>
    [Header("熱帶氣旋類型")]
    public TropicalCycloneType TropicalCycloneType;
    /// <summary>
    /// 等級範圍
    /// </summary>
    [Header("等級範圍")]
    public LevelRange[] LevelRange;
}

/// <summary>
/// 
/// </summary>
[Serializable]
public struct LevelRange
{
    /// <summary>
    /// 等級範圍
    /// </summary>
    [Header("等級範圍")]
    public Range Range;
    /// <summary>
    /// 該範圍對應氣旋圖
    /// </summary>
    [Header("該範圍對應氣旋圖")]
    public Sprite Sprite;
    /// <summary>
    /// 此等級範圍所使用的結算特效等級
    /// </summary>
    [Header("此等級範圍所使用的結算特效等級")]
    public int ResultEffectLevel;
}