using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LocaleTest : MonoBehaviour
{
    public void ReturnToLanguageScene()
    {
        SceneManager.LoadScene("LanguageScene");
    }
}
