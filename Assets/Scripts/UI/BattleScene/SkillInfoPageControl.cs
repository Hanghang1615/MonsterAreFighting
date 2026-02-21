using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using UnityEngine;

public class SkillInfoPageControl : MonoBehaviour
{
    Monster viewMonster;
    public BattleSceneMain1 battleScene;
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//技能信息UI的父物体
    public GameObject describePage;//描述页
    public TMP_Text somethingText;//描述页提示文本
    public TMP_Text description;//技能描述文本

    public Skill currentSkill;//当前选中的技能

    public void SetMonster(Monster m)
    {
        viewMonster = m;
        currentSkill = null;
    }

    public void ShowSkillInfo()
    {
        ClearParentChildren();
        somethingText.text = "";
        description.text = "";
        describePage.SetActive(false);
        if (viewMonster == null || viewMonster.SkillList == null)
        {
            Instantiate(NullPrefab, parent.transform);
            return;
        }
        GenerateSkillItems(viewMonster.SkillList);
        Instantiate(NullPrefab, parent.transform);//最后补一个NullPrefab,撑开布局
    }

    public void ClearInfo()
    {
        somethingText.text = "";
        description.text = "";
        ClearParentChildren();
        Instantiate(NullPrefab, parent.transform);
    }

    /// <summary>
    /// 清空父物体下的所有子物体
    /// </summary>
    private void ClearParentChildren()
    {
        foreach (Transform child in parent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    /// <summary>
    /// 生成指定技能列表中的ItemUI
    /// </summary>
    private void GenerateSkillItems(List<Skill> skillList)
    {
        List<Skill> sortedSkills = skillList.OrderBy(s => s.isPassive).ToList();
        foreach (Skill skill in sortedSkills)
        {
            GameObject item = Instantiate(ItemPrefab, parent.transform);
            TMP_Text SkillText = item.GetComponentInChildren<TMP_Text>();
            Image image = item.transform.Find("NOTHING").GetComponent<Image>();
            Button infoButton = item.GetComponent<Button>();
            infoButton.onClick.AddListener(() =>
            {
                if (battleScene.state == BattleState.ChooseTarget) return;
                describePage.SetActive(true);
                somethingText.text = $"{skill.skillName}(Lv {skill.skillLevel} | 耗蓝：{skill.MagicExpend})：";
                description.text = $"{skill.description}";
                currentSkill = skill;//设置当前正在使用的技能
            });
            if (skill.skillTypeName == Skills.NormalAttack)
                SkillText.text = $"{skill.skillName}";
            else
                SkillText.text = $"{skill.skillName}(Lv {skill.skillLevel} | 耗蓝：{skill.MagicExpend})";
            if (skill.isPassive == true)
            {
                //设置图片透明度128
                Color c = image.color;
                c.a = 128f / 255f;
                image.color = c;
            }
        }
    }
}
