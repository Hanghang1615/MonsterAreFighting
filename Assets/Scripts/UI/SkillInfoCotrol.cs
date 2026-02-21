using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class SkillInfoCotrol : MonoBehaviour
{
    Monster viewMonster;
    public BattleSceneMain1 battleScene;
    public bool isBattleScene = true;
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//技能信息UI的父物体
    public RectTransform Content;//描述信息框
    public RectTransform ListScroll;//列表Content
    public RectTransform ViewPort;
    public TMP_Text description;//技能描述文本

    public Skill currentSkill;//当前选中的技能
    public void SetMonster(Monster m)
    {
        viewMonster = m;
        currentSkill = null;
        description.text = "";
    }

    public void ShowSkillInfo()
    {
        ClearParentChildren();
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
        description.text = "";
        ClearParentChildren();
        Instantiate(NullPrefab, parent.transform);
    }

    /// <summary>
    /// 重载方法，显示指定技能列表的技能信息
    /// </summary>
    public void ShowSkillInfo(List<Skill> skillList)
    {
        ClearParentChildren();
        if (skillList == null)
        {
            Instantiate(NullPrefab, parent.transform);
            return;
        }
        GenerateSkillItems(skillList);
        Instantiate(NullPrefab, parent.transform);//最后补一个NullPrefab,撑开布局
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
        foreach (Skill skill in skillList)
        {
            GameObject item = Instantiate(ItemPrefab, parent.transform);
            TMP_Text SkillText = item.GetComponentInChildren<TMP_Text>();
            Image image = item.transform.Find("NOTHING").GetComponent<Image>();
            Button infoButton = item.GetComponent<Button>();
            infoButton.onClick.AddListener(() =>
            {
                //如果是BattleScene才需要考虑：选择目标时该按钮需要无效，避免干扰操作
                //不是BattleScene后面的判断不需要考虑，所以battleScene为空也没关系
                if (isBattleScene && battleScene.state == BattleState.ChooseTarget) return;
                Vector3 pos = Content.localPosition;
                pos.y = 0;
                Content.localPosition = pos;
                description.text = $"{skill.skillName}：{skill.description}";
                currentSkill = skill;//设置当前正在使用的技能
            });
            if(skill.skillTypeName == Skills.NormalAttack)
                SkillText.text = $"{skill.skillName}";
            else
                SkillText.text = $"{skill.skillName}：Lv {skill.skillLevel} | 耗蓝：{skill.MagicExpend}";
            if(skill.isPassive == true)
            {
                //设置图片透明度128
                Color c = image.color;
                c.a = 128f / 255f;
                image.color = c;
            }
        }
    }
}
