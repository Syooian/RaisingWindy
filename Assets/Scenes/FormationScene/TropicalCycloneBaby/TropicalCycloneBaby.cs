using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 小熱帶氣旋
    /// </summary>
    public class TropicalCycloneBaby : MonoBehaviour
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        Transform MainObject;

        /// <summary>
        /// 上下移動的極限值
        /// </summary>
        [SerializeField]
        float Limit = 0.2f;
        /// <summary>
        /// 上下移動的速度
        /// </summary>
        [SerializeField]
        float MoveSpeed = 0.5f;

        /// <summary>
        /// 當前目標位置
        /// </summary>
        float CurrentTargetPositionY;
        /// <summary>
        /// 當前移動位置
        /// </summary>
        float CurrentPositionY;

        // Start is called before the first frame update
        void Start()
        {
            //開始時先指定一次目標位置
            CurrentTargetPositionY = -Limit;
        }

        // Update is called once per frame
        void Update()
        {
            // 漸進移動到目標位置
            CurrentPositionY = Mathf.Lerp(CurrentPositionY, CurrentTargetPositionY, MoveSpeed * Time.deltaTime);
            MainObject.localPosition = new Vector3(MainObject.localPosition.x, CurrentPositionY, MainObject.localPosition.z);

            // 如果接近目標位置，切換目標
            if (Mathf.Abs(CurrentTargetPositionY - CurrentPositionY) < 0.01f)
            {
                if (CurrentTargetPositionY < 0)
                {
                    CurrentTargetPositionY = Limit;
                }
                else
                {
                    CurrentTargetPositionY = -Limit;
                }
            }
        }
    }
}