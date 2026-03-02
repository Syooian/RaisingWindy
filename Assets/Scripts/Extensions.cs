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
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_Indian").Entry.GetLocalizedString();
            case TropicalCycloneArea.NorthWestPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_NorthWestPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_SouthPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthEastPacific:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_SouthEastPacific").Entry.GetLocalizedString();
            case TropicalCycloneArea.NorthAtlantic:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_NorthAtlantic").Entry.GetLocalizedString();
            case TropicalCycloneArea.SouthAtlantic:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_SouthAtlantic").Entry.GetLocalizedString();
            case TropicalCycloneArea.Equator:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPhase1StringTableName, "TC_Equator").Entry.GetLocalizedString();
            default:
                return "";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Type"></param>
    /// <returns></returns>
    public static string ToLocalizedString(this TropicalCycloneType Type)
    {
        switch (Type)
        {
            case TropicalCycloneType.Typhoon:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPublicStringTableName, "TC_Typhoon").Entry.GetLocalizedString();
            case TropicalCycloneType.Hurricane:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPublicStringTableName, "TC_Hurricane").Entry.GetLocalizedString();
            case TropicalCycloneType.Cyclone:
                return LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.LocalizationPublicStringTableName, "TC_Cyclone").Entry.GetLocalizedString();
            default:
                return "";
        }
    }
}
