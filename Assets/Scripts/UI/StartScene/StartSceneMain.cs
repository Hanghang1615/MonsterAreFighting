using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartSceneMain : MonoBehaviour
{
    public TMP_InputField seedInput;

    public Image NormalIamge;
    public Image HardIamge;
    public Image NIGHTMAREIamge;

    public Image OnlyTestModeOnIamge;

    public TMP_Text GameModeDescriptionText;

    private void Start()
    {
        NormalButtonOnClick();
        GameData.OnlyTestMode = false;
        OnlyTestModeOnIamge.gameObject.SetActive(false);
    }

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

    public void NormalButtonOnClick()
    {
        GameData.gameMode = GameMode.Normal;
        NormalIamge.gameObject.SetActive(true);
        HardIamge.gameObject.SetActive(false);
        NIGHTMAREIamge.gameObject.SetActive(false);
        GameModeDescriptionText.text =
        "初始技能刷新次数=3\n" +
        "基础金币掉落=5\n" +
        "商店遗物个数=4\n";

    }

    public void HardButtonOnClick()
    {
        GameData.gameMode = GameMode.Hard;
        NormalIamge.gameObject.SetActive(false);
        HardIamge.gameObject.SetActive(true);
        NIGHTMAREIamge.gameObject.SetActive(false);
        GameModeDescriptionText.text =
        "初始技能刷新次数=2\n" +
        "基础金币掉落=6\n" +
        "商店遗物个数=3\n" +
        "敌人生命值+10%，生命值增幅加快\n" +
        "敌人技能增加\n" +
        "Boss增加100生命值，5点攻击力\n" +
        "有10%几率敌方先行动";
    }

    public void NIGHTMAREButtonOnClick()
    {
        GameData.gameMode = GameMode.NIGHTMARE;
        NormalIamge.gameObject.SetActive(false);
        HardIamge.gameObject.SetActive(false);
        NIGHTMAREIamge.gameObject.SetActive(true);
        GameModeDescriptionText.text =
        "初始技能刷新次数=1\n" +
        "基础金币掉落=7\n" +
        "商店遗物个数=3\n" +
        "敌人生命值+20%，生命值增幅加快\n" +
        "敌人技能增加更多\n" +
        "Boss增加200生命值，10点攻击力\n" +
        "有30%几率敌方先行动";
    }

    public void OnlyTestModeOnClick()
    {
        if (GameData.OnlyTestMode)
        {
            GameData.OnlyTestMode = false;
            OnlyTestModeOnIamge.gameObject.SetActive(false);
        }
        else
        {
            GameData.OnlyTestMode = true;
            OnlyTestModeOnIamge.gameObject.SetActive(true);
        }
    }


    public void TestButtonOnClick()
    {
        //测试
    }
}