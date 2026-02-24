using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    public class FormationTester : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void GetRequirement()
        {
            Requirement requirement = FormationController.Main.GetRequirement();
            Debug.Log($"獲得需求 : {requirement}");
        }
    }
}