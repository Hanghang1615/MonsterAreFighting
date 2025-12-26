using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OutView : MonoBehaviour
{
    public GameObject NamePrefab;//怪物名字和描述预制体
    public GameObject NamePrefabParent;//预制体的父物体
    public List<Vector3> place;//预制体位置列表

    public Monster outMonster = null;//当前选择的要淘汰的怪物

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
                    outMonster = viewMonster;
                });
            }
        }
    }
}
