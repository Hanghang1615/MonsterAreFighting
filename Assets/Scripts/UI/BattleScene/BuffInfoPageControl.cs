using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfoPageControl : MonoBehaviour
{
    Monster viewMonster;
    public GameObject ItemPrefab;
    public GameObject NullPrefab;
    public GameObject parent;//buff信息UI的父物体
    public GameObject describePage;//描述页
    public TMP_Text somethingText;//描述页提示文本
    public TMP_Text description;//技能描述文本

    public void SetMonster(Monster m)
    {
        viewMonster = m;
        description.text = "";
    }

    public void ShowBuffInfo()
    {
        //这里根据viewMonster的buffmanager生成buff信息UI。（Monster类里有属性public BuffManager buffManager;）
        //只要是大于0级的buff都要显示。先展示debuff再展示buff。
        //每一个显示的buff都是一个ItemPrefab
        //ItemPrefab是一个图片和一个TMP_Text文本，图片不用管，文本显示buff的名字和等级/最大等级，比如“着火：Lv.2/10”
        //父物体会自己排列这些ItemPrefab，但是因为技术问题，需要最后补一个NullPrefab来撑开布局。
        //先清空parent下的所有子物体再生成以上内容。
        ClearParentChildren();
        somethingText.text = "";
        description.text = "";
        describePage.SetActive(false);
        if (viewMonster == null || viewMonster.buffManager == null)
        {
            Debug.LogWarning("viewMonster或其buffManager为空，无法显示Buff信息。");
            Instantiate(NullPrefab, parent.transform);
            return;
        }
        GenerateBuffItems(viewMonster.buffManager.deBuffs);
        GenerateBuffItems(viewMonster.buffManager.buffs);
        //最后补一个NullPrefab,撑开布局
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
    private void GenerateBuffItems(List<Buff> buffList)
    {
        foreach (Buff buff in buffList)
        {
            if (buff.level <= 0) continue;
            //Debug.Log($"{buff.buffname}被找到并开始添加");
            //实例化ItemPrefab到父物体
            GameObject item = Instantiate(ItemPrefab, parent.transform);
            TMP_Text buffText = item.GetComponentInChildren<TMP_Text>();
            Button infoButton = item.GetComponent<Button>();
            infoButton.onClick.AddListener(() =>
            {
                describePage.SetActive(true);
                somethingText.text = $"{buff.buffname}(Lv {buff.level} | 最大等级：{buff.maxLevel})：";
                description.text = $"{buff.description}";
            });
            if (buffText != null)
            {
                // 设置文本：Buff名称 + Lv.等级/最大等级（比如“着火：Lv.2/10”）
                buffText.text = $"{buff.buffname}：Lv {buff.level} / {buff.maxLevel}";
            }
        }
    }
}
