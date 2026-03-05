using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FormationScene.Formation
{
    /// <summary>
    /// 
    /// </summary>
    public class ResultCalculator : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="Req"></param>
        public void StartCalcResult(RequirementStruct Req)
        {
            AsyncOperation LoadSceneOperation = SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
            LoadSceneOperation.allowSceneActivation = false;

            //跳出提示
            MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.Phase3_TableName, "FormationSuccessEnd"), EndAction: new UnityEngine.Events.UnityAction<bool>(Result =>
            {
                //點下畫面後跳回語言選單
                LoadSceneOperation.allowSceneActivation = true;
            }));
        }
    }
}
