using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace FormationScene.Formation
{
    /// <summary>
    /// 
    /// </summary>
    public class ResultCalculator : MonoBehaviour
    {
        /// <summary>
        /// 滿總分
        /// </summary>
        [SerializeField, Header("滿分")]
        int MaximumScore = 100;

        /// <summary>
        /// 語音撥放器
        /// </summary>
        AudioSource VoicePlayer;

        private void Awake()
        {
            VoicePlayer = GetComponent<AudioSource>();
            VoicePlayer.volume = MainControl.VoiceVolume;
        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 語音等待時間，先等待語音撥放完後再等待的時間，時間到後回到語言選單
        /// </summary>
        [SerializeField, Header("語音等待時間")]
        float VoiceWaittingTime = 10;

        /// <summary>
        /// 垂直風切怪失敗結局
        /// </summary>
        public void VerticalWindShearFailEnd()
        {
            //跳出提示
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.ResultCalculation_Sprite_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd3, EndAction: new UnityAction<bool>(Result =>
            {
                //點下畫面後跳回語言選單
                SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
            }));

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.ResultCalculation_Voice_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd3);
            VoicePlayer.Play();

            StartCoroutine(IE_WaitVoice());
        }

        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="Req"></param>
        /// <param name="RequireAmount">需求次數</param>
        /// <param name="Grade">強制顯示等級(測試用)</param>
        public void StartCalcResult(RequirementStruct Req, int RequireAmount, int Grade = -1)
        {
            //計算分級
            int GradeAmount = 0;

            var TropicalCycloneType = Functions.GetTropicalCycloneType(MainControl.TropicalCycloneArea);
            switch (TropicalCycloneType)
            {
                case TropicalCycloneType.Typhoon:
                    {
                        //颱風分成3個等級
                        GradeAmount = 3;
                        break;
                    }
                case TropicalCycloneType.Hurricane:
                case TropicalCycloneType.Cyclone:
                    {
                        //颶風和氣旋分成5個等級
                        GradeAmount = 5;
                        break;
                    }
            }

            #region 計算總分 (需要換算)
            //假如總分為100，可是遊玩次數只有10次，亦即就算每次都達成需求，也只能達成10分，所以要把總分換算成比例，才能正確評分

            // 計算 Req.CountResult 與 RequireAmount 的比例
            float NormalizedScore = (float)Req.CountResult / RequireAmount;

            // 將比例換算成 MaximumScore 的範圍
            int ResultTotalScore = Mathf.RoundToInt(NormalizedScore * MaximumScore);
            #endregion

            var ReturnToLanguageScene = true;

            //計算每個等級的分數範圍
            int ScorePerGrade = MaximumScore / GradeAmount;
            if (Grade == -1)
            {
                Grade = Mathf.Clamp(ResultTotalScore / ScorePerGrade, 0, GradeAmount);
            }
            else//遇到測試用途時不跳回語言選單
            {
                ReturnToLanguageScene = false;
            }

            Debug.Log($"熱帶氣旋分類 : {TropicalCycloneType.ToLocalizedString()}, 總分(轉換前) : {Req.CountResult}, 總分(轉換後) : {ResultTotalScore}, 每個等級的分數範圍 : {ScorePerGrade}, 分級 : {Grade}");

            //取訊息的Key
            string MessageBoxSpriteTableKey = "", VoiceTableKey = "", CaptionKey = "", FaceSpriteName = "";
            if (Grade == 0)//沒有形成熱帶氣旋(總分不夠)
            {
                MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_Sprite_TableName;
                VoiceTableKey = LocalizationFunctions.ResultCalculation_Voice_TableName;
                CaptionKey = LocalizationFunctions.ResultCalculation_Caption_FailEnd2;
            }
            else
            {
                switch (TropicalCycloneType)
                {
                    case TropicalCycloneType.Typhoon:
                        {
                            MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Sprite_TableName;
                            VoiceTableKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Voice_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Mild;
                                    break;
                                case 2:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Moderate;
                                    break;
                                case 3:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Strong;
                                    break;
                            }
                            break;
                        }
                    case TropicalCycloneType.Hurricane:
                        {
                            MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Sprite_TableName;
                            VoiceTableKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Voice_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C1;
                                    break;
                                case 2:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C2;
                                    break;
                                case 3:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C3;
                                    break;
                                case 4:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C4;
                                    break;
                                case 5:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C5;
                                    break;
                            }
                            break;
                        }
                    case TropicalCycloneType.Cyclone:
                        {
                            MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Sprite_TableName;
                            VoiceTableKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Voice_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C1;
                                    break;
                                case 2:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C2;
                                    break;
                                case 3:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C3;
                                    break;
                                case 4:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C4;
                                    break;
                                case 5:
                                    CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C5;
                                    break;
                            }
                            break;
                        }
                }
            }

            //跳出提示
            MessageBox_Sprite.Main.ShowMessage(MessageBoxSpriteTableKey, CaptionKey, EndAction: Result =>
            {
                if (ReturnToLanguageScene)
                {
                    //點下畫面後跳回語言選單
                    SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
                }
            });

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(VoiceTableKey, CaptionKey);
            VoicePlayer.Play();

            StartCoroutine(IE_WaitVoice());
        }
        /// <summary>
        /// 等待語音撥放完畢後再等待的協程
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_WaitVoice()
        {
            yield return new WaitWhile(() => VoicePlayer.isPlaying);//等待語音撥放完

            yield return new WaitForSeconds(VoiceWaittingTime);//等待語音撥放完後再等待的時間

            MessageBox_Sprite.Main.CloseMessageBox(false);//關閉提示(連帶觸發回語言選單)
        }
    }
}
