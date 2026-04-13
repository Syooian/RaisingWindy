using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class LanguageControl : MonoBehaviour
{
    AsyncOperationHandle InitOperation;

    /// <summary>
    /// 語言選擇按鈕
    /// </summary>
    [SerializeField]
    GameObject[] LanguageButtons;

    /// <summary>
    /// 
    /// <para>Key : Identifier.Code(zh-TW, en-US...etc)</para>
    /// </summary>
    static Dictionary<string, Locale> LanguageLocales;

    // Start is called before the first frame update
    void Start()
    {
        InitOperation = LocalizationSettings.SelectedLocaleAsync;
        if (InitOperation.IsDone)
        {
            InitCompleted(InitOperation);
        }
        else
        {
            InitOperation.Completed += InitCompleted;
        }

        for (int a = 0; a < LanguageButtons.Length; a++)
        {
            LanguageButtons[a].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                MainControl.Main.PlayButtonSound();
            });
        }

        TimeCounter.Main.ResetTimeCounter();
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

        // 釋放資源
        InitOperation.Release();
    }

    /// <summary>
    /// 選擇語言並切換場景
    /// </summary>
    /// <param name="LanguageIdentifierCode"></param>
    public async void SetLanguageAndChangeScene(string LanguageIdentifierCode)
    {
        LocalizationSettings.Instance.SetSelectedLocale(LanguageLocales[LanguageIdentifierCode]);

        MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Public_Sprites_TableName, LocalizationFunctions.Public_Loading);

        await System.Threading.Tasks.Task.Delay(500);

        SceneManager.LoadSceneAsync(SceneManagerController.RiceCookerScene);
    }
}
