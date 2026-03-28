using System.Collections;
using System.Collections.Generic;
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

        // Start is called before the first frame update
        void Start()
        {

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
        /// 極限距離，超過此距離後物件將關閉
        /// </summary>
        [SerializeField, Header("極限距離")]
        float LimitDistance = 6;

        // Update is called once per frame
        void Update()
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