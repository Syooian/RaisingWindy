using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith.MultiTouchPoint
{
    /// <summary>
    /// 多點觸控控制器
    /// </summary>
    public class MultiTouchPointController : MonoBehaviour
    {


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
        public void RunController()
        {

        }

        #region 預製物管理
        /// <summary>
        /// 按鈕預製物
        /// </summary>
        [SerializeField, Header("按鈕預製物")]
        GameObject Prb_TouchPoint;
        /// <summary>
        /// 按鈕生成陣列
        /// </summary>
        List<TouchPoint> Ary_TouchPoint = new List<TouchPoint>();

        /// <summary>
        /// 取一個按鈕
        /// </summary>
        TouchPoint GetButton()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                if (!Ary_TouchPoint[a].gameObject.activeSelf)
                {
                    return Ary_TouchPoint[a];
                }
            }

            // 沒有可用的按鈕，生成一個新的
            TouchPoint NewButton = Instantiate(Prb_TouchPoint, transform).GetComponent<TouchPoint>();
            Ary_TouchPoint.Add(NewButton);
            return NewButton;
        }
        #endregion


        public void ResetController()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                Ary_TouchPoint[a].gameObject.SetActive(false);
            }
        }
    }
}