using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PackageViewCotrol : MonoBehaviour
{
    public TMP_Text MonsterName;//当前选择怪物的名字显示文本
    public GameObject NamePrefab;//怪物名字和描述预制体
    public GameObject NamePrefabParent;//预制体的父物体
    public List<Vector3> place;//预制体位置列表

    public TMP_Text CoinText;//金币文本
    public TMP_Text SwitchButtonText;//切换按钮的文本
    public Button TransferButton;//转移按钮(装备或卸下)
    public TMP_Text TransferButtonText;//转移按钮的文本

    public Monster currentMonster;
    public MonsterInfoCotrol monsterInfoCotrol;
    public SkillInfoCotrol skillInfoCotrol;
    public RelicInfoCotrol relicInfoCotrol;
    public RightViewState rightView = RightViewState.InfoView; 
    /// <summary>
    /// true:背包技能和遗物 false:怪物技能和遗物
    /// </summary>
    public bool isBackageSkillorRelic = true;

    public void Init(List<Vector3> p,MonsterInfoCotrol mc, SkillInfoCotrol sc, RelicInfoCotrol rc, TMP_Text name)
    {
        place = p;
        monsterInfoCotrol = mc;
        skillInfoCotrol = sc;
        relicInfoCotrol = rc;
        MonsterName = name;

        Init();
    }

    public void Init()
    {
        CoinText.text = $"金币:{GameData.coin}";
        SwitchButtonText.text = "查看魔物.Ctrl";
        TransferButton.onClick.AddListener(() => {
            if (isBackageSkillorRelic)
            {
                //从背包装备到当前怪物
                switch (rightView)
                {
                    case RightViewState.SkillView:
                        if (currentMonster == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个魔物");
                            return;
                        }
                        if (skillInfoCotrol.currentSkill == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个技能");
                            return;
                        }
                        currentMonster.AddSkill(skillInfoCotrol.currentSkill, skillInfoCotrol.currentSkill.skillLevel);
                        GameData.BackpackSkills.Remove(skillInfoCotrol.currentSkill);
                        skillInfoCotrol.description.text = "";
                        skillInfoCotrol.ShowSkillInfo(GameData.BackpackSkills);
                        TipsManager.Instance.ShowTips($"{currentMonster.mName}已装备[{skillInfoCotrol.currentSkill.skillName}|Lv.{skillInfoCotrol.currentSkill.skillLevel}]！");
                        skillInfoCotrol.currentSkill = null;
                        break;

                    case RightViewState.RelicView:
                        if (currentMonster == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个魔物");
                            return;
                        }
                        if (relicInfoCotrol.currentRelic == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个遗物");
                            return;
                        }
                        if(currentMonster.RelicList.Count >= currentMonster.maxRelicCount)
                        {
                            TipsManager.Instance.ShowTips($"{currentMonster.mName}的遗物栏已满，无法装备更多遗物");
                            return;
                        }
                        currentMonster.AddRelic(relicInfoCotrol.currentRelic);
                        GameData.BackpackRelics.Remove(relicInfoCotrol.currentRelic);
                        relicInfoCotrol.description.text = "";
                        relicInfoCotrol.ShowRelicInfo(GameData.BackpackRelics);
                        TipsManager.Instance.ShowTips($"{currentMonster.mName}已装备[{relicInfoCotrol.currentRelic.relicName}]！");
                        relicInfoCotrol.currentRelic = null;
                        break;
                }
            }
            else
            {
                //从当前怪物卸下到背包
                switch (rightView)
                {
                    case RightViewState.SkillView:
                        break;
                    /*
                     * 取消卸下技能的功能
                    if (currentMonster == null)
                    {
                        TipsManager.Instance.ShowTips("请先选择一个魔物");
                        return;
                    }
                    if (skillInfoCotrol.currentSkill == null)
                    {
                        TipsManager.Instance.ShowTips("请先选择一个技能");
                        return;
                    }
                    if(skillInfoCotrol.currentSkill.skillTypeName == Skills.NormalAttack)
                    {
                        TipsManager.Instance.ShowTips("无法卸下普通攻击");
                        return;
                    }
                    currentMonster.RemoveSkill(skillInfoCotrol.currentSkill);
                    GameData.BackpackSkills.Add(skillInfoCotrol.currentSkill);
                    skillInfoCotrol.description.text = "";
                    skillInfoCotrol.ShowSkillInfo();
                    TipsManager.Instance.ShowTips($"{currentMonster.mName}已卸下[{skillInfoCotrol.currentSkill.skillName}|Lv.{skillInfoCotrol.currentSkill.skillLevel}]！");
                    break;
                    */
                    case RightViewState.RelicView:
                        if (currentMonster == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个魔物");
                            return;
                        }
                        if (relicInfoCotrol.currentRelic == null)
                        {
                            TipsManager.Instance.ShowTips("请先选择一个遗物");
                            return;
                        }

                        currentMonster.RemoveRelic(relicInfoCotrol.currentRelic);
                        GameData.BackpackRelics.Add(relicInfoCotrol.currentRelic);
                        relicInfoCotrol.description.text = "";
                        relicInfoCotrol.ShowRelicInfo();
                        TipsManager.Instance.ShowTips($"{currentMonster.mName}已卸下[{relicInfoCotrol.currentRelic.relicName}]！");
                        relicInfoCotrol.currentRelic = null;
                        break;
                }
            }
        });
        skillInfoCotrol.isBattleScene = false;
    }

    public void ButtonOnclick(bool NeedChange = true)
    {
        
        if (NeedChange) isBackageSkillorRelic = !isBackageSkillorRelic;
        skillInfoCotrol.description.text = "";
        if (isBackageSkillorRelic)
        {
            //背包view
            MonsterName.text = "背包:";
            if(rightView == RightViewState.InfoView)
            {
                MonsterName.text = "";
                TransferButton.gameObject.SetActive(false);
            }
            else
            {
                TransferButtonText.text = "装备";
                TransferButton.gameObject.SetActive(true);
            }
            SwitchButtonText.text = "查看魔物.Ctrl";
            monsterInfoCotrol.ClearInfo();
            skillInfoCotrol.ShowSkillInfo(GameData.BackpackSkills);
            relicInfoCotrol.ShowRelicInfo(GameData.BackpackRelics);
        }
        else
        {
            //背包怪物view
            SwitchButtonText.text = "查看背包.Ctrl";
            TransferButtonText.text = "卸下";
            if (rightView == RightViewState.InfoView || rightView == RightViewState.SkillView) TransferButton.gameObject.SetActive(false);
            else TransferButton.gameObject.SetActive(true);
            if (currentMonster == null)
            {
                MonsterName.text = "";
                monsterInfoCotrol.ClearInfo();
                skillInfoCotrol.ClearInfo();
                relicInfoCotrol.ClearInfo();
            }
            else
            {
                MonsterName.text = currentMonster.mName + ":";
                monsterInfoCotrol.SetMonster(currentMonster);
                monsterInfoCotrol.ShowMonsterInfo();
                skillInfoCotrol.SetMonster(currentMonster);
                skillInfoCotrol.ShowSkillInfo();
                relicInfoCotrol.SetMonster(currentMonster);
                relicInfoCotrol.ShowRelicInfo();
            }
        }

    }


    public void CreatMonsterNames(List<Monster> list)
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
                    if (rightView == RightViewState.InfoView || !isBackageSkillorRelic) MonsterName.text = currentMonster.mName + ":";
                    monsterInfoCotrol.SetMonster(currentMonster);
                    monsterInfoCotrol.ShowMonsterInfo();
                    if (!isBackageSkillorRelic)
                    {
                        skillInfoCotrol.SetMonster(currentMonster);
                        skillInfoCotrol.ShowSkillInfo();
                        relicInfoCotrol.SetMonster(currentMonster);
                        relicInfoCotrol.ShowRelicInfo();
                    }
                });
            }
        }
    }
}
