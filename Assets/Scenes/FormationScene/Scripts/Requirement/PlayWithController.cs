using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith
{
    /// <summary>
    /// 陪玩控制器
    /// </summary>
    [RequireComponent(typeof(DrawCircleController))]
    public class PlayWithController : RequirementActionControllerBase<PlayWithController>
    {
        DrawCircleController DrawCircleController;

        protected override void Awake()
        {
            base.Awake();

            DrawCircleController = GetComponent<DrawCircleController>();
        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public override void RunController()
        {
            //設置訊息內容
            SetMessageStringKeys(
                LocalizationFunctions.Phase3_Req_PlayWith,
                LocalizationFunctions.Phase3_Caption_PlayWith,
                new string[] { LocalizationFunctions.Phase3_Req_PlayWith_Positive1 },
                null,
                TropicalCycloneBabyFaceSpriteFunctions.Giggle01,
                ""
            );

            //設定計時
            TimeCounter.Main.StartCountdown(FormationController.Main.RequirementWaittingTime, () => StartCoroutine(WaitEffect()));//陪玩需求啟動倒數

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Funny01/*, V =>
            {
                StopWaitVoiceStart();//陪玩需求停止等待開始語音

                DrawCircleController.RunController();
            }*/);
        }

        /// <summary>
        /// 成功畫圓
        /// </summary>
        public void DrawCircleSuccess()
        {
            DrawCircleController.ResetController();

            StartCoroutine(WaitEffect());
        }

        /// <summary>
        /// 等待特效
        /// </summary>
        /// <returns></returns>
        IEnumerator WaitEffect()
        {
            TimeCounter.Main.StopCountdown();//陪玩需求停止計時

            EffectController.Main.SetEffect(PositiveEffect);
            EffectController.Main.RunController();

            //等待特效結束
            yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

            CallFormationControllerWhenActionComplete(
                 FormationController.RequirementResultPositive,
                 PositiveMessageStringKey,
                 CaptionMessageStringKey,
                 PositiveMessageStringKey,
                 TropicalCycloneBabyFaceSpriteFunctions.Giggle01);
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}