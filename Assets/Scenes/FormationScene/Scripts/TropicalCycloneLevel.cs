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
    public Range[] LevelRange;
}
