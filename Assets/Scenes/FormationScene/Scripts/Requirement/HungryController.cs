using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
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