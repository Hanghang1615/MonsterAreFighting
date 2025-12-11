using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelicInfoCotrol : MonoBehaviour
{
    Monster viewMonster;
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//遗物信息UI的父物体
    public RectTransform Content;//描述信息框
    public RectTransform ListScroll;//列表Content
    public RectTransform ViewPort;
    public TMP_Text description;//遗物描述文本

    public Relic currentRelic;//当前选中的遗物
    public void SetMonster(Monster m)
    {
        viewMonster = m;
        currentRelic = null;
        description.text = "";
    }

    public void ShowRelicInfo()
    {
        ClearParentChildren();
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
    /// 重载方法，显示指定遗物列表的遗物信息
    /// </summary>
    public void ShowRelicInfo(List<Relic> relicList)
    {
        ClearParentChildren();
        if (relicList == null)
        {
            Instantiate(NullPrefab, parent.transform);
            return;
        }
        GenerateSkillItems(relicList);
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
                Vector3 pos = Content.localPosition;
                pos.y = 0;
                Content.localPosition = pos;
                description.text = $"{relic.relicName}：{relic.description}";
                currentRelic = relic;//设置当前正在使用的遗物
            });
            RelicText.text = $"{relic.relicName}";
        }
    }
}
