using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class ChooseMonsterSceneMain : MonoBehaviour
{
    private List<Monster> MonsterList = new();//刷新出来的怪物列表
    public List<Vector3> place;//预制体位置列表
    public GameObject NamePrefab;//怪物名字和描述预制体
    public GameObject NamePrefabParent;//预制体的父物体
    public List<TMP_Text> infoList = new();//怪物信息显示文本列表
    public List<GameObject> Views = new();//视图字典
    public TMP_Text MonsterName;//当前选择怪物的名字显示文本
    public Button ConfirmButton;//确认选择按钮
    public Button NoChooseButton;//不选择按钮
    public Button ContinueButton;//继续按钮

    public GameObject selfView;//自身页面
    public GameObject LevelUpBook;//升级页面

    public Monster currentMonster;//当前选择的怪物
    public MonsterInfoCotrol monsterInfoCotrol;
    public SkillInfoCotrol skillInfoCotrol;
    public RelicInfoCotrol relicInfoCotrol;
    public PackageViewCotrol packageViewCotrol;
    public OutView outView;
    bool isPackageView;//是否处于背包视图
    bool outViewLock = false;//是否处于淘汰视图
    void Start()
    {
        skillInfoCotrol.isBattleScene = false;
        ContinueButton.gameObject.SetActive(false);
        if(GameData.playerTeam.monsterList.Count < 3)
            NoChooseButton.interactable = false;//如果怪物不满则不允许不选择

        //初始化信息显示为空：
        infoList[0].text = "";
        infoList[1].text = "";
        infoList[2].text = "";
        infoList[3].text = "";
        infoList[4].text = "";
        infoList[5].text = "";
        infoList[6].text = "";
        MonsterName.text = "";

        //获取随机3只怪物作为刷新出来的怪物列表
        MonsterList = GameData.GetRandomMonsters(3);

        packageViewCotrol.Init(place, monsterInfoCotrol, skillInfoCotrol, relicInfoCotrol, MonsterName);
        packageViewCotrol.TransferButton.gameObject.SetActive(false);

        ChooseButtonOnClick();
        InfoButtonOnClick();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            BackageButtonOnClick();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            InfoButtonOnClick();
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            SkillButtonOnClick();
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            RelicButtonOnClick();
        }

        if(isPackageView && (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)))
        {
            packageViewCotrol.ButtonOnclick();
        }

        if(ContinueButton.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Return))
        {
            ContinueButtonOnclick();
        }

        if (Views[5].gameObject.activeSelf && outView.outMonster == null && Input.GetKeyDown(KeyCode.Escape))
        {
            outView.outMonster = null;
            outViewLock = false;
            TipsManager.Instance.ShowTips("已取消");
            ChooseButtonOnClick();
        }

    }

    void CreatMonsterNames(List<Monster> list)
    {
        //先清空父物体下的所有子物体
        //遍历父物体下的所有子物体，反向遍历避免索引错乱
        for (int i = NamePrefabParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = NamePrefabParent.transform.GetChild(i);
            // 销毁游戏物体（场景内）
            Destroy(child.gameObject);
        }

        //根据怪物列表生成预制体
        for (int i = 0; i < list.Count; i++)
        {
            GameObject namePre = Instantiate(
                NamePrefab,
                NamePrefabParent.transform
            );
            namePre.transform.localPosition = place[i];

            Monster viewMonster = list[i];
            TMP_Text nameText = namePre.transform.Find("Name").GetComponent<TMP_Text>();
            TMP_Text descText = namePre.transform.Find("Description").GetComponent<TMP_Text>();
            nameText.text = viewMonster.mName;
            descText.text = viewMonster.description;

            Button nameButton = namePre.GetComponent<Button>();
            if (nameButton != null)
            {
                //绑定点击事件：
                nameButton.onClick.AddListener(() =>
                {
                    currentMonster = viewMonster;
                    MonsterName.text = currentMonster.mName + ":";
                    monsterInfoCotrol.SetMonster(currentMonster);
                    monsterInfoCotrol.ShowMonsterInfo();
                    skillInfoCotrol.SetMonster(currentMonster);
                    skillInfoCotrol.ShowSkillInfo();
                    relicInfoCotrol.SetMonster(currentMonster);
                    relicInfoCotrol.ShowRelicInfo();

                });

                var trigger = nameButton.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

                // 鼠标进入时显示信息
                var enterEvent = new UnityEngine.EventSystems.EventTrigger.Entry();
                enterEvent.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
                enterEvent.callback.AddListener((_) =>
                {
                    infoList[0].text = "生命值：" + viewMonster.maxHealth.ValueI();
                    infoList[1].text = "魔力值：" + viewMonster.maxMagic.ValueI();
                    infoList[2].text = "魔力恢复：" + viewMonster.reMagic.ValueI();
                    infoList[3].text = "防御力：" + viewMonster.defense.ValueI();
                    infoList[4].text = "伤害减免：" + viewMonster.relief.Value() * 100 + "%";
                    infoList[5].text = "攻击力：" + viewMonster.attack.ValueI();
                    infoList[6].text = "治愈力：" + viewMonster.cure.ValueI();
                });
                trigger.triggers.Add(enterEvent);

                // 鼠标离开时清空信息
                var exitEvent = new UnityEngine.EventSystems.EventTrigger.Entry();
                exitEvent.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
                exitEvent.callback.AddListener((_) =>
                {
                    infoList[0].text = "";
                    infoList[1].text = "";
                    infoList[2].text = "";
                    infoList[3].text = "";
                    infoList[4].text = "";
                    infoList[5].text = "";
                    infoList[6].text = "";
                });
                trigger.triggers.Add(exitEvent);
            }
        }
    }

    /// <summary>
    /// 选择按钮点击事件
    /// </summary>
    public void ChooseButtonOnClick()
    {
        if (outViewLock) return;
        isPackageView = false;

        packageViewCotrol.TransferButton.gameObject.SetActive(false);
        Views[1].SetActive(false);
        Views[5].SetActive(false);

        Views[0].SetActive(true);
        CreatMonsterNames(MonsterList);
        MonsterName.text = "";
        monsterInfoCotrol.ClearInfo();
        skillInfoCotrol.ClearInfo();
        relicInfoCotrol.ClearInfo();
    }

    /// <summary>
    /// 背包按钮点击事件-B
    /// </summary>
    public void BackageButtonOnClick()
    {
        if (outViewLock) return;
        isPackageView = true;

        Views[0].SetActive(false);
        Views[5].SetActive(false);

        Views[1].SetActive(true);
        packageViewCotrol.CreatMonsterNames(GameData.playerTeam.monsterList);
        packageViewCotrol.currentMonster = null;
        packageViewCotrol.ButtonOnclick(NeedChange: false);

    }

    /// <summary>
    /// 属性按钮点击事件-Q
    /// </summary>
    public void InfoButtonOnClick()
    {
        if (outViewLock) return;
        Views[3].SetActive(false);
        Views[4].SetActive(false);

        Views[2].SetActive(true);
        packageViewCotrol.rightView = RightViewState.InfoView;
        if(isPackageView)
        {
            MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
            packageViewCotrol.TransferButton.gameObject.SetActive(false);
        }
            
    }

    /// <summary>
    /// 技能按钮点击事件-W
    /// </summary>
    public void SkillButtonOnClick()
    {
        if (outViewLock) return;
        Views[2].SetActive(false);
        Views[4].SetActive(false);

        Views[3].SetActive(true);
        packageViewCotrol.rightView = RightViewState.SkillView;
        if (isPackageView)
        {
            if(packageViewCotrol.isBackageSkillorRelic)
            {
                packageViewCotrol.TransferButtonText.text = "装备";
                MonsterName.text = "背包:";
                packageViewCotrol.TransferButton.gameObject.SetActive(true);
            }
            else
            {
                packageViewCotrol.TransferButtonText.text = "卸下";
                MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
                packageViewCotrol.TransferButton.gameObject.SetActive(false);
            }
        }
        else
        {
            packageViewCotrol.TransferButton.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 遗物按钮点击事件-E
    /// </summary>
    public void RelicButtonOnClick()
    {
        if (outViewLock) return;
        Views[2].SetActive(false);
        Views[3].SetActive(false);

        Views[4].SetActive(true);
        packageViewCotrol.rightView = RightViewState.RelicView;
        if (isPackageView)
        {
            if (packageViewCotrol.isBackageSkillorRelic)
            {
                packageViewCotrol.TransferButtonText.text = "装备";
                MonsterName.text = "背包:";
            }
            else
            {
                packageViewCotrol.TransferButtonText.text = "卸下";
                MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
            }
            packageViewCotrol.TransferButton.gameObject.SetActive(true);
        }
        else
        {
            packageViewCotrol.TransferButton.gameObject.SetActive(false);
        }
    }

    public void ConfirmButtonOnClick()
    {
        if(currentMonster == null)
        {
            TipsManager.Instance.ShowTips("请先选择一只怪物！");
            return;
        }

        if(GameData.playerTeam.monsterList.Count >= 3)
        {
            StartCoroutine(replaceMonster());
        }
        else
        {
            GameData.AllMonsterList.Remove(currentMonster.monsterType);
            GameData.playerTeam.AddMonster(currentMonster);
            currentMonster.Init();

            ConfirmButton.gameObject.SetActive(false);
            NoChooseButton.gameObject.SetActive(false);
            ContinueButton.gameObject.SetActive(true);
        }
    }

    private IEnumerator replaceMonster()
    {
        Views[1].SetActive(false);
        Views[0].SetActive(false);
        Views[5].SetActive(true);
        outViewLock = true;
        outView.CreatMonsterNames(GameData.playerTeam.monsterList);
        while (true)
        {
            yield return null;
            if (outView.outMonster!= null || outViewLock == false)
                break;
        }
        if (outViewLock)
        {
            GameData.playerTeam.RemoveMonster(outView.outMonster);
            if (outView.outMonster.currentExp != 0)
            {
                currentMonster.exp = Mathf.Min(outView.outMonster.spentExp + (outView.outMonster.currentExp - 1) / 2, 0);
            }
            else
            {
                currentMonster.exp = Mathf.Min(outView.outMonster.spentExp - outView.outMonster.level / 2, 0);
            }

            GameData.AllMonsterList.Remove(currentMonster.monsterType);
            GameData.playerTeam.AddMonster(currentMonster);

            ConfirmButton.gameObject.SetActive(false);
            NoChooseButton.gameObject.SetActive(false);
            ContinueButton.gameObject.SetActive(true);

            //让新怪物升级
            selfView.SetActive(false);
            LevelUpView levelUpView = LevelUpBook.GetComponent<LevelUpView>();

            /*
            #region 以下仅为测试内容
            currentMonster.description = "测试\n冰冻\n辅助";
            currentMonster.exp = 5;
            BatchExecutor.Execute(currentMonster.AllSkills.Add,
            Skills.CritHeal_Passive,
            Skills.IceShieldSkill,
            Skills.IceStormSkill,
            Skills.LifeReverseSkill,
            Skills.HealSurplus_Passive,
            Skills.RegenHealSkill
            );
            GameData.RefreshSkillTimes = 5;
            #endregion
            */

            levelUpView.Init(GameData.playerTeam.monsterList);
            LevelUpBook.SetActive(true);
        }
    }

    public void NoChooseButtonOnClick()
    {
        ConfirmButton.gameObject.SetActive(false);
        NoChooseButton.gameObject.SetActive(false);
        ContinueButton.gameObject.SetActive(true);
    }

    public void ContinueButtonOnclick()
    {
        if(GameData.playerTeam.monsterList.Count < 2)
        {
            //SceneManager.LoadScene("ChooseMonsterScene");
            StartCoroutine(UpgradeThenSwitchScene());
        }
        else
        {
            SceneManager.LoadScene("LevelMapScene");
        }
            
    }

    // 新增协程：先升级再切换场景
    private IEnumerator UpgradeThenSwitchScene()
    {
        // 给玩家队伍所有魔物经验+1
        foreach (var monster in GameData.playerTeam.monsterList)
        {
            if (monster != null)
            {
                monster.exp += 1; // 经验+1
            }
        }

        // 打开升级页面
        selfView.SetActive(false);
        LevelUpView levelUpView = LevelUpBook.GetComponent<LevelUpView>();
        levelUpView.Init(GameData.playerTeam.monsterList);
        LevelUpBook.SetActive(true);

        // 等待升级页面关闭
        while (LevelUpBook.activeSelf)
        {
            yield return null;
        }

        // 升级页面关闭后，切换到选怪场景
        SceneManager.LoadScene("ChooseMonsterScene");
    }

    public void LevelUpClose()
    {
        if (LevelUpBook.GetComponent<LevelUpView>().watingChoose)
        {
            TipsManager.Instance.ShowTips("请先完成当前选择");
            return;
        }
        selfView.SetActive(true);
        outViewLock = false;
        ChooseButtonOnClick();
        LevelUpBook.SetActive(false);
    }
}

public enum RightViewState
{
    InfoView,
    SkillView,
    RelicView
}