using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartSceneMain : MonoBehaviour
{
    public TMP_InputField seedInput;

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
        if (seedInput.text != "")
        {
            int seed = int.Parse(seedInput.text);
            Debug.Log("使用种子：" + seed);
            UnityEngine.Random.InitState(seed);
        }
        else
        {
            int seed = System.Environment.TickCount;
            Debug.Log("使用随机种子：" + seed);
            UnityEngine.Random.InitState(seed);
        }
        GameData.Init();
        //跳转场景
        SceneManager.LoadScene("ChooseMonsterScene");
    }

    public void TestButtonOnClick()
    {
        //测试
    }
}