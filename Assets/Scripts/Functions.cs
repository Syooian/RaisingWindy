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
}
