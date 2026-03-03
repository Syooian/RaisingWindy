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
            // 實作邏輯或留空

            //在前面的聚攏階段已經呼叫，所以這裡不需要再呼叫一次
            //DrawCircleController.SetRotationDirection()

            DrawCircleController.RunController();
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