using FormationScene.BGSizing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class RiceCookerController : ControllerBase<RiceCookerController>
{
    /// <summary>
    /// 允許電鍋點擊
    /// </summary>
    public static bool EnableRiceCookerClick;

    /// <summary>
    /// 
    /// </summary>
    AudioSource AudioPlayer;
    /// <summary>
    /// 點擊電鍋時的音效撥放器
    /// </summary>
    [SerializeField, Header("點擊電鍋時的音效撥放器")]
    AudioSource ClickRiceCookerSoundPlayer;

    /// <summary>
    /// 
    /// </summary>
    const string VoiceTable = "Phase1_Voice";

    protected override void Awake()
    {
        base.Awake();

        AudioPlayer = GetComponent<AudioSource>();
    }

    private void Start()
    {
        EnableRiceCookerClick = false;

        StartCoroutine(IE_PlayCaptionVoice());
    }

    /// <summary>
    /// 
    /// </summary>
    public override void RunController()
    {

    }

    /// <summary>
    /// 播放口白
    /// </summary>
    IEnumerator IE_PlayCaptionVoice()
    {
        AudioPlayer.clip = LocalizationSettings.AssetDatabase.GetLocalizedAsset<AudioClip>(VoiceTable, "Map_Caption");
        AudioPlayer.Play();

        //等待口白播完
        yield return new WaitWhile(() => AudioPlayer.isPlaying);

        EnableRiceCookerClick = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="TropicalCycloneArea">熱帶氣旋生成區域</param>
    /// <param name="RiceCookerWorldPosition">電鍋的世界座標</param>
    public void ShowMessage(TropicalCycloneArea TropicalCycloneArea, Vector2 RiceCookerWorldPosition)
    {
        var Key = GetVoiceKey(TropicalCycloneArea);

        //撥放一次點擊電鍋時的音效
        ClickRiceCookerSoundPlayer.Play();

        SetMessageBoxPosition(TropicalCycloneArea);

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
                        //Debug.Log("關閉提示框");
                    });
                    break;
                }
            default://形成熱帶氣旋，進入第二階段
                {
                    //預先載入場景
                    AsyncOperation LoadSceneOperation = SceneManager.LoadSceneAsync(SceneManagerController.FormationScene);
                    LoadSceneOperation.allowSceneActivation = false;

                    //將該電鍋座標帶入給背景縮放控制器
                    BGSizingController.SetBGSizing(RiceCookerWorldPosition);

                    //指定熱帶氣旋生成區域
                    MainControl.TropicalCycloneArea = TropicalCycloneArea;

                    //設定熱帶氣旋旋轉方向
                    CloudController.SetRotationDirection();

                    Debug.LogWarning($"{TropicalCycloneArea}形成熱帶氣旋");
                    EndAction = new UnityAction<bool>(Result =>
                    {
                        //Debug.Log("進入場景");
                        LoadSceneOperation.allowSceneActivation = true;
                    });
                    break;
                }
        }

        MessageBox_RiceCooker.Main.ShowMessage(Key, EndAction);

        //播放電鍋語音
        PlayRiceCookerVoice(TropicalCycloneArea);
    }

    /// <summary>
    /// 
    /// </summary>
    [SerializeField, Header("電鍋訊息框位置資料")]
    RiceCookerMessageBoxTransformData[] RiceCookerMessageBoxTransformData;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    void SetMessageBoxPosition(TropicalCycloneArea TropicalCycloneArea)
    {
        var Data = RiceCookerMessageBoxTransformData.FirstOrDefault(D => D.TropicalCycloneArea == TropicalCycloneArea);

        //依照有無設定翻轉來決定訊息框的Pivot
        MessageBox_RiceCooker.Main.SetMessageBox(Data);
    }

    /// <summary>
    /// 播放電鍋語音
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    void PlayRiceCookerVoice(TropicalCycloneArea TropicalCycloneArea)
    {
        AudioPlayer.clip = LocalizationSettings.AssetDatabase.GetLocalizedAsset<AudioClip>(VoiceTable, GetVoiceKey(TropicalCycloneArea));
        AudioPlayer.Play();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    /// <returns></returns>
    string GetVoiceKey(TropicalCycloneArea TropicalCycloneArea)
    {
        return "Map_RiceCooker_" + TropicalCycloneArea.ToString();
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

    /// <summary>
    /// 
    /// </summary>
    public override void ResetController()
    {

    }
}
