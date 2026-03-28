using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith.MultiTouchPoint
{
    public class TouchPoint : MonoBehaviour
    {
        /// <summary>
        /// 順序號碼
        /// </summary>
        [SerializeField, Header("順序號碼")]
        int OrderNumber;
        /// <summary>
        /// 背景圖
        /// </summary>
        [SerializeField, Header("背景圖")]
        SpriteRenderer BG;
        /// <summary>
        /// 順序文字
        /// </summary>
        [SerializeField, Header("順序文字")]
        TextMesh Text;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="OrderNumber"></param>
        public void SetOrderNumber(int OrderNumber)
        {
            this.OrderNumber = OrderNumber;
            Text.text = (OrderNumber + 1).ToString();
            BG.color = Color.white;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Color"></param>
        public void SetBGColor(Color Color)
        {
            BG.color = Color;
        }

        /// <summary>
        /// 偵測滑鼠是否碰觸到該物件
        /// </summary>
        public void OnMouseOver()
        {
            if (MultiTouchPointController.Main.IsRunning && MultiTouchPointController.Main.IsDrawing)
            {
                //Debug.Log($"滑鼠接觸到 {OrderNumber} ");

                BG.color = Color.blue;

                MultiTouchPointController.Main.SetOrderNumber(OrderNumber);
            }
        }
    }
}