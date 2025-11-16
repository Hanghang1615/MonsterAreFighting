using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleSceneMain : MonoBehaviour
{
    List<Monster> PlayersMonsterList = new();
    List<Monster> EnemyMonsterList = new();
    public ToggleGroup toggleGroup;


    public GameObject MonsterInfo;

    public GameObject simpleInfoPrefab;
    public GameObject parent;

    public List<Vector3> place;

    void Start()
    {
        Monster m = new Monster();
        m.Initialize();
        PlayersMonsterList.Add(m);
        PlayersMonsterList.Add(m);
        EnemyMonsterList.Add(m);
        EnemyMonsterList.Add(m);
        EnemyMonsterList.Add(m);

        int i = 0;
        foreach (Monster monster in EnemyMonsterList)
        {
            GameObject simpleInfo = Instantiate(
                simpleInfoPrefab,
                parent.transform
            );
            simpleInfo.transform.localPosition = place[i++];
            SimpleInfoCotrol simpleInfoCotrol = simpleInfo.GetComponent<SimpleInfoCotrol>();
            simpleInfoCotrol.SetMonster(monster);
            if (i == 3) break;
        }
        i = 3;
        foreach (Monster monster in PlayersMonsterList)
        {
            GameObject simpleInfo = Instantiate(
                simpleInfoPrefab,
                parent.transform
            );
            simpleInfo.transform.localPosition = place[i++];
            SimpleInfoCotrol simpleInfoCotrol = simpleInfo.GetComponent<SimpleInfoCotrol>();
            simpleInfoCotrol.SetMonster(monster);
            if (i == 6) break;
        }
        MonsterInfo.SetActive(false);
    }

    public void OnToggleChange()
    {
        foreach (var toggle in toggleGroup.ActiveToggles())
        {
            switch(toggle.name)
            {
                case "InfoButton_Up":
                    MonsterInfo.SetActive(true);
                    break;
                case "SkillButton_Up":
                    MonsterInfo.SetActive(false);
                    break;
                case "BuffButton_Up":
                    MonsterInfo.SetActive(false);
                    break;

            }

        }
    }

    //[Range(0, 600)]
    //public int someValue; // 示例字段，您可以根据实际需求命名和使用


    public void MonsterInfoBunnton()
    {
        MonsterInfo.SetActive(!MonsterInfo.activeSelf);
    }
}
