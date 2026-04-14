using FormationScene.Formation;
using System;
using UnityEngine;

/// <summary>
/// 熱帶氣旋種類名稱
/// </summary>
public enum TropicalCycloneType
{
    /// <summary>
    /// 非熱帶氣旋
    /// </summary>
    None = -1,
    /// <summary>
    /// 颱風
    /// </summary>
    Typhoon,
    /// <summary>
    /// 颶風
    /// </summary>
    Hurricane,
    /// <summary>
    /// 氣旋
    /// </summary>
    Cyclone
}

/// <summary>
/// 熱帶氣旋生成區域名稱
/// </summary>
public enum TropicalCycloneArea
{
    /// <summary>
    /// 北太平洋
    /// </summary>
    NorthPacific = 8,
    /// <summary>
    /// 西北太平洋
    /// </summary>
    NorthWestPacific = 0,
    /// <summary>
    /// 南太平洋
    /// </summary>
    SouthPacific = 1,
    /// <summary>
    /// 東南太平洋
    /// </summary>
    SouthEastPacific = 2,
    /// <summary>
    /// 南印度洋
    /// </summary>
    SouthIndian = 3,
    /// <summary>
    /// 北印度洋
    /// </summary>
    NorthIndian = 4,
    /// <summary>
    /// 北大西洋
    /// </summary>
    NorthAtlantic = 5,
    /// <summary>
    /// 南大西洋
    /// </summary>
    SouthAtlantic = 6,
    /// <summary>
    /// 赤道區
    /// </summary>
    Equator = 7
}

#region
/// <summary>
/// 旋轉方向
/// </summary>
public enum RotationDirection
{
    /// <summary>
    /// 逆時針
    /// </summary>
    CounterClockwise = -1,
    /// <summary>
    /// 無
    /// </summary>
    None,
    /// <summary>
    /// 順時針
    /// </summary>
    Clockwise = 1
}
/// <summary>
/// 
/// </summary>
public static class RotationDirectionExtensions
{
    /// <summary>
    /// 旋轉方向名稱
    /// </summary>
    /// <param name="Direction"></param>
    /// <returns></returns>
    public static string ToRotationDirectionString(this RotationDirection Direction)
    {
        return Direction switch
        {
            RotationDirection.CounterClockwise => "逆時針",
            RotationDirection.None => "無",
            RotationDirection.Clockwise => "順時針",
            _ => "未知"
        };
    }
}
#endregion

/// <summary>
/// 需求
/// </summary>
public enum Requirement
{
    /// <summary>
    /// 飢餓
    /// </summary>
    Hungry,
    /// <summary>
    /// 洗澡
    /// </summary>
    Bath,
    /// <summary>
    /// 陪玩
    /// </summary>
    PlayWith,
    /// <summary>
    /// 垂直風切怪
    /// </summary>
    VerticalWindShear
}

/// <summary>
/// 需求操作結果
/// </summary>
public enum RequirementResult
{
    /// <summary>
    /// 無操作
    /// </summary>
    Unplayed = -2,
    /// <summary>
    /// 負回饋
    /// </summary>
    Negative = FormationController.RequirementResultNegative,
    /// <summary>
    /// 普通
    /// </summary>
    Neutral = FormationController.RequirementResultNeutral,
    /// <summary>
    /// 正回饋
    /// </summary>
    Positive = FormationController.RequirementResultPositive
}

public enum RequirementResultWaitting
{
    /// <summary>
    /// 沒有在等待結果
    /// </summary>
    None,
    /// <summary>
    /// 等待結果中
    /// </summary>
    Waitting,
    /// <summary>
    /// GameOver
    /// </summary>
    VerticalWindShearFailEnd
}

public enum LocalizationID
{
    /// <summary>
    /// 中文(繁體)
    /// </summary>
    zh_TW = 0,
    /// <summary>
    /// 英文(美國)
    /// </summary>
    en_US = 1
}

/// <summary>
/// 電鍋訊息框位置資料
/// </summary>
[Serializable]
public struct RiceCookerMessageBoxTransformData
{
    public TropicalCycloneArea TropicalCycloneArea;
    public RiceCookerMessageBoxTransformDataLocalizationScreenPosition[] ScreenPosition;
    /// <summary>
    /// 在大地圖Zoom In時的座標，當此變數設為0, 0時會直接使用電鍋的世界座標
    /// <para>世界座標</para>
    /// </summary>
    public Vector2 TropicalCyclonePosition;
}
/// <summary>
/// 
/// </summary>
[Serializable]
public struct RiceCookerMessageBoxTransformDataLocalizationScreenPosition
{
    public LocalizationID Localization;
    public Vector2 ScreenPosition;
    /// <summary>
    /// 確認按鈕位置(LocalPosition)
    /// </summary>
    public Vector2 ConfirmButtonPosition;
}


namespace FormationScene.Formation
{
    /// <summary>
    /// 
    /// </summary>
    public enum ParticleMoveMode
    {
        /// <summary>
        /// 往外圍移動
        /// </summary>
        ToOutside = 1,
        /// <summary>
        /// 被拖曳中
        /// </summary>
        Dragging,
        /// <summary>
        /// 往圓心
        /// </summary>
        ToCenter = -1
    }
}