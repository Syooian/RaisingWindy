using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace FormationScene.Formation
{
    /// <summary>
    /// 負責熱帶氣旋的培育
    /// </summary>
    public class FormationController : ControllerBase<FormationController>
    {
        /// <summary>
        /// 動作正回饋
        /// </summary>
        public const int RequirementResultPositive = 1;
        /// <summary>
        /// 動作無回饋
        /// </summary>
        public const int RequirementResultNeutral = 0;
        /// <summary>
        /// 動作負回饋
        /// </summary>
        public const int RequirementResultNegative = -1;
        /// <summary>
        /// 隨機取得一次回饋值
        /// </summary>
        /// <param name="IncludeNeutral">包含無回饋值(0)</param>
        /// <returns></returns>
        public static int GetRequirementResult(bool IncludeNeutral = false)
        {
            //如果IncludeNeutral為True，則回饋值有三種可能，分別是正回饋(1)、無回饋(0)和負回饋(-1)

            int[] Result = new int[] { RequirementResultPositive, RequirementResultNeutral, RequirementResultNegative };

            int RandomIndex = IncludeNeutral ? Random.Range(0, Result.Length) : (Random.Range(0, 2) * 2);

            /* 
             * (Random.Range(0, 2) * 2)
             * 將隨機生成的值乘以 2。
             * 如果 Random.Range(0, 2) 的結果是 0，則 0 * 2 = 0。
             * 如果 Random.Range(0, 2) 的結果是 1，則 1 * 2 = 2。
             */

            return Result[RandomIndex];
        }

        /// <summary>
        /// 需求次數
        /// <para>決定會出現多少次的需求</para>
        /// </summary>
        [SerializeField, Header("需求次數"), Tooltip("決定會出現多少次的需求"), System.Obsolete]
        int RequireAmount = 5;

        #region 時間控制
        /// <summary>
        /// 每個需求之間的等待時間(秒)
        /// </summary>
        [SerializeField, Header("每個需求之間的等待時間(秒)"), Min(0)]
        float TimeBetweenRequire = 5;
        /// <summary>
        /// 需求開始和結束時，等訊息框出現，語音撥放完後的等待秒數，時間到後自動關閉訊息框或執行結束後的動作
        /// </summary>
        [Header("需求開始和結束時，等訊息框出現，語音撥放完後的等待秒數，時間到後自動關閉訊息框")]
        public float RequirementMessageBoxWaittingTime = 2;
        /// <summary>
        /// 每個需求的等待時間，超過後直接跳負回饋
        /// </summary>
        [Header("每個需求的等待時間，超過後直接跳負回饋")]
        public float RequirementWaittingTime = 10;
        #endregion

        /// <summary>
        /// 需求滿足度累積
        /// </summary>
        RequirementStruct RequirementCount;

        /// <summary>
        /// BGM撥放器
        /// </summary>
        [SerializeField, Header("BGM撥放器")]
        AudioSource BGMPlayer;

        #region 熱帶氣旋等級
        /// <summary>
        /// 滿分分數
        /// </summary>
        [SerializeField, Header("滿分分數"), Tooltip("熱帶氣旋等級的滿分分數")]
        int MaxScore = 100;
        /// <summary>
        /// 當前分數
        /// </summary>
        [SerializeField, Header("當前分數")]
        int CurrentScore;
        /// <summary>
        /// 上一個熱帶氣旋等級
        /// </summary>
        [SerializeField]
        int LastTropicalCycloneLevel;
        /// <summary>
        /// 熱帶氣旋等級
        /// </summary>
        [SerializeField, Header("熱帶氣旋等級")]
        TropicalCycloneLevel[] TropicalCyclonesLevel;
        /// <summary>
        /// 取當前分數對應的熱帶氣旋等級
        /// <para>>=1</para>
        /// </summary>
        /// <returns></returns>
        int GetCurrentTropicalCycloneLevel()
        {
            //int LevelIndex = System.Array.FindIndex(TropicalCyclonesLevel, Level => Level.TropicalCycloneType == MainControl.TropicalCycloneType);

            var LevelRange = GetLevelRange();

            if (LevelRange == null)
            {
                Debug.LogError($"找不到對應的熱帶氣旋等級，請確認熱帶氣旋等級設定是否有包含 {MainControl.TropicalCycloneType} 的設定");
                return 0;
            }

            if (CurrentScore >= LevelRange[LevelRange.Length - 1].Range.Min)
            {
                return LevelRange.Length;
            }
            else if (CurrentScore >= 0)
            {
                for (int a = 0; a < LevelRange.Length; a++)
                {
                    if (CurrentScore >= LevelRange[a].Range.Min && CurrentScore <= LevelRange[a].Range.Max)
                    {
                        Debug.Log($"當前分數 {CurrentScore} 對應的熱帶氣旋等級範圍: {LevelRange[a].Range.Min} - {LevelRange[a].Range.Max}, Level : {a + 1}");
                        return a + 1;
                    }
                }
            }

            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        LevelRange[] GetLevelRange()
        {
            Debug.Log($"當前氣旋類型 : {MainControl.TropicalCycloneType}");

            return TropicalCyclonesLevel.FirstOrDefault(Level => Level.TropicalCycloneType == MainControl.TropicalCycloneType).LevelRange;
        }

        /// <summary>
        /// 檢查當前分數對應的等級決定是否需要換氣旋寶寶的漩渦圖
        /// </summary>
        public void CheckTropicalCycloneLevel()
        {
            int CurrentLevel = GetCurrentTropicalCycloneLevel();
            Debug.Log($"當前熱帶氣旋等級 : {CurrentLevel}");
            if (CurrentLevel != LastTropicalCycloneLevel)
            {
                // 更新氣旋寶寶的漩渦圖
                TropicalCycloneBaby.Main.StartFadeIn(GetLevelRange()[CurrentLevel - 1].Sprite);
                LastTropicalCycloneLevel = CurrentLevel;
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        TextMeshProUGUI Txt_Caption;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Key"></param>
        [System.Obsolete]
        public void SetCaptionMessage(string Key)
        {
            //Txt_Caption.text = LocalizationFunctions.GetLocalizedString(LocalizationFunctions.ResultCalculation_TableName, Key);
        }

        #region 動作控制器
        /// <summary>
        /// 洗澡
        /// </summary>
        [SerializeField]
        BathController BathController;
        /// <summary>
        /// 肚子餓
        /// </summary>
        [SerializeField]
        Hungry.HungryController HungryController;
        /// <summary>
        /// 陪玩
        /// </summary>
        [SerializeField]
        PlayWith.PlayWithController PlayWithController;
        /// <summary>
        /// 垂直風切
        /// </summary>
        [SerializeField]
        VerticalWindShearController VerticalWindShearController;
        #endregion

        /// <summary>
        /// 回到語言選單按鈕
        /// </summary>
        [SerializeField, Header("回到語言選單按鈕")]
        GameObject ToLanguageSceneButton;

        // Start is called before the first frame update
        void Start()
        {
            ResetController();
        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        public override void RunController()
        {
            StartCoroutine(IE_Run());

            //開啟能量條物件
            TropicalCycloneEnergyBar.ResetBar();
            TropicalCycloneEnergyBar.gameObject.SetActive(true);

            //開啟返回語言選單按鈕
            ToLanguageSceneButton.SetActive(true);

            //AreaText.TextObject.text = MainControl.TropicalCycloneArea.ToLocalizedString();
            //AreaText.gameObject.SetActive(true);

            //讓結算畫面先載入素材
            ResultCalculator.Main.LoadAssets();
        }

        /// <summary>
        /// 出現最初等級的熱帶氣旋
        /// </summary>
        public void ShowFirstTropicalCycloneBaby()
        {
            TropicalCycloneBaby.Main.SetSwirlSprite(GetLevelRange()[GetCurrentTropicalCycloneLevel() - 1].Sprite);
            TropicalCycloneBaby.Main.SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName());
            TropicalCycloneBaby.Main.RunController();
        }

        /// <summary>
        /// 海域文字
        /// </summary>
        [SerializeField, Header("海域文字")]
        TextTransfor AreaText;

        /// <summary>
        /// 能量條物件
        /// </summary>
        [SerializeField, Header("能量條物件")]
        TropicalCycloneEnergyBar TropicalCycloneEnergyBar;
        /// <summary>
        /// 設置分數
        /// </summary>
        /// <param name="Result">1 or -1</param>
        public void SetScore(int Result)
        {
            if (CurrentScore + Result > MaxScore || CurrentScore + Result < 0)
            {
                Debug.LogWarning($"當前分數 {CurrentScore} 已經達到上限或下限，無法再增加或減少分數");
                return;
            }

            CurrentScore += Result;

            //反映氣旋寶寶的尺寸
            TropicalCycloneBaby.Main.ChangeSwirlSize(Result);

            //反映氣旋寶寶的旋轉速度
            TropicalCycloneBaby.Main.ChangeRotateSpeed(Result);

            //將分數反映到能量條上
            TropicalCycloneEnergyBar.SetBarValue(MaxScore, CurrentScore);
        }

        /// <summary>
        /// 強制設定需求，會覆蓋當前抽到的需求，用於測試
        /// </summary>
        Requirement? ForcePickedRequirement;
        /// <summary>
        /// 當次抽到的需求，以變數記錄下來再等動作控制器回傳結果時使用
        /// </summary>
        Requirement? PickedRequirement;
        /// <summary>
        /// 是否正在等待需求結果回傳中
        /// </summary>
        RequirementResultWaitting WaittingForRequirementResult;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_Run()
        {
            var CurrentRequireTime = 0;//當前的需求次數

            //先抽取第一次的需求
            PickedRequirement = GetRequirement();

            while (true)
            {
                float WaitTime = TimeBetweenRequire;
                while (WaitTime >= 0)
                {
                    if (!MainControl.OnPause)
                        WaitTime -= Time.deltaTime;

                    yield return null;
                }

                Txt_Caption.text = "";

                //設置預設的氣旋寶寶的表情
                TropicalCycloneBaby.Main.SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName());

                TimeCounter.Main.CloseTimeText();//一輪初始時關閉時間顯示

                //yield return new WaitForSeconds(TimeBetweenRequire);

                Debug.Log($"第{CurrentRequireTime + 1}次需求");

                if (PickedRequirement != null)
                {
                    WaittingForRequirementResult = RequirementResultWaitting.None;

                    //顯示需求
                    switch (PickedRequirement)
                    {
                        case Requirement.Hungry:
                            HungryController.RunController();
                            break;
                        case Requirement.Bath:
                            BathController.RunController();
                            break;
                        case Requirement.PlayWith:
                            PlayWithController.RunController();
                            break;
                        case Requirement.VerticalWindShear:
                            VerticalWindShearController.RunController();
                            break;
                    }

                    //等待動作控制器回傳結果
                    WaittingForRequirementResult = RequirementResultWaitting.Waitting;
                    yield return new WaitWhile(() => WaittingForRequirementResult == RequirementResultWaitting.Waitting);

                    //如果遇到分數為0則直接結束(GameOver)
                    if (CurrentScore <= 0)
                    {
                        yield return new WaitForSeconds(TimeBetweenRequire);

                        //關閉物件讓畫面只顯示結算的東西
                        ShowdownObjects();

                        ResultCalculator.Main.GameOverEnd();

                        //終止協程
                        yield break;
                    }

                    //熱帶氣旋動作反應



                    CurrentRequireTime++;
                    Debug.Log($"完成第{CurrentRequireTime}次需求");

                    //抽取下一次的需求
                    PickedRequirement = GetRequirement();
                    if (PickedRequirement == null)
                    {
                        Debug.Log("沒有可抽取的需求了，結束培育");

                        yield return new WaitForSeconds(TimeBetweenRequire);

                        break;
                    }
                }
            }

            //關閉物件讓畫面只顯示結算的東西
            ShowdownObjects();

            //結算
            ResultCalculator.Main.StartCalcResult(LastTropicalCycloneLevel, GetResultEffectLevel());
        }

        /// <summary>
        /// 取得結算特效等級
        /// </summary>
        /// <returns></returns>
        int GetResultEffectLevel()
        {
            return GetLevelRange()[LastTropicalCycloneLevel - 1].ResultEffectLevel;
        }

        /// <summary>
        /// 動作控制器回傳回饋結果
        /// </summary>
        /// <param name="Result">需求回饋結果<para></para></param>
        public void SetRequirementResult(RequirementResult Result)
        {
            Debug.Log($"需求{PickedRequirement}回饋結果 : {Result}");

            WaittingForRequirementResult = RequirementResultWaitting.None;
        }

        /// <summary>
        /// 強制設定需求取得
        /// </summary>
        /// <param name="Requirement"></param>
        public void ForceSetRequirement(Requirement? Requirement)
        {
            Debug.Log($"強制設定需求 : {Requirement}");

            ForcePickedRequirement = Requirement;
        }
        /// <summary>
        /// 取得需求
        /// </summary>
        /// <returns></returns>
        public Requirement? GetRequirement()
        {
            Requirement SelectedRequirement;

            if (ForcePickedRequirement != null)//用於測試的強制設定需求
            {
                SelectedRequirement = (Requirement)ForcePickedRequirement;
            }
            else
            {
                //返回Requirement列舉的所有值
                //List<Requirement> AvailableRequirements = System.Enum.GetValues(typeof(Requirement)).Cast<Requirement>().ToList();

                List<Requirement> AvailableRequirements = new List<Requirement>();

                if (RequirementCount.Hungry.Time < 1)
                    AvailableRequirements.Add(Requirement.Hungry);
                if (RequirementCount.Bath.Time < 1)
                    AvailableRequirements.Add(Requirement.Bath);
                if (RequirementCount.PlayWith.Time < 1)
                    AvailableRequirements.Add(Requirement.PlayWith);
                if (RequirementCount.VerticalWindShear.Time < 1)
                    AvailableRequirements.Add(Requirement.VerticalWindShear);

                if (AvailableRequirements.Count == 0)
                {
                    Debug.LogWarning("所有需求都已經達到上限，無法再抽取需求");
                    return null;
                }

                SelectedRequirement = AvailableRequirements[Random.Range(0, AvailableRequirements.Count)];
            }

            // 更新需求次數
            SetRequirementTime(SelectedRequirement);

            return SelectedRequirement;
        }
        /// <summary>
        /// 更新需求次數
        /// </summary>
        /// <param name="SelectedRequirement"></param>
        void SetRequirementTime(Requirement SelectedRequirement)
        {
            switch (SelectedRequirement)
            {
                case Requirement.Hungry:
                    RequirementCount.Hungry.Time++;
                    break;
                case Requirement.Bath:
                    RequirementCount.Bath.Time++;
                    break;
                case Requirement.PlayWith:
                    RequirementCount.PlayWith.Time++;
                    break;
                case Requirement.VerticalWindShear:
                    RequirementCount.VerticalWindShear.Time++;
                    break;
            }

            Debug.Log(RequirementCount.ToString());
        }

        /// <summary>
        /// 進入結算畫面前關閉物件
        /// </summary>
        void ShowdownObjects()
        {
            ToLanguageSceneButton.SetActive(false);
            AreaText.gameObject.SetActive(false);
            TropicalCycloneEnergyBar.gameObject.SetActive(false);
            BGMPlayer.Stop();
            TimeCounter.Main.CloseTimeText();
            Txt_Caption.text = "";
        }

        /// <summary>
        /// 訊息框彈出音效
        /// </summary>
        [SerializeField]
        AudioClip MessageBoxPopUpAudio;
        /// <summary>
        /// 音效撥放器
        /// </summary>
        [SerializeField]
        AudioSource EffectAudioPlayer;
        /// <summary>
        /// 撥放訊息框彈出音效
        /// </summary>
        public void PlayMessageBoxPopUpEffectAudio()
        {
            EffectAudioPlayer.clip = MessageBoxPopUpAudio;
            EffectAudioPlayer.Play();
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ResetController()
        {
            RequirementCount = new RequirementStruct();

            CurrentScore = 0;

            LastTropicalCycloneLevel = 1;

            ToLanguageSceneButton.SetActive(false);

            AreaText.gameObject.SetActive(false);

            MainControl.OnPause = false;
        }
    }
}