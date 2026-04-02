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

        #region
        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        protected ParticleGenerator ParticleGenerator;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetParticleTotalScore()
        {
            return ParticleGenerator.TotalScore;
        }

        /// <summary>
        /// 
        /// </summary>
        public void SetParticleGeneratorAndRun()
        {
            ParticleGenerator.Run();
        }
        #endregion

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
        protected void CallFormationControllerWhenActionComplete(int Result, string MessageKey, string CaptionKey, string VoiceKey, string BabyFaceSpriteName)
        {
            //顯示訊框
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Phase3_Sprite_TableName, MessageKey, MessageBoxPosition, MessageBoxScale, EndAction: V =>
            {
                //留空，只讓訊息框可以關閉
            });

            //撥放訊息框彈出音效
            FormationController.Main.PlayMessageBoxPopUpEffectAudio();

            //顯示說明
            //FormationController.Main.SetCaptionMessage(CaptionKey);

            //設置氣旋寶寶表情
            TropicalCycloneBaby.Main.SetFaceSprite(BabyFaceSpriteName);

            //撥放語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase3_Voice_TableName, VoiceKey);
            VoicePlayer.Play();

            StartCoroutine(IE_WaitVoice(Result));
        }
        /// <summary>
        /// 等待語音撥放完
        /// </summary>
        /// <param name="Result"></param>
        /// <returns></returns>
        IEnumerator IE_WaitVoice(int Result)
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
        /// <param name="RequestMessageStringKey">氣旋寶寶的台詞</param>
        /// <param name="CaptionMessageStringKey">提示說明</param>
        /// <param name="PositiveMessageStringKeys">正回饋</param>
        /// <param name="NegativeMessageStringKeys">負回饋</param>
        protected void SetMessageStringKeys(string RequestMessageStringKey, string CaptionMessageStringKey, string[] PositiveMessageStringKeys, string[] NegativeMessageStringKeys)
        {
            this.RequestMessageStringKey = RequestMessageStringKey;
            this.CaptionMessageStringKey = CaptionMessageStringKey;
            PositiveMessageStringKey = PositiveMessageStringKeys[Random.Range(0, PositiveMessageStringKeys.Length)];

            if (NegativeMessageStringKeys != null && NegativeMessageStringKeys.Length > 0)
                NegativeMessageStringKey = NegativeMessageStringKeys[Random.Range(0, NegativeMessageStringKeys.Length)];
            else
                NegativeMessageStringKey = null;

            //Debug.Log($"SetMessageStringKeys : RequestMessageStringKey={RequestMessageStringKey}, CaptionMessageStringKey={CaptionMessageStringKey}, PositiveMessageStringKey={PositiveMessageStringKey}, NegativeMessageStringKey={NegativeMessageStringKey}");
        }
        /// <summary>
        /// 
        /// </summary>
        protected string RequestMessageStringKey { get; private set; }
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
        /// 開始執行需求
        /// </summary>
        /// <param name="FaceSpriteName"></param>
        /// <param name="MessageEndAction">跳出訊息後點下畫面，訊息框關閉後要執行的事情(開始進行的操作)</param>
        protected void SetActionController(string FaceSpriteName, UnityAction<bool> MessageEndAction)
        {
            //設置氣旋寶寶表情
            TropicalCycloneBaby.Main.SetFaceSprite(FaceSpriteName);

            //顯示氣旋寶寶文句
            MessageBox_Sprite.Main.ShowMessage(LocalizationFunctions.Phase3_Sprite_TableName, RequestMessageStringKey, MessageBoxPosition, MessageBoxScale, EndAction: MessageEndAction);

            //撥放訊息框彈出音效
            FormationController.Main.PlayMessageBoxPopUpEffectAudio();

            //顯示說明
            //FormationController.Main.SetCaptionMessage(CaptionMessageStringKey);

            //撥放語音開始語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase3_Voice_TableName, RequestMessageStringKey);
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
        #endregion
    }
}