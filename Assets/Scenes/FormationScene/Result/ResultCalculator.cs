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
        /// 失敗結局
        /// </summary>
        public void GameOverEnd()
        {
            //跳出提示
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.ResultCalculation_Sprite_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd2, EndAction: new UnityAction<bool>(Result =>
            {
                //點下畫面後跳回語言選單
                ToLanguageScene();
            }));

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.ResultCalculation_Voice_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd2);
            VoicePlayer.Play();

            StartCoroutine(IE_WaitVoice());
        }

        /// <summary>
        /// 是否在點下畫面後回到語言選單
        /// </summary>
        [SerializeField]
        bool ReturnToLanguageScene = true;

        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="TropicalCycloneLevel">熱帶氣旋等級</param>
        /// <param name="ResultEffectLevel">結算特效等級</param>
        public void StartCalcResult(int TropicalCycloneLevel, int ResultEffectLevel)
        {
            var TropicalCycloneType = Functions.GetTropicalCycloneType(MainControl.TropicalCycloneArea);

            Debug.Log($"熱帶氣旋分類 : {TropicalCycloneType.ToLocalizedString()}, 等級 : {TropicalCycloneLevel}");

            //取訊息的Key
            string MessageBoxSpriteTableKey = "", VoiceTableKey = "", CaptionKey = "", FaceSpriteName = "";

            switch (TropicalCycloneType)
            {
                case TropicalCycloneType.Typhoon:
                    {
                        MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Sprite_TableName;
                        VoiceTableKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Voice_TableName;
                        switch (TropicalCycloneLevel)
                        {
                            case 1:
                                CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Mild;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Accomplishment01;
                                break;
                            case 2:
                                CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Moderate;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.HappyDoubleEyes02;
                                break;
                            case 3:
                                CaptionKey = LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Strong;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.AngryDoubleEyes02;
                                break;
                        }
                        break;
                    }
                case TropicalCycloneType.Hurricane:
                    {
                        MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Sprite_TableName;
                        VoiceTableKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Voice_TableName;
                        switch (TropicalCycloneLevel)
                        {
                            case 1:
                                CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C1;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Speak01;
                                break;
                            case 2:
                                CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C2;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Confortable01;
                                break;
                            case 3:
                                CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C3;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Angry01;
                                break;
                            case 4:
                                CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C4;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.HappyDoubleEyes01;
                                break;
                            case 5:
                                CaptionKey = LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C5;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.AngryDoubleEyes01;
                                break;
                        }
                        break;
                    }
                case TropicalCycloneType.Cyclone:
                    {
                        MessageBoxSpriteTableKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Sprite_TableName;
                        VoiceTableKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Voice_TableName;
                        switch (TropicalCycloneLevel)
                        {
                            case 1:
                                CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C1;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Speak01;
                                break;
                            case 2:
                                CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C2;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Confortable03;
                                break;
                            case 3:
                                CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C3;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.Angry03;
                                break;
                            case 4:
                                CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C4;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.HappyDoubleEyes01;
                                break;
                            case 5:
                                CaptionKey = LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C5;
                                FaceSpriteName = TropicalCycloneBabyFaceSpriteFunctions.AngryDoubleEyes02;
                                break;
                        }
                        break;
                    }
            }

            TropicalCycloneBaby.Main.SetFaceSprite(FaceSpriteName);//設定颱風寶寶的表情

            //跳出提示
            MessageBox_Sprite.Main.ShowMessage(MessageBoxSpriteTableKey, CaptionKey, EndAction: Result =>
            {
                if (ReturnToLanguageScene)
                {
                    //點下畫面後跳回語言選單
                    ToLanguageScene();
                }
            },
            ScreenPosition: new Vector2(0, -340));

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


        string GetLabel(int TropicalCycloneLevel)
        {
            switch (TropicalCycloneLevel)
            {
                case 1:
                    return "Mild";
                case 2:
                    return "Moderate";
                case 3:
                    return "Strong";
                case 4:
                    return "C4";
                case 5:
                    return "C5";
            }
            return "";
        }

        /// <summary>
        /// 回到語言選單
        /// </summary>
        public void ToLanguageScene()
        {
            SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
        }
    }
}
