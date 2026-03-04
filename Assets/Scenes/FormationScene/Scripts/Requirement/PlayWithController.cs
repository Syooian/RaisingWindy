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

            //設定動作控制器
            SetActionController(TropicalCycloneBabyFaceSpriteFunctions.Funny01, V =>
            {
                DrawCircleController.RunController();
            });
        }

        /// <summary>
        /// 成功畫圓
        /// </summary>
        public void DrawCircleSuccess()
        {
            DrawCircleController.ResetController();

            CallFormationControllerWhenActionComplete(FormationController.RequirementResultPositive);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Result"></param>
        protected override void CallFormationControllerWhenActionComplete(int Result)
        {
            //先顯示結果訊息 (陪玩一律只有正回饋)
            MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.Phase3_TableName, LocalicationFunctions.Phase3_Req_PlayWith_Positive1), EndAction: V =>
            {
                //留空，只讓訊息框可以關閉
            });

            //設置氣旋寶寶表情
            FormationController.Main.TropicalCycloneBaby.SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.Giggle01);

            base.CallFormationControllerWhenActionComplete(Result);
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}