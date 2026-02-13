using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public static class Extensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="LocalizationID"></param>
    /// <returns></returns>
    public static string ToLocalizedString(this LocalizationID LocalizationID)
    {
        /*
         * zh_TW -> zh-TW
         * en_US -> en-US
         * 以此類推
         */

        return LocalizationID.ToString().Replace("_", "-");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Area"></param>
    /// <returns></returns>
    public static string ToLocalizedString(this TropicalCycloneArea Area)
    {
        switch (Area)
        {
            case TropicalCycloneArea.NorthIndian:
            case TropicalCycloneArea.SouthIndian:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_Indian").Entry.GetLocalizedString();
            case TropicalCycloneArea.NorthWestPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_NorthWestPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_SouthPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthEastPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_SouthEastPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.NorthAtlantic:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_NorthAtlantic").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthAtlantic:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_SouthAtlantic").Entry.GetLocalizedString();
            case TropicalCycloneArea.Equator:
                return LocalizationSettings.StringDatabase.GetTableEntry("Phase1", "TC_Equator").Entry.GetLocalizedString();
            default:
                return "";
        }
    }
}
