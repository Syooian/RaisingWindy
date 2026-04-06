using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.Hungry
{
    public class HungryController : RequirementActionControllerBase<HungryController>
    {
        /*
         隨機決定此次回饋要正向還是負向
        且亦隨機決定要顯示哪種文本(三選一)
         */

        // Start is called before the first frame update
        void Start()
        {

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
            //設置訊息內容
            SetMessageStringKeys(
                LocalizationFunctions.Phase3_Req_Hungry,
                LocalizationFunctions.Phase3_Caption_Hungry,
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Hungry_Positive1,
                    LocalizationFunctions.Phase3_Req_Hungry_Positive2,
                    LocalizationFunctions.Phase3_Req_Hungry_Positive3
                },
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Hungry_Negative1,
                    LocalizationFunctions.Phase3_Req_Hungry_Negative2,
                    LocalizationFunctions.Phase3_Req_Hungry_Negative3
                });

            //設定計時
            //TimeCounter.Main.StartCountdown(FormationController.Main.RequirementWaittingTime, () => StartCoroutine(WaitEffect(FormationController.RequirementResultNegative)));//肚子餓需求啟動倒數
            TimeCounter.Main.StartCountdown(PlayTime, () =>
            {
                ParticleGenerator.Stop();
                StartCoroutine(WaitEffect());
            }, true);

            //設定動作控制器
            SetActionController(TropicalCycloneBabyFaceSpriteFunctions.Surprise01, V =>
            {
                StopWaitVoiceStart();//飢餓需求停止等待開始語音

                //民眾按小颱風
                //TropicalCycloneBaby.Main.SetTropicalCycloneBabyClickEvent(() =>
                //{
                //    StartCoroutine(WaitEffect());
                //});

                ResetController();
                SetParticleGeneratorAndRun();
            });
        }

        /// <summary>
        /// 等待特效
        /// </summary>
        /// <returns></returns>
        IEnumerator WaitEffect()
        {
            TimeCounter.Main.StopCountdown();//肚子餓需求停止計時
            //TropicalCycloneBaby.Main.CleanClickEvent();//清除小颱風按鈕事件，避免經由倒數觸發後又能經由畫面點擊觸發一次

            EffectStruct Effect = new EffectStruct();
            string MessageKey = "";
            string Face = "";

            int RequirementResult = ParticleGenerator.TotalScore > 0 ? FormationController.RequirementResultPositive : FormationController.RequirementResultNegative;

            switch (RequirementResult)
            {
                case FormationController.RequirementResultPositive://正回饋
                    {
                        Effect = PositiveEffect;
                        MessageKey = PositiveMessageStringKey;
                        Face = TropicalCycloneBabyFaceSpriteFunctions.Funny01;
                        break;
                    }
                case FormationController.RequirementResultNegative://負回饋
                    {
                        Effect = NegativeEffect;
                        MessageKey = NegativeMessageStringKey;
                        Face = TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(NegativeMessageStringKey);
                        break;
                    }
            }

            EffectController.Main.SetEffect(Effect);
            EffectController.Main.RunController();

            //等待特效結束
            yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

            CallFormationControllerWhenActionComplete(
                FormationController.RequirementResultNegative,
                MessageKey,
                CaptionMessageStringKey,
                MessageKey,
                Face);
        }

        public override void ResetController()
        {
            // 實作邏輯或留空

            StopAllCoroutines();
            ParticleGenerator.ResetController();
        }
    }
}