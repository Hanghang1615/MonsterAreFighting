using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class BattleSceneMain : MonoBehaviour
{
    List<Monster> PlayersMonsterList = new();
    List<Monster> EnemyMonsterList = new();

    //List<Button> SimpleInfoButtonList = new();

    Monster viewMonster;
    public TMP_Text monsterName;

    public ToggleGroup toggleGroup;//属性，技能，buff的切换按钮组

    public GameObject MonsterInfo;//属性
    public GameObject SkillInfo;//技能
    public GameObject BuffInfo;//buff

    public GameObject simpleInfoPrefab;//简易信息预制体
    public GameObject parent;//简易信息预制体父物体
    public List<Vector3> place;//简易信息预制体位置列表

    public MonsterInfoCotrol monsterInfoCotrol;
    public BuffInfoCotrol buffInfoCotrol;
    public SkillInfoCotrol skillInfoCotrol;
    void Start()
    {
        #region 初始化
        Monster m1 = new Monster("怪物P1");
        Monster m2 = new Monster("怪物P2");
        Monster m3 = new Monster("怪物P3");
        Monster m4 = new Monster("怪物E4");
        Monster m5 = new Monster("怪物E5");
        Monster m6 = new Monster("怪物E6");
        Team team1 = new Team(m1, m2, m3);
        Team team2 = new Team(m4, m5, m6);
        team1.Initialize();
        team2.Initialize();

        PlayersMonsterList.Add(m1);
        PlayersMonsterList.Add(m2);
        PlayersMonsterList.Add(m3);
        EnemyMonsterList.Add(m4);
        EnemyMonsterList.Add(m5);
        EnemyMonsterList.Add(m6);
        #endregion
        #region 根据怪物列表生成简易信息UI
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
            Button infoButton = simpleInfo.GetComponent<Button>();
            if (infoButton != null)
            {
                //绑定点击事件：点击时将viewMonster设为当前怪物
                infoButton.onClick.AddListener(() =>
                {
                    viewMonster = simpleInfoCotrol.monster;
                    MonsterInfoRefreshButton();
                    BuffInfoRefreshButton();
                    SkillInfoRefreshButton();
                });
            }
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
            Button infoButton = simpleInfo.GetComponent<Button>();
            if (infoButton != null)
            {
                //绑定点击事件：点击时将viewMonster设为当前怪物
                infoButton.onClick.AddListener(() =>
                {
                    viewMonster = simpleInfoCotrol.monster;
                    MonsterInfoRefreshButton();
                    BuffInfoRefreshButton();
                    SkillInfoRefreshButton();
                });
            }
            if (i == 6) break;
        }
        #endregion
        viewMonster = PlayersMonsterList[0];//默认查看第一个玩家怪物信息
        monsterInfoCotrol.SetMonster(viewMonster);
        MonsterInfo.SetActive(false);
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(false);

        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Fire, 3);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Freezing);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Frostburn, 4);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Frostbite, 6);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Poison,5);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Electrify, 2);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Brokendefense);

        PlayersMonsterList[1].AddBuff(EnemyMonsterList[0], BuffType.IceShield);
        PlayersMonsterList[1].AddBuff(EnemyMonsterList[0], BuffType.Unlucky);

        PlayersMonsterList[2].AddSkill(Skills.MoreFreezing_Passive);
        PlayersMonsterList[2].AddSkill(Skills.DeepFreezeSkill);
        PlayersMonsterList[2].AddSkill(Skills.MoreFrostbite_Passive);
        PlayersMonsterList[2].AddSkill(Skills.IceShieldSkill);
        PlayersMonsterList[2].AddSkill(Skills.FireBallSkill);
        PlayersMonsterList[2].AddSkill(Skills.IceSpikeSkill);

        PlayersMonsterList[1].AddSkill(Skills.IceSpikeSkill);
        PlayersMonsterList[1].AddSkill(Skills.IceScorchSkill);

    }

    public void OnToggleChange()
    {
        foreach (var toggle in toggleGroup.ActiveToggles())
        {
            switch(toggle.name)
            {
                case "InfoButton_Up":
                    BuffInfo.SetActive(false);
                    SkillInfo.SetActive(false);
                    MonsterInfo.SetActive(true);
                    monsterInfoCotrol.ShowMonsterInfo();
                    break;
                case "SkillButton_Up":
                    MonsterInfo.SetActive(false);
                    BuffInfo.SetActive(false);
                    SkillInfo.SetActive(true);
                    skillInfoCotrol.ShowSkillInfo();
                    break;
                case "BuffButton_Up":
                    MonsterInfo.SetActive(false);
                    SkillInfo.SetActive(false);
                    BuffInfo.SetActive(true);
                    buffInfoCotrol.ShowBuffInfo();

                    break;

            }

        }
    }

    [Range(0, 500)]
    public int someValue; // 示例字段，您可以根据实际需求命名和使用

    public void Update()
    {
        PlayersMonsterList[0].health = someValue;

        monsterName.text = $"{viewMonster.mName}：";
    }

    public void BuffInfoRefreshButton()
    {
        buffInfoCotrol.SetMonster(viewMonster);
        buffInfoCotrol.ShowBuffInfo();
        buffInfoCotrol.description.text = "";
        Vector3 pos = buffInfoCotrol.ListScroll.localPosition;
        pos.y = (buffInfoCotrol.ViewPort.rect.height - buffInfoCotrol.ListScroll.rect.height) / 2f;
        buffInfoCotrol.ListScroll.localPosition = pos;
    }

    public void SkillInfoRefreshButton()
    {
        skillInfoCotrol.SetMonster(viewMonster);
        skillInfoCotrol.ShowSkillInfo();
        skillInfoCotrol.description.text = "";
        Vector3 pos = skillInfoCotrol.ListScroll.localPosition;
        pos.y = (skillInfoCotrol.ViewPort.rect.height - skillInfoCotrol.ListScroll.rect.height) / 2f;
        skillInfoCotrol.ListScroll.localPosition = pos;
    }

    public void MonsterInfoRefreshButton()
    {
        monsterInfoCotrol.SetMonster(viewMonster);
        monsterInfoCotrol.ShowMonsterInfo();
        Vector3 pos = monsterInfoCotrol.ListScroll.localPosition;
        pos.y = (monsterInfoCotrol.ViewPort.rect.height - monsterInfoCotrol.ListScroll.rect.height) / 2f;
        monsterInfoCotrol.ListScroll.localPosition = pos;
    }
}
