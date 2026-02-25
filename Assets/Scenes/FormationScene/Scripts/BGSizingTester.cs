using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.BGSizing
{
    public class BGSizingTester : MonoBehaviour
    {
        [SerializeField]
        Transform RiceCooker;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }


        public void StartBGSizing()
        {
            BGSizingController.SetBGSizing(RiceCooker.position);
            BGSizingController.Main.StartBGSizing();
        }
    }
}