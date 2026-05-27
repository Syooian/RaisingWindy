using FormationScene.Formation;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 積雲聚攏控制器
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class CloudController : ControllerBase<CloudController>
{
    /*
     * 1. 偵測畫圈動作
        •	使用滑鼠或觸控輸入來偵測玩家在畫面上的畫圈動作。
        •	可以透過記錄滑鼠或觸控點的軌跡，判斷是否形成圓形。
        2. 計算雲物件的移動方向
        •	當偵測到畫圈動作後，計算每個雲物件到畫面中心的方向向量。
        •	使用插值（Lerp）或平滑移動的方式，讓雲物件逐漸移動到畫面中心。
        3. 實現雲物件的移動
        •	在每個雲物件的 Update 方法中，根據計算出的方向向量，逐步更新雲物件的位置，讓它們逐漸靠近中心點。
     * */

    /// <summary>
    /// 正在聚攏中
    /// </summary>
    [SerializeField, Header("正在聚攏中")]
    bool isGathering;
    /// <summary>
    /// 功能啟用中 (正在聚攏中)
    /// </summary>
    public bool IsAttracting { get; private set; } = false;

    /// <summary>
    /// 畫圓控制器
    /// </summary>
    [SerializeField, Header("畫圓控制器")]
    DrawCircleController DrawCircleController;

    /// <summary>
    /// 說明文字圖
    /// </summary>
    [SerializeField, Header("說明文字圖")]
    UnityEngine.UI.Image CaptionImage;

    /// <summary>
    /// 雲移動的速度
    /// </summary>
    [SerializeField]
    [Header("雲移動的速度")]
    float AttractionSpeed = 1.0f;

    /// <summary>
    /// 遊玩時數
    /// <para>秒</para>
    /// </summary>
    [Header("遊玩時數(秒)")]
    public int PlayingTime;
    /// <summary>
    /// 訊息框等待時間，時間到後前往育成畫面
    /// </summary>
    [SerializeField, Header("訊息框等待時間")]
    float MessageBoxWaittingTime = 5;

    AudioSource AudioSource;

    // Start is called before the first frame update
    void Start()
    {
        Ary_Clouds = new List<Cloud>();

        AudioSource = GetComponent<AudioSource>();
        AudioSource.volume = MainControl.VoiceVolume;

        ResetController();
    }

    /// <summary>
    /// 雲生成數量範圍
    /// </summary>
    [SerializeField, Header("雲生成數量")]
    Range CloudAmountRange;
    /// <summary>
    /// 雲初始距離圓心的距離範圍
    /// </summary>
    [SerializeField, Header("雲初始距離圓心的距離")]
    Range CloudToCenterRange;
    /// <summary>
    /// 雲生成大小的範圍
    /// </summary>
    [SerializeField, Header("雲生成大小的範圍")]
    Range CloudSizeRange;
    /// <summary>
    /// 雲照著中心旋轉的速度範圍
    /// </summary>
    [SerializeField, Header("雲照著中心旋轉的速度範圍")]
    Range CloudSpeedRange;
    /// <summary>
    /// 雲距離圓心的最小距離，任一雲的距離小於此距離後進入到下一階段
    /// <para>需小於<see cref="CloudRange.Min"/></para>
    /// </summary>
    [SerializeField, Header("雲距離圓心的最小距離，任一雲的距離小於此距離後進入到下一階段")]
    float CloudMinimumDistance = 0.5f;

    /// <summary>
    /// 聚攏成功的特效
    /// </summary>
    [SerializeField, Header("聚攏成功的特效")]
    EffectStruct GatherSuccessEffect;
    /// <summary>
    /// 聚攏失敗的特效
    /// </summary>
    [SerializeField, Header("聚攏失敗的特效")]
    EffectStruct GatherFailedEffect;

    /// <summary>
    /// 旋轉方向指示圖物件
    /// </summary>
    [SerializeField, Header("旋轉方向指示圖物件")]
    SpriteRenderer Circle;
    /// <summary>
    /// 顯示旋轉方向指示圖
    /// </summary>
    void ShowCircle()
    {
        //設定旋轉方向指示
        switch (MainControl.RotationDirection)
        {
            case RotationDirection.CounterClockwise://逆時針
                Circle.flipX = true;
                break;
            case RotationDirection.Clockwise://順時針
                Circle.flipX = false;
                break;
        }
        Circle.gameObject.SetActive(true);
    }

    /// <summary>
    /// 聚攏開始
    /// <para>需先呼叫<see cref="SetRotationDirection"/>以確認旋轉方向</para>
    /// </summary>
    public override void RunController()
    {
        if (DrawCircleController.RotationDirection == RotationDirection.None)
        {
            Debug.LogWarning("該海域無法形成熱帶氣旋或是尚未呼叫SetTropicalCycloneArea以確認旋轉方向");
            return;
        }

        CreateCloud();

        //我們最喜歡轉圈圈一起跳舞了！快畫圈圈把我們聚在一起，讓我們力量更強大！
        CaptionImage.sprite = LocalizationFunctions.GetLocalizedSprite(LocalizationFunctions.Phase2_Sprite_TableName, LocalizationFunctions.Phase2_Gather_Start_Caption);
        CaptionImage.gameObject.SetActive(true);

        //撥放開場語音
        StartCoroutine(IE_PlayStartVoice());

        IsAttracting = true;
    }

    /// <summary>
    /// 聚攏失敗
    /// </summary>
    /// <returns></returns>
    void GatherFailed()
    {
        IsAttracting = false;

        //時間結束前沒有成功把積雲聚攏，跳回語言選單畫面
        var Key = "";
        switch (MainControl.TropicalCycloneType)
        {
            case TropicalCycloneType.Typhoon:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Failed_Typhoon;
                break;
            case TropicalCycloneType.Hurricane:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Failed_Hurricane;
                break;
            case TropicalCycloneType.Cyclone:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Failed_Cyclone;
                break;
        }

        //可惜這次沒有生成氣旋寶寶
        //「雖然這裡的環境適合熱帶氣旋發展，但是熱帶氣旋的形成還有許多隨機因素，不是每次都會順利形成喔！」
        MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Phase2_Sprite_TableName, Key, EndAction: (Value) =>
        {
            TimeCounter.Main.StopCountdown();//聚攏失敗，玩家點下螢幕後跳回語言選單畫面，停止計時
            SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
        });

        CaptionImage.gameObject.SetActive(false);

        //撥放失敗語音
        AudioSource.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase2_AssetTableName_Voice, LocalizationFunctions.Phase2_Gather_Failed_Caption);
        AudioSource.Play();

        TimeCounter.Main.StartCountdown(MessageBoxWaittingTime, () => SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene));//聚攏失敗計時觸發
    }

    /// <summary>
    /// 播放開場口白
    /// </summary>
    /// <returns></returns>
    IEnumerator IE_PlayStartVoice()
    {
        AudioSource.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase2_AssetTableName_Voice, LocalizationFunctions.Phase2_Gather_Start_Caption);
        AudioSource.Play();

        //等口白播放結束後關閉說明文字和啟動聚攏
        yield return new WaitWhile(() => AudioSource.isPlaying);

        DrawCircleController.RunController();//聚攏開始

        ShowCircle();//顯示旋轉方向指示圖

        TimeCounter.Main.StartCountdown(PlayingTime, GatherFailed, true);//聚攏開始
        TimeCounterIcon.SetActive(true);

        CaptionImage.gameObject.SetActive(false);
    }

    /// <summary>
    /// 等待語音撥放結束後觸發事件
    /// </summary>
    /// <param name="Clip"></param>
    /// <param name="EndAction"></param>
    /// <returns></returns>
    IEnumerator IE_WaitVoice(AudioClip Clip, UnityAction EndAction)
    {
        AudioSource.clip = Clip;
        AudioSource.Play();

        yield return new WaitWhile(() => AudioSource.isPlaying);

        EndAction.Invoke();
    }

    /// <summary>
    /// 雲的預製物
    /// </summary>
    [SerializeField, Header("雲的預製物")]
    GameObject Prb_Cloud;
    /// <summary>
    /// 記錄雲的物件的陣列
    /// </summary>
    List<Cloud> Ary_Clouds;
    /// <summary>
    /// 生成雲物件
    /// </summary>
    void CreateCloud()
    {
        var CreateAmount = Random.Range(CloudAmountRange.Min, CloudAmountRange.Max + 1);

        for (int a = 0; a < CreateAmount; a++)
        {
            Cloud Cloud;

            if (Ary_Clouds.Count > a)
            {
                Cloud = Ary_Clouds[a];
            }
            else
            {
                Cloud = Instantiate(Prb_Cloud, Vector3.zero, Quaternion.identity, transform).GetComponent<Cloud>();
                Ary_Clouds.Add(Cloud);
            }

            //設定雲
            Cloud.SetCloud(transform.position, CloudToCenterRange, CloudSizeRange, CloudSpeedRange);

            //顯示雲的物件
            Cloud.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 設置熱帶氣旋的旋轉方向
    /// <para>呼叫前須先確任<see cref="MainControl.TropicalCycloneArea"/>的值是否設定正確</para>
    /// </summary>
    public static void SetRotationDirection()
    {
        switch (MainControl.TropicalCycloneArea)
        {
            //北半球
            case TropicalCycloneArea.NorthIndian:
            case TropicalCycloneArea.NorthWestPacific:
            case TropicalCycloneArea.NorthAtlantic:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}熱帶氣旋為逆時針方向");
                    DrawCircleController.SetRotationDirection(RotationDirection.CounterClockwise);
                    break;
                }
            //南半球
            case TropicalCycloneArea.SouthIndian:
            case TropicalCycloneArea.SouthPacific:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}熱帶氣旋為順時針方向");
                    DrawCircleController.SetRotationDirection(RotationDirection.Clockwise);
                    break;
                }
            case TropicalCycloneArea.Equator:
            case TropicalCycloneArea.SouthEastPacific:
            case TropicalCycloneArea.SouthAtlantic:
            case TropicalCycloneArea.NorthPacific:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}無法形成熱帶氣旋");
                    DrawCircleController.SetRotationDirection(RotationDirection.None);
                    break;
                }
        }
    }

    /// <summary>
    /// 畫圓的方向是否正確
    /// <para>紀錄畫園方向，以便在<see cref="DrawCircleController"/>的<see cref="DrawCircleController.IsCorrectDirection"/>發生改變時讓這裡改變提示框的圖</para>
    /// </summary>
    bool? IsCorrectDirection;

    /// <summary>
    /// 測試開關，是否允許進入到聚攏成功流程
    /// </summary>
    [SerializeField, Header("測試開關，是否允許進入到聚攏成功流程")]
    bool ToGatherSuccess = true;

    // Update is called once per frame
    void Update()
    {
        isGathering = IsAttracting;

        if (!IsAttracting)
            return;

        // 滑鼠放開時，關閉應援圖示並更新圈數
        if (DrawCircleController.EnableDrawCircle)
        {
            if (Input.GetMouseButtonUp(0))
            {
                if (CaptionImage.gameObject.activeSelf)
                {
                    CaptionImage.gameObject.SetActive(false);
                }
            }

            if (Input.GetMouseButton(0))
            {
                SetCaptionImageOnSupport();
            }
        }

        #region 任一積雲與中心的距離是否已小於最小距離
        if (ToGatherSuccess)
        {
            foreach (var Cloud in Ary_Clouds)
            {
                if (Vector2.Distance(Cloud.transform.position, transform.position) < CloudMinimumDistance)
                {
                    Debug.LogWarning("聚攏成功，進入下一階段");

                    GatherSuccess();
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// 小積雲移動等待圈數變化的時間
    /// <para>小積雲在往目標移動時，如果超過一定時間圈數未變化，則停止往目標移動</para>
    /// </summary>
    [SerializeField, Header("小積雲移動等待圈數變化的時間")]
    float cloudMoveWaitCircleCountChangeTime = 1;
    /// <summary>
    /// 小積雲移動等待圈數變化的時間
    /// </summary>
    public float CloudMoveWaitCircleCountChangeTime { get => cloudMoveWaitCircleCountChangeTime; }

    /// <summary>
    /// 設置聚攏時說明文字圖物件要顯示應元或是旋轉方向錯誤提示
    /// </summary>
    void SetCaptionImageOnSupport()
    {
        // 紀錄的旋轉方向與畫圓控制器內的旋轉方向相同，或是提示物件已在開啟狀態，不往下執行
        if (IsCorrectDirection == DrawCircleController.IsCorrectDirection && !CaptionImage.gameObject.activeSelf)
            return;
        // 畫圓圈數未到達顯示應援提示框的次數前，也不顯示提示框
        if (DrawCircleController.CircleCountOnDrawing < GatherSupportShowCount)
            return;

        IsCorrectDirection = DrawCircleController.IsCorrectDirection;

        if (!DrawCircleController.IsCorrectDirection)
        {
            //旋轉方向錯誤提示
            CaptionImage.sprite = LocalizationFunctions.GetLocalizedSprite(LocalizationFunctions.Phase2_Sprite_TableName, LocalizationFunctions.Phase2_Gather_Support_WrongDirection);
        }
        else
        {
            //應援提示
            CaptionImage.sprite = LocalizationFunctions.GetLocalizedSprite(LocalizationFunctions.Phase2_Sprite_TableName, LocalizationFunctions.Phase2_Gather_Support);
        }

        CaptionImage.transform.localPosition = GatherSupportPosition;
        CaptionImage.transform.localScale = Vector3.one * GatherSupportScale;
        CaptionImage.SetNativeSize();
        CaptionImage.gameObject.SetActive(true);
    }

    #region 應援提示框
    /// <summary>
    /// 應援提示框出現條件圈數
    /// <para>當畫圓圈數到達此值時，出現應援提示框</para>
    /// </summary>
    [SerializeField, Header("應援提示框出現條件圈數")]
    int GatherSupportShowCount = 3;
    /// <summary>
    /// 應援提示框出現位置
    /// </summary>
    [SerializeField, Header("應援提示框出現位置")]
    Vector2 GatherSupportPosition = new Vector2(435, -383);
    /// <summary>
    /// 應援提示框尺寸
    /// </summary>
    [SerializeField, Header("應援提示框尺寸")]
    float GatherSupportScale = 0.7f;
    #endregion

    /// <summary>
    /// 聚攏成功
    /// </summary>
    void GatherSuccess()
    {
        ResetController();

        var Key = "";
        switch (MainControl.TropicalCycloneType)
        {
            case TropicalCycloneType.Typhoon:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Success_Typhoon;
                break;
            case TropicalCycloneType.Hurricane:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Success_Hurricane;
                break;
            case TropicalCycloneType.Cyclone:
                Key = LocalizationFunctions.Phase2_Sprite_Gather_Success_Cyclone;
                break;
        }

        CaptionImage.gameObject.SetActive(false);

        TimeCounter.Main.StopCountdown();//聚攏成功，等待特效

        StartCoroutine(GatherSuccessWaitEffect(Key));
    }

    /// <summary>
    /// 前往育成畫面按鈕
    /// </summary>
    [SerializeField]
    Button ToFormationButton;

    /// <summary>
    /// 倒數時間文字的底圖
    /// </summary>
    [SerializeField, Header("倒數時間文字的底圖")]
    GameObject TimeCounterIcon;

    /// <summary>
    /// 熱帶氣旋寶寶出現到訊息框出現的等待時間
    /// </summary>
    [SerializeField, Header("熱帶氣旋寶寶出現到訊息框出現的等待時間")]
    float TropicalCycloneBabyToMessageBoxWaittingTime = 2;

    /// <summary>
    /// 訊息框文字物件
    /// </summary>
    [SerializeField, Header("訊息框文字物件")]
    TMPro.TextMeshProUGUI MessageBoxText;
    /// <summary>
    /// 聚攏成功等待特效
    /// </summary>
    /// <param name="Key"></param>
    /// <returns></returns>
    IEnumerator GatherSuccessWaitEffect(string Key)
    {
        EffectController.Main.SetEffect(GatherSuccessEffect);
        EffectController.Main.RunController();

        //關閉倒數計時顯示
        TimeCounter.Main.CloseTimeText();
        TimeCounterIcon.SetActive(false);

        //等待特效結束
        yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

        //出現熱帶氣旋
        FormationController.Main.ShowFirstTropicalCycloneBaby();

        //設置氣旋寶寶表情
        TropicalCycloneBaby.Main.SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.Speak01);

        yield return new WaitForSeconds(TropicalCycloneBabyToMessageBoxWaittingTime);

        MessageBox_Sprite.Main.ShowMessage(
              LocalizationFunctions.Phase2_Sprite_TableName,
              LocalizationFunctions.Phase2_Gather_Success,
              EndAction: (V) =>
              {
                  FormationScene.Formation.FormationController.Main.RunController();//玩家點下螢幕後跳至育成階段

                  //手動關閉訊息框文字物件
                  MessageBoxText.gameObject.SetActive(false);
              }, EnableCloseAfterOpen: false);

        //手動開啟訊息框文字物件
        MessageBoxText.text = LocalizationFunctions.GetLocalizedString(LocalizationFunctions.Phase2_TableName, Key);
        MessageBoxText.gameObject.SetActive(true);

        StartCoroutine(IE_WaitVoice(LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase2_AssetTableName_Voice, LocalizationFunctions.Phase2_Gather_Success),
        () =>
        {
            //語音撥放結束後要做的事情

            #region 使用倒數計時觸發
            //TimeCounter.Main.StartCountdown(MessageBoxWaittingTime, () => //聚攏成功，計時觸發至育成階段
            //{
            //    //Debug.Log("聚攏成功，計時觸發至育成階段");
            //    MessageBox_Sprite.Main.CloseMessageBox(false);
            //});

            //MessageBox_Sprite.Main.SetEnableClose();
            #endregion

            #region 使用按鈕觸發
            //清除該按鈕上的所有事件，並加上前往育成階段的新事件
            ToFormationButton.onClick.RemoveAllListeners();
            ToFormationButton.onClick.AddListener(() =>
            {
                MessageBox_Sprite.Main.CloseMessageBox(false);

                //跳至育成階段後關閉按鈕，避免玩家重複點擊
                ToFormationButton.gameObject.SetActive(false);
            });
            ToFormationButton.gameObject.SetActive(true);
            #endregion
        }));
    }

    /// <summary>
    /// 
    /// </summary>
    public override void ResetController()
    {
        ResetDot();
        ResetCloud();

        IsAttracting = false;

        DrawCircleController.ResetController();

        AudioSource.Stop();

        CaptionImage.gameObject.SetActive(false);

        Circle.gameObject.SetActive(false);

        ToFormationButton.gameObject.SetActive(false);

        StopAllCoroutines();
    }

    /// <summary>
    /// 重設觸碰點
    /// </summary>
    void ResetDot()
    {
        //CleanDotAction.Invoke();
    }

    /// <summary>
    /// 重設
    /// </summary>
    void ResetCloud()
    {
        for (int a = 0; a < Ary_Clouds.Count; a++)
        {
            Ary_Clouds[a].gameObject.SetActive(false);
        }
    }
}

