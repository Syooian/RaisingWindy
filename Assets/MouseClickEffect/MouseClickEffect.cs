using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MouseClickEffect
{
    public class MouseClickEffect : MonoBehaviour
    {
        [SerializeField]
        ImageRunner ImageRunner;

        private IEnumerator Start()
        {
            //開始跑圖
            ImageRunner.Run();
            //等待跑圖結束
            yield return new WaitWhile(() => ImageRunner.IsRunning);
            //刪除物件
            Destroy(gameObject);
        }
    }
}