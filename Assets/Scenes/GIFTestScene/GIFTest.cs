using GifImporter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace GIFTestScene
{
    public class GIFTest : MonoBehaviour
    {
        [SerializeField]
        Gif[] GIFs;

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
        /// <param name="ID"></param>
        public void PlayGIF(int ID)
        {
            GetComponent<GifPlayer>().Gif = GIFs[ID];
        }
    }
}