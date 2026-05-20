using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FormationScene.Formation
{
    /// <summary>
    /// 
    /// </summary>
    public class ResultCalculator : ControllerBase<ResultCalculator>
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

        protected override void Awake()
        {
            base.Awake();

            VoicePlayer = GetComponent<AudioSource>();
            VoicePlayer.volume = MainControl.VoiceVolume;
        }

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
            ShowCaptionImage(LocalizationFunctions.ResultCalculation_Sprite_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd2);

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.ResultCalculation_Voice_TableName, LocalizationFunctions.ResultCalculation_Caption_FailEnd2);
            VoicePlayer.Play();

            StartCoroutine(IE_WaitVoice());
        }

        /// <summary>
        /// 抬高氣旋寶寶物件的Y軸
        /// </summary>
        void RiseTropicalCycloneBaby()
        {
            TropicalCycloneBaby.Main.transform.localPosition = new Vector3(TropicalCycloneBaby.Main.transform.localPosition.x, TropicalCycloneBabyHeight, TropicalCycloneBaby.Main.transform.localPosition.z);//設定氣旋寶寶的高度
        }

        /// <summary>
        /// 是否在點下畫面後回到語言選單
        /// </summary>
        [SerializeField]
        bool ReturnToLanguageScene = true;

        /// <summary>
        /// 轉場特效物件
        /// </summary>
        [SerializeField, Header("轉場特效物件")]
        ImageRunner InEffectImage;
        /// <summary>
        /// 循環特效物件
        /// </summary>
        [SerializeField, Header("循環特效物件")]
        ImageRunner LoopEffectImage;

        /// <summary>
        /// 颱風等級說明物件
        /// </summary>
        [SerializeField, Header("颱風等級說明物件")]
        Image CaptionImage;

        /// <summary>
        /// 跳出提示
        /// </summary>
        /// <param name="MessageBoxSpriteTableKey"></param>
        /// <param name="CaptionKey"></param>
        void ShowCaptionImage(string MessageBoxSpriteTableKey, string CaptionKey)
        {
            CaptionImage.sprite = LocalizationFunctions.GetLocalizedSprite(MessageBoxSpriteTableKey, CaptionKey);//設定颱風等級說明圖片
            CaptionImage.SetNativeSize();
            CaptionImage.gameObject.SetActive(true);
        }

        /// <summary>
        /// 氣旋寶寶物件Y軸的值
        /// <para>世界座標</para>
        /// </summary>
        [SerializeField, Header("氣旋寶寶物件Y軸的值")]
        float TropicalCycloneBabyHeight = 1.3f;

        /// <summary>
        /// 特效音效撥放器
        /// </summary>
        [SerializeField, Header("特效音效撥放器")]
        AudioSource EffectSoundPlayer;

        public override void RunController()
        {

        }

        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="TropicalCycloneLevel">熱帶氣旋等級</param>
        public void StartCalcResult(int TropicalCycloneLevel)
        {
            StartCoroutine(IE_StartCalcResult(TropicalCycloneLevel));
        }
        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="TropicalCycloneLevel">熱帶氣旋等級</param>
        IEnumerator IE_StartCalcResult(int TropicalCycloneLevel)
        {
            var TropicalCycloneType = Functions.GetTropicalCycloneType(MainControl.TropicalCycloneArea);

            Debug.Log($"熱帶氣旋分類 : {TropicalCycloneType.ToLocalizedString()}, 等級 : {TropicalCycloneLevel}");

            //載入結算特效素材
            yield return new WaitUntil(() => AssetsLoaded == true);

            //開始撥放轉場特效
            InEffectImage.gameObject.SetActive(true);
            EffectSoundPlayer.Play();

            yield return new WaitForSeconds(2);//等待兩秒後，在背後抬高氣旋寶寶物件的Y軸，並開啟循環特效背景
            RiseTropicalCycloneBaby();
            LoopEffectImage.gameObject.SetActive(true);

            yield return new WaitUntil(() => InEffectImage.IsRunning == false);//等待轉場特效撥放完

            //開始撥放循環特效音效
            EffectSoundPlayer.clip = LoopSound;
            EffectSoundPlayer.loop = true;
            EffectSoundPlayer.Play();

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
            ShowCaptionImage(MessageBoxSpriteTableKey, CaptionKey);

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

            ToLanguageSceneButton.SetActive(true);//開啟回到語言選單按鈕

            yield return new WaitForSeconds(VoiceWaittingTime);//等待語音撥放完後再等待的時間

            MessageBox_Sprite.Main.CloseMessageBox(false);//關閉提示(連帶觸發回語言選單)
        }

        /// <summary>
        /// 循環特效音效
        /// </summary>
        [SerializeField, Header("循環特效音效")]
        AudioClip LoopSound;

        #region 素材載入
        /// <summary>
        /// 
        /// </summary>
        const string MainLabel = "ResultEffect_L";
        /// <summary>
        /// 特效素材是否已載入完成
        /// </summary>
        bool AssetsLoaded = false;
        /// <summary>
        /// 載入特效素材
        /// </summary>
        /// <param name="ResultEffectLevel"></param>
        public void LoadAssets(int ResultEffectLevel)
        {
            StartCoroutine(IE_LoadAssets(ResultEffectLevel));
        }
        /// <summary>
        /// 載入特效素材
        /// </summary>
        /// <param name="ResultEffectLevel"></param>
        /// <returns></returns>
        IEnumerator IE_LoadAssets(int ResultEffectLevel)
        {
            AsyncOperationHandle<IList<Object>> MainHandle = Addressables.LoadAssetsAsync<Object>(MainLabel + ResultEffectLevel, null);
            AsyncOperationHandle<IList<Sprite>> InHandle = Addressables.LoadAssetsAsync<Sprite>($"{MainLabel}{ResultEffectLevel}_In", null);
            AsyncOperationHandle<IList<Sprite>> LoopHandle = Addressables.LoadAssetsAsync<Sprite>($"{MainLabel}{ResultEffectLevel}_Loop", null);

            //等待載入完成
            yield return MainHandle;
            yield return InHandle;
            yield return LoopHandle;

            //Debug.LogWarning("全部Handle載入完成");
            //yield break;

            if (MainHandle.Status == AsyncOperationStatus.Succeeded)
            {
                //Debug.Log($"載入特效成功，Label : {Label}");

                // 遍歷加載的資源
                foreach (var Assets in MainHandle.Result)
                {
                    Debug.Log($"載入的特效素材名稱 : {Assets.name}, 類型 : {Assets.GetType()}");

                    if (Assets.GetType() == typeof(AudioClip))//特效的音效
                    {
                        EffectSoundPlayer.clip = Assets as AudioClip;
                    }
                }

                //foreach (IResourceLocation Location in MainHandle.Result)
                //{
                //    Debug.Log($"載入的特效素材名稱 : {Location.PrimaryKey}");

                //    if (Location.PrimaryKey == "Sound")
                //    {
                //        Addressables.LoadAssetAsync<AudioClip>(Location).Completed += (R) =>
                //       {
                //           EffectSound = R.Result;
                //       };
                //    }
                //}

                #region 測試
                //if (EffectSound != null)
                //{
                //    Debug.Log("AudioName : " + EffectSound.name);
                //}
                #endregion
            }
            else
            {
                Debug.LogError($"MainHandle 載入失敗");
            }

            if (InHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Sprite[] InEffectSprites = new Sprite[InHandle.Result.Count];

                for (int a = 0; a < InHandle.Result.Count; a++)
                {
                    //Debug.Log("InEffectSpriteName : " + InHandle.Result[a].name);
                    InEffectSprites[a] = InHandle.Result[a] as Sprite;
                    yield return null;
                }

                //for (int a = 0; a < InEffect.Count; a++)
                //{
                //    Debug.Log("InEffectSpriteName : " + InEffect[a].name);
                //}

                InEffectImage.SetSeqSprite(InEffectSprites);
            }
            else
            {
                Debug.LogError($"InHandle 載入失敗");
            }

            if (LoopHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Sprite[] LoopEffectSprites = new Sprite[LoopHandle.Result.Count];

                for (int a = 0; a < LoopHandle.Result.Count; a++)
                {
                    //Debug.Log($"LoopEffectSpriteName : {LoopHandle.Result[a].name}");
                    LoopEffectSprites[a] = LoopHandle.Result[a] as Sprite;
                    yield return null;
                }

                //for (int a = 0; a < LoopEffect.Count; a++)
                //{
                //    Debug.Log("LoopEffectSpriteName : " + LoopEffect[a].name);
                //}

                LoopEffectImage.SetSeqSprite(LoopEffectSprites);
            }
            else
            {
                Debug.LogError($"LoopHandle 載入失敗");
            }

            AssetsLoaded = true;
        }
        #endregion

        /// <summary>
        /// 回到語言選單
        /// </summary>
        public void ToLanguageScene()
        {
            SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
        }

        public override void ResetController()
        {
            InEffectImage.gameObject.SetActive(false);
            LoopEffectImage.gameObject.SetActive(false);
            ToLanguageSceneButton.SetActive(false);
            CaptionImage.gameObject.SetActive(false);
        }

        /// <summary>
        /// 結算素材結構
        /// </summary>
        struct ResultEffect
        {
            public Sprite[] InEffectSprites;
            public Sprite[] LoopEffectSprites;
            public AudioClip EffectSound;
        }
    }
}
