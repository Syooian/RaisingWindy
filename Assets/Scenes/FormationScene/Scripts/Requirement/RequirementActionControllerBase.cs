using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace FormationScene.Formation
{
    [RequireComponent(typeof(AudioSource))]
    public abstract class RequirementActionControllerBase<T> : ControllerBase<RequirementActionControllerBase<T>>
    {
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
        /// 需求動作結束時呼叫FormationController
        /// </summary>
        /// <param name="Result"></param>
        /// <param name="MessageKey"></param>
        /// <param name="CaptionKey"></param>
        /// <param name="BabyFaceSpriteName"></param>
        protected void CallFormationControllerWhenActionComplete(int Result, string MessageKey, string CaptionKey, string BabyFaceSpriteName)
        {
            FormationController.Main.SetRequirementResult(Result);

            //顯示訊框
            MessageBox_Standard.Main.ShowMessage(LocalizationFunctions.GetLocalizedString(LocalizationFunctions.Phase3_TableName, MessageKey), EndAction: V =>
            {
                //留空，只讓訊息框可以關閉
            });

            //顯示說明
            FormationController.Main.SetCaptionMessage(CaptionKey);

            //設置氣旋寶寶表情
            FormationController.Main.TropicalCycloneBaby.SetFaceSprite(BabyFaceSpriteName);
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
        /// 
        /// </summary>
        /// <param name="FaceSpriteName"></param>
        /// <param name="MessageEndAction">跳出訊息後點下畫面，訊息框關閉後要執行的事情(開始進行的操作)</param>
        protected void SetActionController(string FaceSpriteName, UnityAction<bool> MessageEndAction)
        {
            //設置氣旋寶寶表情
            FormationController.Main.TropicalCycloneBaby.SetFaceSprite(FaceSpriteName);

            //顯示氣旋寶寶文句
            MessageBox_Standard.Main.ShowMessage(LocalizationFunctions.GetLocalizedString(LocalizationFunctions.Phase3_TableName, RequestMessageStringKey), EndAction: MessageEndAction);

            //顯示說明
            FormationController.Main.SetCaptionMessage(CaptionMessageStringKey);

            //撥放語音開始語音
            VoicePlayer.clip = LocalizationFunctions.GetLocalizedAudio(LocalizationFunctions.Phase3_Voice_TableName, RequestMessageStringKey);
            VoicePlayer.Play();
        }
    }
}