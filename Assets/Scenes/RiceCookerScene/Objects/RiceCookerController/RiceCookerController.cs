using FormationScene.BGSizing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    /// <summary>
    /// 前往聚攏畫面
    /// <para>測試時可取消勾選，這樣點下訊息框後不會前往聚攏畫面</para>
    /// </summary>
    [SerializeField, Header("前往聚攏畫面"), Tooltip("測試時可取消勾選，這樣點下訊息框後不會前往聚攏畫面")]
    bool ToGather = true;

    protected override void Awake()
    {
        base.Awake();

        AudioPlayer = GetComponent<AudioSource>();
        AudioPlayer.volume = MainControl.VoiceVolume;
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
    /// 倒數計時時間
    /// </summary>
    [SerializeField, Header("倒數計時時間")]
    float CountdownTime = 1;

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

        StartMainCountdown();
    }

    /// <summary>
    /// 啟動主要倒數計時，閒置太久沒操作的話會回到語言選單
    /// </summary>
    void StartMainCountdown()
    {
        TimeCounter.Main.StartCountdown(CountdownTime, () => SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene));//電鍋場景，等待口白撥放完後開始計時
    }

    /// <summary>
    /// 電鍋確認按鈕
    /// </summary>
    [SerializeField, Header("電鍋確認按鈕")]
    RectTransform RiceCookerConfirmButton;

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

        //播放電鍋語音
        PlayRiceCookerVoice(TropicalCycloneArea);

        UnityAction<bool> EndAction;

        var PositionDatas = RiceCookerMessageBoxTransformData.FirstOrDefault(D => D.TropicalCycloneArea == TropicalCycloneArea);
        var Data = PositionDatas.ScreenPosition.FirstOrDefault(D => D.Localization.ToLocalizedString() == Functions.GetCurrentLocalizationID());

        RiceCookerConfirmButton.gameObject.SetActive(false);

        TimeCounter.Main.StopCountdown();//點下電鍋後停止倒數計時

        //Co_WaitRiceCookerVoiceTimeCoroutine = StartCoroutine(IE_WaitRiceCookerVoiceTime());//點下電鍋後開始等待電鍋語音撥放完後再等待的協程

        switch (TropicalCycloneArea)
        {
            //赤道區, 東南太平洋, 南大西洋無法形成熱帶氣旋，關掉訊息框重新選擇電鍋
            case TropicalCycloneArea.Equator:
            case TropicalCycloneArea.SouthEastPacific:
            case TropicalCycloneArea.SouthAtlantic:
            case TropicalCycloneArea.NorthPacific:
                {
                    Debug.LogWarning($"{TropicalCycloneArea}無法形成熱帶氣旋");
                    EndAction = new UnityAction<bool>(Result =>
                    {
                        //Debug.Log("關閉提示框");

                        //StopCoroutine(Co_WaitRiceCookerVoiceTimeCoroutine);

                        //將電鍋語音淡出
                        RiceCookerVoiceFadeOut();

                        StartMainCountdown();
                    });

                    break;
                }
            default://形成熱帶氣旋，進入第二階段
                {
                    //將座標帶入給背景縮放控制器
                    var TCPosition = RiceCookerMessageBoxTransformData.FirstOrDefault(D => D.TropicalCycloneArea == TropicalCycloneArea).TropicalCyclonePosition;
                    if (TCPosition == Vector2.zero)//未指定熱帶氣旋生成位置，使用電鍋位置
                    {
                        BGSizingController.SetBGSizing(RiceCookerWorldPosition);
                    }
                    else//使用指定熱帶氣旋生成位置
                    {
                        BGSizingController.SetBGSizing(TCPosition);
                    }

                    //指定熱帶氣旋生成區域
                    MainControl.TropicalCycloneArea = TropicalCycloneArea;

                    //設定熱帶氣旋旋轉方向
                    CloudController.SetRotationDirection();

                    Debug.LogWarning($"{TropicalCycloneArea}形成熱帶氣旋");
                    EndAction = new UnityAction<bool>(Result =>
                    {
                        //Debug.Log("進入場景");

                        //StopCoroutine(Co_WaitRiceCookerVoiceTimeCoroutine);

                        if (Result)//按下確認按鈕才進入聚攏場景
                            ToGatherScene();

                        //將電鍋語音淡出
                        RiceCookerVoiceFadeOut();

                        StartMainCountdown();
                    });

                    #region 設定確認按鈕位置
                    RiceCookerConfirmButton.GetComponent<Image>().sprite = LocalizationFunctions.GetLocalizedSprite(LocalizationFunctions.Phase1_TableName_RiceCookerMessageBox, "RiceCookerConfirmButton");
                    RiceCookerConfirmButton.anchoredPosition = Data.ConfirmButtonPosition;
                    RiceCookerConfirmButton.gameObject.SetActive(true);
                    #endregion

                    break;
                }
        }

        MessageBox_Sprite.Main.ShowMessage(
            LocalizationFunctions.Phase1_TableName_RiceCookerMessageBox,
            Key,
            Data.ScreenPosition,
            EndAction: EndAction,
            EnableCloseAfterOpen: false);
    }

    #region 等待電鍋語音撥放完後進入聚攏畫面
    /// <summary>
    /// 等電鍋語音撥放完後再等待的秒數，時間到之後關閉訊息框
    /// </summary>
    [SerializeField, Header("等電鍋語音撥放完後再等待的秒數，時間到之後關閉訊息框")]
    float WaitRiceCookerVoiceTime = 20;
    /// <summary>
    /// 
    /// </summary>
    Coroutine Co_WaitRiceCookerVoiceTimeCoroutine;
    /// <summary>
    /// 等電鍋語音撥放完後再等待的秒數，時間到之後關閉訊息框
    /// </summary>
    /// <returns></returns>
    IEnumerator IE_WaitRiceCookerVoiceTime()
    {
        //等待電鍋語音撥放完
        yield return new WaitWhile(() => AudioPlayer.isPlaying);

        //等待指定秒數
        yield return new WaitForSeconds(WaitRiceCookerVoiceTime);

        //關閉訊息框
        MessageBox_Sprite.Main.CloseMessageBox(false);

        StartMainCountdown();
    }
    #endregion

    /// <summary>
    /// 前往聚攏場景
    /// </summary>
    void ToGatherScene()
    {
        if (ToGather)
        {
            ResetController();

            SceneManager.LoadSceneAsync(SceneManagerController.FormationScene);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [SerializeField, Header("電鍋訊息框位置資料")]
    RiceCookerMessageBoxTransformData[] RiceCookerMessageBoxTransformData;

    /// <summary>
    /// 播放電鍋語音
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    void PlayRiceCookerVoice(TropicalCycloneArea TropicalCycloneArea)
    {
        if (FadeoutCoroutine != null)
            StopCoroutine(FadeoutCoroutine);

        AudioPlayer.clip = LocalizationSettings.AssetDatabase.GetLocalizedAsset<AudioClip>(VoiceTable, GetVoiceKey(TropicalCycloneArea));
        AudioPlayer.volume = MainControl.VoiceVolume;
        AudioPlayer.Play();
    }

    #region 電鍋語音淡出
    /// <summary>
    /// 電鍋語音淡出
    /// </summary>
    public void RiceCookerVoiceFadeOut()
    {
        if (!AudioPlayer.isPlaying)
            return;

        FadeoutCoroutine = StartCoroutine(IE_RiceCookerVoiceFadeOut(1));
    }
    /// <summary>
    /// 
    /// </summary>
    Coroutine FadeoutCoroutine;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="FadeDuration">淡出所需的時間（秒）</param>
    /// <returns></returns>
    IEnumerator IE_RiceCookerVoiceFadeOut(float FadeDuration)
    {
        float StartVolume = AudioPlayer.volume;

        while (AudioPlayer.volume > 0)
        {
            AudioPlayer.volume -= StartVolume * Time.deltaTime / FadeDuration;
            yield return null;
        }

        AudioPlayer.Stop();
    }
    #endregion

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
    public override void ResetController()
    {
        StopAllCoroutines();
    }
}
