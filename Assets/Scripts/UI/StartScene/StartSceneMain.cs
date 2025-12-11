using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneMain : MonoBehaviour
{
    public void CloseButtonOnClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void StartButtonOnClick()
    {
        GameData.Init();
        //跳转场景
        SceneManager.LoadScene("ChooseMonsterScene");
    }
}