using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class LanguageControl : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    static LanguageControl Main;

    AsyncOperationHandle InitOperation;

    /// <summary>
    /// 
    /// <para>Key : Identifier.Code(zh-TW, en-US...etc)</para>
    /// </summary>
    static Dictionary<string, Locale> LanguageLocales;

    // Start is called before the first frame update
    void Start()
    {
        if (Main)
        {
            Destroy(gameObject);
        }
        else
        {
            Main = this;
            DontDestroyOnLoad(gameObject);

            InitOperation = LocalizationSettings.SelectedLocaleAsync;
            if (InitOperation.IsDone)
            {
                InitCompleted(InitOperation);
            }
            else
            {
                InitOperation.Completed += InitCompleted;
            }
        }
    }

    /// <summary>
    /// 語言初始化成功
    /// </summary>
    /// <param name=""></param>
    void InitCompleted(AsyncOperationHandle Obj)
    {
        Debug.Log("語言初始化成功");

        LanguageLocales = new Dictionary<string, Locale>();

        var Locales = LocalizationSettings.AvailableLocales.Locales;
        for (int a = 0; a < Locales.Count; a++)
        {
            //Debug.Log($"語言 {a} : {Locales[a].LocaleName} ： {Locales[a].Identifier.Code}");

            LanguageLocales.Add(Locales[a].Identifier.Code, Locales[a]);
        }
    }

    /// <summary>
    /// 選擇語言並切換場景
    /// </summary>
    /// <param name="LanguageIdentifierCode"></param>
    public void SetLanguageAndChangeScene(string LanguageIdentifierCode)
    {
        LocalizationSettings.Instance.SetSelectedLocale(LanguageLocales[LanguageIdentifierCode]);

        var LoadingStr = LocalizationSettings.StringDatabase.GetTableEntry(LocalicationFunctions.Public_TableName, LocalicationFunctions.Public_Loading);

        MessageBox_Standard.Main.ShowMessage(LoadingStr.Entry.GetLocalizedString());

        SceneManager.LoadSceneAsync(SceneManagerController.RiceCookerScene);
    }
}
