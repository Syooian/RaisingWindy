using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class RiceCookerController : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public static RiceCookerController Main;

    private void Awake()
    {
        Main = this;
    }

    private void Start()
    {
        PlayCaptionVoice();
    }

    /// <summary>
    /// 播放口白
    /// </summary>
    void PlayCaptionVoice()
    {
        var AS = GetComponent<AudioSource>();
        AS.clip = LocalizationSettings.AssetDatabase.GetLocalizedAsset<AudioClip>("Phase1_Voice", "Map_Caption_Voice");
        AS.Play();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="TropicalCycloneArea">熱帶氣旋生成區域</param>
    public void ShowMessage(TropicalCycloneArea TropicalCycloneArea)
    {
        var Key = "Map_RiceCooker_" + TropicalCycloneArea.ToString();

        var Message = GetLocalizedString(Key);

        var NoteMessage = GetLocalizedString(Key + "_Note");

        UnityAction<bool> EndAction;
        switch (TropicalCycloneArea)
        {
            //赤道區, 東南太平洋, 南大西洋無法形成熱帶氣旋，關掉訊息框重新選擇電鍋
            case TropicalCycloneArea.Equator:
            case TropicalCycloneArea.SouthEastPacific:
            case TropicalCycloneArea.SouthAtlantic:
                {
                    Debug.LogWarning($"{TropicalCycloneArea}無法形成熱帶氣旋");
                    EndAction = new UnityAction<bool>(Result =>
                    {

                    });
                    break;
                }
            default:
                {
                    //形成熱帶氣旋，進入第二階段
                    Debug.LogWarning($"{TropicalCycloneArea}形成熱帶氣旋");
                    EndAction = new UnityAction<bool>(Result =>
                    {

                    });
                    break;
                }
        }


        MessageBox_RiceCooker.Main.ShowMessage(Message, NoteMessage, EndAction);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Key"></param>
    /// <returns></returns>
    string GetLocalizedString(string Key)
    {
        var Result = LocalizationSettings.StringDatabase.GetTableEntry("Phase1", Key);

        if (Result.Entry != null)
            return Result.Entry.GetLocalizedString();
        else
            return "";
    }
}
