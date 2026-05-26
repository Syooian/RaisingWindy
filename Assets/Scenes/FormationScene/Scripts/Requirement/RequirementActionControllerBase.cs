using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.U2D;

namespace FormationScene.Formation
{
    [RequireComponent(typeof(AudioSource))]
    public abstract class RequirementActionControllerBase<T> : ControllerBase<RequirementActionControllerBase<T>>
    {
        /// <summary>
        /// 語音撥放器
        /// </summary>
        AudioSource VoicePlayer;

        /// <summary>
        /// 
        /// </summary>
        public static new T Main { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        protected ParticleGenerator ParticleGenerator;
        protected override void Awake()
        {
            base.Awake();

            // 修正：確保 T 必須是 RequirementActionControllerBase<T> 的子類型
            // 並且 Main 屬性型別應為 RequirementActionControllerBase<T>
            Main = (T)(object)this;

            VoicePlayer = GetComponent<AudioSource>();
            VoicePlayer.volume = MainControl.VoiceVolume;
        }

        /// <summary>
        /// 訊息框顯示位置
        /// </summary>
        [SerializeField, Header("訊息框顯示位置")]
        Vector2 MessageBoxPosition = new Vector2(-490, 360);
        /// <summary>
        /// 訊息框尺寸
        /// </summary>
        [SerializeField, Header("訊息框尺寸")]
        float MessageBoxScale = 0.7f;

        /// <summary>
        /// 需求動作結束時呼叫FormationController
        /// </summary>
        /// <param name="Result"></param>
        /// <param name="MessageKey"></param>
        /// <param name="CaptionKey"></param>
        /// <param name="VoiceKey">撥放語音的Key</param>
        /// <param name="BabyFaceSpriteName"></param>
        protected void CallFormationControllerWhenActionComplete(RequirementResult Result, string MessageKey, string CaptionKey, string VoiceKey, string BabyFaceSpriteName)
        {
            //顯示訊框
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Phase3_Sprite_TableName, MessageKey, MessageBoxPosition, MessageBoxScale, EndAction: V =>
            {
                //留空，只讓訊息框可以關閉
            }, EnableCloseAfterOpen: false);

            //撥放訊息框彈出音效
            FormationController.Main.PlayMessageBoxPopUpEffectAudio();

            //顯示說明
            //FormationController.Main.SetCaptionMessage(CaptionKey);

            //設置氣旋寶寶表情
            TropicalCycloneBaby.Main.SetFaceSprite(BabyFaceSpriteName);

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase3_Voice_TableName, VoiceKey);
            VoicePlayer.Play();

            //關閉倒數計時文字
            TimeCounter.Main.CloseTimeText();

            StartCoroutine(IE_WaitVoice(Result));
        }
        /// <summary>
        /// 等待語音撥放完
        /// </summary>
        /// <param name="Result"></param>
        /// <returns></returns>
        IEnumerator IE_WaitVoice(RequirementResult Result)
        {
            yield return new WaitWhile(() => VoicePlayer.isPlaying);

            //Debug.Log($"語音撥放完了，Result={Result}");
            MessageBox_Sprite.Main.CloseMessageBox(false);

            yield return new WaitForSeconds(FormationController.Main.RequirementMessageBoxWaittingTime);

            FormationController.Main.SetRequirementResult(Result);
        }

        /// <summary>
        /// 設置訊息顯示內容的Key
        /// </summary>
        /// <param name="RequestMessageStringKey">氣旋寶寶需求訊息框圖的Key</param>
        /// <param name="RequestMessageVoiceKey">氣旋寶寶需求語音的Key<para>帶入空值時直接使用<see cref="RequestMessageStringKey"/>的值</para></param>
        /// <param name="CaptionMessageStringKey">提示說明</param>
        /// <param name="PositiveMessageStringKeys">正回饋</param>
        /// <param name="NegativeMessageStringKeys">負回饋</param>
        protected void SetMessageStringKeys(string RequestMessageStringKey, string CaptionMessageStringKey, string[] PositiveMessageStringKeys, string[] NegativeMessageStringKeys, string RequestMessageVoiceKey = "")
        {
            this.RequestMessageStringKey = RequestMessageStringKey;
            this.RequestMessageVoiceKey = string.IsNullOrEmpty(RequestMessageVoiceKey) ? RequestMessageStringKey : RequestMessageVoiceKey;
            this.CaptionMessageStringKey = CaptionMessageStringKey;
            PositiveMessageStringKey = PositiveMessageStringKeys[Random.Range(0, PositiveMessageStringKeys.Length)];

            if (NegativeMessageStringKeys != null && NegativeMessageStringKeys.Length > 0)
                NegativeMessageStringKey = NegativeMessageStringKeys[Random.Range(0, NegativeMessageStringKeys.Length)];
            else
                NegativeMessageStringKey = null;

            PositiveFace = TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(PositiveMessageStringKey);
            NegativeFace = TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(NegativeMessageStringKey);

            //Debug.Log($"SetMessageStringKeys : RequestMessageStringKey={RequestMessageStringKey}, CaptionMessageStringKey={CaptionMessageStringKey}, PositiveMessageStringKey={PositiveMessageStringKey}, NegativeMessageStringKey={NegativeMessageStringKey}");
        }
        /// <summary>
        /// 氣旋寶寶需求訊息框圖的Key
        /// </summary>
        protected string RequestMessageStringKey { get; private set; }
        /// <summary>
        /// 氣旋寶寶需求語音的Key
        /// </summary>
        protected string RequestMessageVoiceKey { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        protected string CaptionMessageStringKey { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        protected string PositiveMessageStringKey { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        protected string NegativeMessageStringKey { get; private set; }
        /// <summary>
        /// 正回饋表情
        /// </summary>
        protected string PositiveFace { get; private set; }
        /// <summary>
        /// 負回饋表情
        /// </summary>
        protected string NegativeFace { get; private set; }

        /// <summary>
        /// 開始執行需求
        /// </summary>
        protected void SetActionControllerAndRun()
        {
            //設置氣旋寶寶表情
            TropicalCycloneBaby.Main.SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(RequestMessageStringKey));

            //顯示氣旋寶寶文句
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Phase3_Sprite_TableName, RequestMessageStringKey, MessageBoxPosition, MessageBoxScale, EndAction: V =>
            {
                StopWaitVoiceStart();//飢餓需求停止等待開始語音

                ResetController();
                ParticleGenerator.Run();
            },
            EnableCloseAfterOpen: false);

            //撥放訊息框彈出音效
            FormationController.Main.PlayMessageBoxPopUpEffectAudio();

            //顯示說明
            //FormationController.Main.SetCaptionMessage(CaptionMessageStringKey);

            //撥放語音開始語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase3_Voice_TableName, RequestMessageVoiceKey);
            VoicePlayer.Play();

            WaitVoiceCoroutine = StartCoroutine(IE_WaitVoiceStart());
        }
        /// <summary>
        /// 等待語音撥放完後，再等待一定秒數後關閉訊息框
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_WaitVoiceStart()
        {
            yield return new WaitWhile(() => VoicePlayer.isPlaying);

            yield return new WaitForSeconds(FormationController.Main.RequirementMessageBoxWaittingTime);

            MessageBox_Sprite.Main.CloseMessageBox(true);

            TimeCounter.Main.StartCountdown(PlayTime, () =>
            {
                ParticleGenerator.Stop();
                StartCoroutine(WaitEffect());
            }, true);
        }
        /// <summary>
        /// 
        /// </summary>
        Coroutine WaitVoiceCoroutine;
        /// <summary>
        /// 停止等待開始語音
        /// </summary>
        protected void StopWaitVoiceStart()
        {
            if (WaitVoiceCoroutine != null)
                StopCoroutine(WaitVoiceCoroutine);
        }

        /// <summary>
        /// 該需求的遊玩時間(秒)
        /// </summary>
        [SerializeField, Header("該需求的遊玩時間(秒)")]
        protected float PlayTime = 60;

        #region 特效
        /// <summary>
        /// 正回饋特效
        /// </summary>
        [SerializeField]
        protected EffectStruct PositiveEffect;
        /// <summary>
        /// 負回饋特效
        /// </summary>
        [SerializeField]
        protected EffectStruct NegativeEffect;

        IEnumerator WaitEffect()
        {
            TimeCounter.Main.StopCountdown();

            EffectStruct Effect = new EffectStruct();
            string MessageKey = "";
            string Face = "";

            RequirementResult Result;

            if (ParticleGenerator.IsReceived == false)//沒有任一接收，直接判為GameOver
            {
                Result = RequirementResult.Unplayed;

                Effect = NegativeEffect;
                MessageKey = NegativeMessageStringKey;
                Face = NegativeFace;
            }
            else if (ParticleGenerator.TotalScore > 0)//分數>0，正回饋
            {
                Result = RequirementResult.Positive;

                Effect = PositiveEffect;
                MessageKey = PositiveMessageStringKey;
                Face = PositiveFace;

                //檢查熱帶氣旋等級
                FormationController.Main.CheckTropicalCycloneLevel();
            }
            else//分數小於等於0，負回饋
            {
                Result = RequirementResult.Negative;

                Effect = NegativeEffect;
                MessageKey = NegativeMessageStringKey;
                Face = NegativeFace;

                //檢查熱帶氣旋等級
                FormationController.Main.CheckTropicalCycloneLevel();
            }

            EffectController.Main.SetEffect(Effect);
            EffectController.Main.RunController();

            //等待特效結束
            yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

            CallFormationControllerWhenActionComplete(
                Result,
                MessageKey,
                CaptionMessageStringKey,
                MessageKey,
                Face);
        }
        #endregion

        public override void ResetController()
        {
            StopAllCoroutines();
            ParticleGenerator.ResetController();
        }
    }
}