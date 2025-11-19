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
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//技能信息UI的父物体
    public RectTransform Content;//描述信息框
    public RectTransform ListScroll;//列表Content
    public RectTransform ViewPort;
    public TMP_Text description;//技能描述文本

    public Skill usingSkill;//当前正在使用的技能
    public void SetMonster(Monster m)
    {
        viewMonster = m;
        usingSkill = null;
        description.text = "";
    }

    public void ShowSkillInfo()
    {
        ClearParentChildren();
        if (viewMonster == null || viewMonster.SkillList == null)
        {
            Debug.LogWarning("viewMonster或其SkillList为空，无法显示Buff信息。");
            Instantiate(NullPrefab, parent.transform);
            return;
        }
        GenerateSkillItems(viewMonster.SkillList);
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
    /// 生成指定Buff列表中等级>0的ItemUI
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
                Vector3 pos = Content.localPosition;
                pos.y = 0;
                Content.localPosition = pos;
                description.text = $"{skill.skillName}：{skill.description}";
                usingSkill = skill;//设置当前正在使用的技能
            });
            if(skill.skillTypeName == Skills.NormalAttack)
                SkillText.text = $"{skill.skillName}";
            else
                SkillText.text = $"{skill.skillName}：Lv {skill.skillLevel} | 耗蓝：{skill.magicExpend}";
            if(skill.isPassive == true)
            {
                //设置图片透明度128
                Color c = image.color;
                c.a = 128f / 255f;
                image.color = c;
            }
        }
    }
    /*
    private void GenerateNormalAttack()
    {
        Skill skill = SkillFactory.CreateSkill(Skills.NormalAttack, viewMonster);
        GameObject item = Instantiate(ItemPrefab, parent.transform);
        TMP_Text SkillText = item.GetComponentInChildren<TMP_Text>();
        Button infoButton = item.GetComponent<Button>();
        infoButton.onClick.AddListener(() =>
        {
            Vector3 pos = Content.localPosition;
            pos.y = 0;
            Content.localPosition = pos;
            description.text = $"{skill.skillName}：{skill.description}";
            usingSkill = skill;//设置当前正在使用的技能
        });
        SkillText.text = $"{skill.skillName}";
    }
    */
}
