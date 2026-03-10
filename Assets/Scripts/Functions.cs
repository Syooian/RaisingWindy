using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public static class Functions
{
    /// <summary>
    /// 獲取當前語言的ID
    /// </summary>
    /// <returns></returns>
    public static string GetCurrentLocalizationID()
    {
        /*
         * zh-TW
         * en-US
         * 以此類推
         */

        var CurrentLocale = LocalizationSettings.SelectedLocale;
        if (CurrentLocale != null)
        {
            return CurrentLocale.Identifier.Code;
        }
        else
        {
            return "";
        }
    }

    /// <summary>
    /// 依據熱帶氣旋的生成區域取得熱帶氣旋的類型
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    /// <returns></returns>
    public static TropicalCycloneType GetTropicalCycloneType(TropicalCycloneArea TropicalCycloneArea)
    {
        switch (TropicalCycloneArea)
        {
            case TropicalCycloneArea.NorthIndian:
            case TropicalCycloneArea.SouthIndian:
            case TropicalCycloneArea.SouthPacific:
                return TropicalCycloneType.Cyclone;
            case TropicalCycloneArea.NorthWestPacific:
                return TropicalCycloneType.Typhoon;
            case TropicalCycloneArea.NorthAtlantic:
                return TropicalCycloneType.Hurricane;
            default:
                return TropicalCycloneType.None;
        }
    }
}
