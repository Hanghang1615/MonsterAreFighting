using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpView : MonoBehaviour
{
    public GameObject NamePrefab;//怪物名字和描述预制体
    public GameObject NamePrefabParent;//预制体的父物体
    public List<Vector3> place;//预制体位置列表

    List<Monster> monsterList = new();
    Monster currentMonster;
    public TMP_Text exp;
    public Image tipsImage;
    public List<LevelUpSkillItem> skillItems = new();
    public List<GameObject> tipImages = new();

    public Button LevelUpButton;
    public Button RefreshButton;
    public TMP_Text RefreshTimeText;

    public Skill currentSkill = null;//当前选择的技能
    public bool watingChoose = false;//是否在等待选择技能

    public void Init(List<Monster> monsters)
    {
        monsterList = monsters;
        CreatMonsterNames(monsterList);
        exp.text = $"";
        tipsImage.gameObject.SetActive(false);

        LevelUpButton.interactable = false;//经验足够升级
        RefreshButton.interactable = false;

        foreach (var item in skillItems)
        {
            item.SkillItem.SetActive(false);
        }
        for (int i = 0; i < monsterList.Count; i++)
        {
            tipImages[i].SetActive(monsterList[i].currentExp > monsterList[i].level);
        }
        RefreshTimeText.text = $"{GameData.RefreshSkillTimes}";
    }

    public void LevelUpButtonOnClick()
    {
        
        if (watingChoose)
        {
            TipsManager.Instance.ShowTips("请先完成当前选择");
            return;
        }

        currentMonster.level++;
        exp.text = $"{currentMonster.currentExp}/{currentMonster.level + 1}";
        tipsImage.gameObject.SetActive(true);
        for (int i = 0; i < monsterList.Count; i++) 
        {
            tipImages[i].SetActive(monsterList[i].currentExp > monsterList[i].level);
        }


        List<Skills> randomSkills = currentMonster.GetRandomSkills(3);
        if(randomSkills == null || randomSkills.Count == 0)
        {
            TipsManager.Instance.ShowTips("没有可刷新的技能了...");
            return;
        }
        //根据随机技能列表初始化skillItems
        for (int i = 0; i < skillItems.Count; i++)
        {
            if (i < randomSkills.Count)
            {
                Skill temNewSkill = SkillFactory.CreateSkill(randomSkills[i], null);
                skillItems[i].skill = temNewSkill;
                skillItems[i].description.text = skillItems[i].skill.description;
                skillItems[i].skillName.text = skillItems[i].skill.skillName;
                skillItems[i].raity.text = GameData.RarityToString(skillItems[i].skill.rarity);
                skillItems[i].button.onClick.RemoveAllListeners();
                skillItems[i].button.onClick.AddListener(() => currentSkill = temNewSkill);
                skillItems[i].SkillItem.SetActive(true);
            }
            else
            {
                skillItems[i].SkillItem.SetActive(false);
            }
        }

        RefreshButton.interactable = GameData.RefreshSkillTimes > 0;//有刷新次数
        RefreshTimeText.text = $"{GameData.RefreshSkillTimes}";
        watingChoose = true;

        LevelUpButton.interactable = currentMonster.currentExp > currentMonster.level;//经验足够升级
    }

    public void RefreshButtonOnClick()
    {
        GameData.RefreshSkillTimes--;
        currentSkill = null;
        
        //获取当前已经显示的技能类型用于排除
        HashSet<Skills> currentShowedSkillTypes = new HashSet<Skills>();
        foreach (var item in skillItems)
        {
            if (item.SkillItem.activeSelf && item.skill != null)
            {
                currentShowedSkillTypes.Add(item.skill.skillTypeName);
            }
        }

        List<Skills> newRandomSkills = currentMonster.GetRandomSkills(3, currentShowedSkillTypes);
        
        for (int i = 0; i < skillItems.Count; i++)
        {
            if (i < newRandomSkills.Count)
            {
                var skillData = newRandomSkills[i];
                Skill temNewSkill = SkillFactory.CreateSkill(skillData, null);
                skillItems[i].skill = temNewSkill;
                skillItems[i].description.text = temNewSkill.description;
                skillItems[i].skillName.text = temNewSkill.skillName;
                skillItems[i].raity.text = GameData.RarityToString(temNewSkill.rarity);
                skillItems[i].button.onClick.AddListener(() => currentSkill = temNewSkill);
                skillItems[i].SkillItem.SetActive(true);
            }
        }

        RefreshButton.interactable = GameData.RefreshSkillTimes > 0;
        RefreshTimeText.text = $"{GameData.RefreshSkillTimes}";
        TipsManager.Instance.ShowTips("技能刷新成功");
    }

    public void ChooseButtonOnClick()
    {
        if(currentSkill == null)
        {
            TipsManager.Instance.ShowTips("请选择一个技能");
            return;
        }
        currentMonster.AddSkill(currentSkill);
        currentMonster.AllSkills.Remove(currentSkill.skillTypeName);//从可刷新技能中移除该技能
        foreach (var item in skillItems)
        {
            item.SkillItem.SetActive(false);
        }
        watingChoose = false;
        RefreshButton.interactable = false;
        currentSkill = null;
        tipsImage.gameObject.SetActive(false);
    }

    public void CloseButtonOnClick()
    {
        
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
            tipImages[i].SetActive(viewMonster.currentExp > viewMonster.level);

            Button nameButton = namePre.GetComponent<Button>();
            if (nameButton != null)
            {
                //绑定点击事件：
                nameButton.onClick.AddListener(() =>
                {
                    if(watingChoose)
                    {
                        TipsManager.Instance.ShowTips("请先完成当前选择!");
                        return;
                    }
                    currentMonster = viewMonster;
                    exp.text = $"{currentMonster.currentExp}/{currentMonster.level + 1}";
                    LevelUpButton.interactable = currentMonster.currentExp > currentMonster.level;
                });
            }
        }
    }
}
