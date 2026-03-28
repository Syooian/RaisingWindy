using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FormationScene.Formation.Hungry
{
    public class HungryCloud : MonoBehaviour
    {
        /// <summary>
        /// 原點位置
        /// <para>類似圓心，設置後物件將會以圓心到本物件座標的直線前進</para>
        /// </summary>
        Vector2 StartPosition;

        /// <summary>
        /// 背景圖物件
        /// </summary>
        [SerializeField, Header("背景圖物件")]
        SpriteRenderer BG;

        // Start is called before the first frame update
        void Start()
        {

        }

        private void OnEnable()
        {
            BG.transform.localScale = Vector2.zero;
        }

        /// <summary>
        /// 設置原點位置
        /// </summary>
        /// <param name="StartPosition">原點位置</param>
        public void SetStartPosition(Vector2 StartPosition)
        {
            this.StartPosition = StartPosition;
        }

        /// <summary>
        /// 移動速度
        /// </summary>
        [SerializeField, Header("移動速度")]
        float MoveSpeed = 2;
        /// <summary>
        /// 物件變大的速度
        /// </summary>
        [SerializeField, Header("物件變大的速度")]
        float ScaleSpeed = 5;
        /// <summary>
        /// 極限距離，超過此距離後物件將關閉
        /// </summary>
        [SerializeField, Header("極限距離")]
        float LimitDistance = 6;

        // Update is called once per frame
        void FixedUpdate()
        {
            if (Mathf.Abs(1 - BG.transform.localScale.x) > 0.1f)
            {
                BG.transform.localScale = Vector2.Lerp(BG.transform.localScale, Vector2.one, Time.deltaTime * ScaleSpeed);
            }
            else
            {
                //以圓心到本物件座標的直線前進
                Vector2 Direction = (Vector2)transform.position - StartPosition;
                transform.position += (Vector3)(Direction.normalized * MoveSpeed * Time.deltaTime);

                if (Vector2.Distance(transform.position, StartPosition) > LimitDistance)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}