using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalicationFunctions : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Table"></param>
    /// <param name="Key"></param>
    /// <returns></returns>
    public static string GetLocalizedString(string Table, string Key)
    {
        var Result = LocalizationSettings.StringDatabase.GetTableEntry(Table, Key);

        if (Result.Entry != null)
            return Result.Entry.GetLocalizedString();
        else
            return "";
    }
}
