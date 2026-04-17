using GifImporter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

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
            //GetComponent<GifPlayer>().Gif = GIFs[ID];

            StartCoroutine(LoadGIF($"不舒服{ID}"));
        }

        Dictionary<string, Gif> GIFCache = new Dictionary<string, Gif>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        IEnumerator LoadGIF(string Name)
        {
            Gif GIF = null;

            if (GIFCache.ContainsKey(Name))
            {
                Debug.Log($"Load GIF from cache: {Name}");

                GIF = GIFCache[Name];
            }
            else
            {
                Debug.Log($"Load GIF from Addressables: {Name}");

                AsyncOperationHandle<Gif> Handle = Addressables.LoadAssetAsync<Gif>(Name);
                yield return Handle;
                if (Handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Debug.Log($"Successfully loaded GIF: {Name}");

                    GIF = Handle.Result;

                    //把讀取到的資源放進快取內
                    GIFCache[Name] = GIF;

                    //釋放
                    //Addressables.Release(Handle);
                }
                else
                {
                    Debug.LogError($"Failed to load GIF: {Name}");
                }
            }

            GetComponent<GifPlayer>().Gif = GIF;
        }
    }
}