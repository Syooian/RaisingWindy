using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public static class Functions
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static string GetLocalizationID()
    {
        //獲取當前語言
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
}
