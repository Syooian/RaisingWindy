using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace FormationScene.Formation
{
    public abstract class RequirementActionControllerBase<T> : ControllerBase<RequirementActionControllerBase<T>>
    {
        /// <summary>
        /// 需求動作結束時呼叫FormationController
        /// </summary>
        /// <param name="Result"></param>
        protected void CallFormationControllerWhenActionComplete(int Result)
        {
            FormationController.Main.SetRequirementResult(Result);
        }
    }
}