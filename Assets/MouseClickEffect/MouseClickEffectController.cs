using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MouseClickEffect
{
    public class MouseClickEffectController : MonoBehaviour
    {
        /// <summary>
        /// 滑鼠點擊特效預製物
        /// </summary>
        [SerializeField, Header("滑鼠點擊特效預製物")]
        GameObject Prb_MouseClickEffect;
        /// <summary>
        /// 音效撥放器
        /// </summary>
        AudioSource EffectAudioPlayer;

        // Start is called before the first frame update
        void Start()
        {
            EffectAudioPlayer = GetComponent<AudioSource>();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                var MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Instantiate(Prb_MouseClickEffect, new Vector3(MousePos.x, MousePos.y, 0), new Quaternion(0, 0, 0, 0));

                //撥放一次點擊音效
                EffectAudioPlayer.Play();
            }
        }
    }
}