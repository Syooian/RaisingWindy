using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.U2D;

namespace FormationScene.Formation
{
    /// <summary>
    /// 小熱帶氣旋
    /// </summary>
    public class TropicalCycloneBaby : MonoBehaviour
    {
        /// <summary>
        /// 漩渦物件
        /// <para>負責拉伸</para>
        /// </summary>
        [SerializeField, Header("漩渦物件")]
        Transform SwirlObject;
        /// <summary>
        /// 漩渦物件(內層)
        /// <para>負責旋轉</para>
        /// </summary>
        [SerializeField, Header("漩渦物件(內層)")]
        Transform SwirlInnerObject;
        /// <summary>
        /// 表情圖物件
        /// </summary>
        [SerializeField, Header("表情圖物件")]
        SpriteRenderer FaceSpriteObject;

        /// <summary>
        /// 旋轉速度
        /// </summary>
        [SerializeField, Header("旋轉速度")]
        float Speed = 30;

        /// <summary>
        /// 旋轉方向
        /// </summary>
        Vector3 Direction;

        // Start is called before the first frame update
        void Start()
        {
            //測試
            //DrawCircleController.SetRotationDirection(RotationDirection.Clockwise);

            //依選定的熱帶氣旋決定旋轉方向
            switch (DrawCircleController.RotationDirection)
            {
                case RotationDirection.Clockwise:
                    Direction = Vector3.back;

                    //將圖片翻轉
                    SwirlInnerObject.GetComponent<SpriteRenderer>().flipX = true;
                    break;
                case RotationDirection.CounterClockwise:
                    Direction = Vector3.forward;
                    break;
            }
        }

        // Update is called once per frame
        void Update()
        {
            //旋轉
            SwirlInnerObject.Rotate(Direction * Speed * Time.deltaTime);
        }

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        SpriteAtlas FaceSpriteAtlas;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SpriteName">帶入空字串的話直接返回預設表情(待機)</param>
        public void SetFaceSprite(string SpriteName = null)
        {
            //Debug.Log("SetFaceSprite : " + SpriteName);

            if (string.IsNullOrEmpty(SpriteName))
                FaceSpriteObject.sprite = FaceSpriteAtlas.GetSprite(TropicalCycloneBabyFaceSpriteFunctions.Happy01);
            else
                FaceSpriteObject.sprite = FaceSpriteAtlas.GetSprite(SpriteName);
        }

        #region 點擊氣旋寶寶的點擊觸發事件
        /// <summary>
        /// 氣旋寶寶被點擊後要觸發的事件
        /// <para>觸發後該變數會被清空</para>
        /// </summary>
        [SerializeField]
        UnityEvent BabyClickEvent = new UnityEvent();
        /// <summary>
        /// 設置氣旋寶寶被點擊後要觸發的事件
        /// </summary>
        /// <param name="Action"></param>
        public void SetTropicalCycloneBabyClickEvent(UnityAction Action)
        {
            BabyClickEvent.AddListener(Action);
        }
        /// <summary>
        /// //點擊畫面上的氣旋寶寶時觸發
        /// </summary>
        public void OnMouseDown()
        {
            BabyClickEvent.Invoke();
            BabyClickEvent.RemoveAllListeners();
        }
        #endregion
    }
}