using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FormationScene.Formation
{
    public class FormationTester : MonoBehaviour
    {
        [SerializeField]
        Dropdown Dd_Action;

        // Start is called before the first frame update
        void Start()
        {
            //將需求動作的每個選項設定進下拉式選單
            Dd_Action.options.Clear();
            foreach (var Area in System.Enum.GetValues(typeof(Requirement)))
            {
                Dd_Action.options.Add(new Dropdown.OptionData(Area.ToString()));
            }
        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 強制設定需求
        /// </summary>
        /// <param name="OnOff"></param>
        public void SetRequirement(bool OnOff)
        {
            if (OnOff)//啟動強制設定
            {
                FormationController.Main.ForceSetRequirement((Requirement)Dd_Action.value);
            }
            else
            {
                FormationController.Main.ForceSetRequirement(null);
            }
        }

        public void GetRequirement()
        {
            Requirement requirement = FormationController.Main.GetRequirement();
            Debug.Log($"獲得需求 : {requirement}");
        }
    }
}