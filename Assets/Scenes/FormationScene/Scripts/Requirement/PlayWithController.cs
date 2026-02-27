using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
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
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}