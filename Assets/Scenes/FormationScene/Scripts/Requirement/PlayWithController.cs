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
                LocalicationFunctions.Phase3_Req_PlayWith,
                LocalicationFunctions.Phase3_Caption_PlayWith,
                new string[] { LocalicationFunctions.Phase3_Req_PlayWith_Positive1 },
                null);

            //顯示訊息
            ShowRequestAndCaptionMessage(V =>
            {
                DrawCircleController.RunController();
            });

            //為氣旋寶寶設置表情
            //FormationController.Main.TropicalCycloneBaby.set
        }

        /// <summary>
        /// 成功畫圓
        /// </summary>
        public void DrawCircleSuccess()
        {
            DrawCircleController.ResetController();

            CallFormationControllerWhenActionComplete(FormationController.RequirementResultPositive);
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}