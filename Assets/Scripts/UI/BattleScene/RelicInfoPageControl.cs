using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelicInfoPageControl : MonoBehaviour
{
    Monster viewMonster;
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//遗物信息UI的父物体
    public GameObject describePage;//描述页
    public TMP_Text somethingText;//描述页提示文本
    public TMP_Text description;//技能描述文本

    public Relic currentRelic;//当前选中的遗物
    public void SetMonster(Monster m)
    {
        viewMonster = m;
        currentRelic = null;
    }

    public void ShowRelicInfo()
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
        GenerateSkillItems(viewMonster.RelicList);
        Instantiate(NullPrefab, parent.transform);//最后补一个NullPrefab,撑开布局
    }

    public void ClearInfo()
    {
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
    /// 生成指定遗物列表中的ItemUI
    /// </summary>
    private void GenerateSkillItems(List<Relic> relicList)
    {
        foreach (Relic relic in relicList)
        {
            GameObject item = Instantiate(ItemPrefab, parent.transform);
            TMP_Text RelicText = item.GetComponentInChildren<TMP_Text>();
            Image image = item.transform.Find("NOTHING").GetComponent<Image>();
            Button infoButton = item.GetComponent<Button>();
            infoButton.onClick.AddListener(() =>
            {
                describePage.SetActive(true);
                somethingText.text = $"{relic.relicName}：";
                description.text = $"{relic.description}";
                currentRelic = relic;//设置当前正在使用的遗物
            });
            RelicText.text = $"{relic.relicName}";
        }
    }
}
