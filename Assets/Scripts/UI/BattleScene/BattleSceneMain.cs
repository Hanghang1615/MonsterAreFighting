using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;
using static UnityEngine.EventSystems.EventTrigger;

public class BattleSceneMain : MonoBehaviour
{
    BattleState state;//战斗状态
    PageInUI currentPage;//当前页面
    List<Monster> PlayersMonsterList = new();
    List<Monster> EnemyMonsterList = new();
    Team playerTeam;
    Team enemyTeam;

    List<GameObject> SimpleInfoButtonList = new();

    Monster viewMonster;
    public TMP_Text monsterName;

    public ToggleGroup toggleGroup;//属性，技能，buff的切换按钮组

    public GameObject MonsterInfo;//属性
    public GameObject SkillInfo;//技能
    public GameObject BuffInfo;//buff

    public GameObject simpleInfoPrefab;//简易信息预制体
    public GameObject parent;//简易信息预制体父物体
    public List<Vector3> place;//简易信息预制体位置列表
    public GameObject ChooseTargetButtonPrefab;//选择目标按钮预制体
    public Button UseSkillButton;//使用技能按钮

    public GameObject ChooseEnemyTeam;//选择敌方队伍按钮
    public GameObject ChoosePlayerTeam;//选择我方队伍按钮

    public MonsterInfoCotrol monsterInfoCotrol;
    public BuffInfoCotrol buffInfoCotrol;
    public SkillInfoCotrol skillInfoCotrol;

    private List<GameObject> spawnedTargetButtons = new(); // 存储生成的目标按钮

    private Coroutine battleCoroutine; // 战斗流程协程引用
    void Start()
    {
        Test_InitializeMonsters();
        GenerateSimpleInfoUI();
        SetupDefaultView();
        AddTests();
        state = BattleState.ChooseSkill;

        battleCoroutine = StartCoroutine(BattleFlowCoroutine());
    }
    public void Update()
    {
        //仅玩家怪物且存活时可使用技能
        if (Input.GetKeyDown(KeyCode.F) && state == BattleState.ChooseSkill && currentPage == PageInUI.Skill && viewMonster != null && viewMonster.isPlayer && viewMonster.isAlive)
        {
            UsingSkillButtonOnClick();
        }
        if (Input.GetKeyDown(KeyCode.Escape) && state == BattleState.ChooseTarget)
        {
            CancelSkillSelection();
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            switch (currentPage)
            {
                case PageInUI.Info:
                    MonsterInfoRefreshButton();
                    break;
                case PageInUI.Buff:
                    BuffInfoRefreshButton();
                    break;
                case PageInUI.Skill:
                    SkillInfoRefreshButton();
                    break;
            }
        }
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Info_Q();
        }
        else if(Input.GetKeyDown(KeyCode.W))
        {
            Skill_W();
        }
        else if(Input.GetKeyDown(KeyCode.E))
        {
            Buff_E();
        }

        // 新增：实时检查战斗结束（处理技能/DEBUFF导致的即时死亡）
        if (state != BattleState.Victory && state != BattleState.Failure)
        {
            CheckBattleEndCondition();
        }

    }
    /// <summary>
    /// 战斗主流程协程（核心新增）
    /// </summary>
    private IEnumerator BattleFlowCoroutine()
    {
        // 战斗开始初始化
        state = BattleState.ChooseSkill;
        playerTeam.BattleStart();
        enemyTeam.BattleStart();
        TipsManager.Instance.ShowTips("-战斗开始-");
        yield return new WaitForSeconds(2f);

        // 回合循环
        while (true)
        {
            // ========== 玩家回合 ==========
            state = BattleState.ChooseSkill;
            TipsManager.Instance.ShowTips("-玩家回合开始-");
            playerTeam.RoundStart();

            if (CheckBattleEndCondition()) yield break; // 检查是否全灭

            // 等待玩家所有魔物行动完毕（已攻击/死亡）
            yield return new WaitUntil(() =>
                playerTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
            );

            if (CheckBattleEndCondition()) yield break;

            // 玩家回合结束
            TipsManager.Instance.ShowTips("-玩家回合结束-");
            playerTeam.RoundEnd();
            yield return new WaitForSeconds(1f);

            // ========== 敌人回合 ==========
            state = BattleState.EnemyTurn;
            TipsManager.Instance.ShowTips("-敌人回合开始-");
            enemyTeam.RoundStart();

            if (CheckBattleEndCondition()) yield break;

            // 敌人AI行动（待补充）
            // TODO: 敌人AI逻辑实现（如随机选择技能/目标、释放技能等）
            TipsManager.Instance.ShowTips("-敌人正在行动...-");
            // 等待敌人全部行动完毕（或玩家跳过）
            yield return new WaitUntil(() =>
                enemyTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
            );

            if (CheckBattleEndCondition()) yield break;

            // 敌人回合结束
            TipsManager.Instance.ShowTips("-敌人回合结束-");
            enemyTeam.RoundEnd();
            yield return new WaitForSeconds(1f);
        }
    }

    private void Test_InitializeMonsters()
    {
        Monster m1 = new Monster("怪物P1");
        Monster m2 = new Monster("怪物P2");
        Monster m3 = new Monster("怪物P3");
        Monster m4 = new Monster("怪物E4");
        Monster m5 = new Monster("怪物E5");
        Monster m6 = new Monster("怪物E6");
        playerTeam = new Team(m1, m2, m3);
        enemyTeam = new Team(m4, m5, m6);
        playerTeam.Initialize();
        enemyTeam.Initialize();
        playerTeam.other = enemyTeam;
        enemyTeam.other = playerTeam;
        playerTeam.ExecuteForAllMonsters((m) =>
        {
            m.isPlayer = true;
        });
        PlayersMonsterList.Add(m1);
        PlayersMonsterList.Add(m2);
        PlayersMonsterList.Add(m3);
        EnemyMonsterList.Add(m4);
        EnemyMonsterList.Add(m5);
        EnemyMonsterList.Add(m6);
    }
    private void AddTests()
    {
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Fire, 3);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Freezing);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Frostburn, 4);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Frostbite, 6);
        PlayersMonsterList[0].AddBuff(EnemyMonsterList[0], BuffType.Poison, 5);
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

        PlayersMonsterList[0].AddSkill(Skills.IceStormSkill);

        playerTeam.ExecuteForAllMonsters((m) => 
        {
            m.attack.baseValue *= 2.5f;
        });

    }
    private void GenerateSimpleInfoUI()
    {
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
                    if(!viewMonster.alreadyAttacked)
                        monsterName.text = $"{viewMonster.mName}:";
                    else
                        monsterName.text = $"*{viewMonster.mName}:";
                    UseSkillButton.interactable = false; // 敌方怪物不能通过UI使用技能
                    switch(currentPage)
                    {
                        case PageInUI.Info:
                            MonsterInfoRefreshButton();
                            break;
                        case PageInUI.Buff:
                            BuffInfoRefreshButton();
                            break;
                        case PageInUI.Skill:
                            SkillInfoRefreshButton();
                            break;  
                    }
                });
            }
            SimpleInfoButtonList.Add(simpleInfo);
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
                    if (!viewMonster.alreadyAttacked)
                        monsterName.text = $"{viewMonster.mName}:";
                    else
                        monsterName.text = $"*{viewMonster.mName}:";
                    UseSkillButton.interactable = viewMonster.isAlive;//仅存活的玩家怪物能通过UI使用技能
                    switch (currentPage)
                    {
                        case PageInUI.Info:
                            MonsterInfoRefreshButton();
                            break;
                        case PageInUI.Buff:
                            BuffInfoRefreshButton();
                            break;
                        case PageInUI.Skill:
                            SkillInfoRefreshButton();
                            break;
                    }
                });
            }
            SimpleInfoButtonList.Add(simpleInfo);
            if (i == 6) break;
        }
    }
    private void SetupDefaultView()
    {
        viewMonster = PlayersMonsterList[0];//默认查看第一个玩家怪物信息
        monsterName.text = $"{viewMonster.mName}:";
        monsterInfoCotrol.SetMonster(viewMonster);
        MonsterInfo.SetActive(false);
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(false);
        ChooseEnemyTeam.SetActive(false);
        ChoosePlayerTeam.SetActive(false);
    }
    public void OnToggleChange()
    {
        foreach (var toggle in toggleGroup.ActiveToggles())
        {
            switch(toggle.name)
            {
                case "InfoButton_Up":
                    Info_Q();
                    break;
                case "SkillButton_Up":
                    Skill_W();
                    break;
                case "BuffButton_Up":
                    Buff_E();
                    break;

            }
        }
    }

    /// <summary>
    /// 检查战斗结束条件（核心新增）
    /// </summary>
    private bool CheckBattleEndCondition()
    {
        bool playerAllDead = playerTeam.AllIsDead();
        bool enemyAllDead = enemyTeam.AllIsDead();

        if (playerAllDead)
        {
            // TODO: 玩家失败逻辑（弹出失败UI、战斗结算、返回主界面等）
            TipsManager.Instance.ShowTips("-玩家队伍全灭！战斗失败-");
            StopBattleCoroutine();
            return true;
        }

        if (enemyAllDead)
        {
            // TODO: 玩家胜利逻辑（弹出胜利UI、结算经验/奖励、进入下一关等）
            TipsManager.Instance.ShowTips("-敌人队伍全灭！战斗胜利-");
            StopBattleCoroutine();
            return true;
        }

        return false;
    }

    /// <summary>
    /// 停止战斗协程（新增）
    /// </summary>
    private void StopBattleCoroutine()
    {
        if (battleCoroutine != null)
        {
            StopCoroutine(battleCoroutine);
            battleCoroutine = null;
        }
        // 根据结果设置最终状态
        state = playerTeam.AllIsDead() ? BattleState.Failure : BattleState.Victory;
    }

    /// <summary>
    /// 取消技能选择（优化原有逻辑，新增独立方法）
    /// </summary>
    private void CancelSkillSelection()
    {
        state = BattleState.ChooseSkill;
        skillInfoCotrol.usingSkill = null;
        skillInfoCotrol.description.text = "";
        TipsManager.Instance.ShowTips("-已取消技能选择-");
        ClearTargetSelectionButtons();
        foreach (GameObject gameObject in SimpleInfoButtonList)
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
    }

    public void UsingSkillButtonOnClick()
    {
        if (state == BattleState.ChooseTarget || state == BattleState.EnemyTurn) return;
        if (skillInfoCotrol.usingSkill == null)
        {
            TipsManager.Instance.ShowTips("请先选择一个技能再使用！");
            return;
        }
        else
        {
            if (viewMonster.alreadyAttacked)
            {
                TipsManager.Instance.ShowTips("该怪物本回合已行动！\n无法再次使用技能！");
                return;
            }
            if (!viewMonster.isAlive)
            {
                TipsManager.Instance.ShowTips("该怪物已经死亡！");
                return;
            }
            else if (skillInfoCotrol.usingSkill.isPassive) 
            {
                TipsManager.Instance.ShowTips("被动技能无法主动使用！\n请选择其他技能！");
                return;
            }
            int skillMagicCost = skillInfoCotrol.usingSkill.magicExpend;
            // 对比当前魔物的魔力值是否足够
            if (viewMonster.magic < skillMagicCost)
            {
                TipsManager.Instance.ShowTips($"魔力值不足！\n需要：{skillMagicCost}  当前：{viewMonster.magic}");
                return;
            }

            state = BattleState.ChooseTarget;
            TipsManager.Instance.ShowTips("-请选择技能释放目标-\n（按Esc取消该技能释放）");

            foreach (GameObject gameObject in SimpleInfoButtonList)
            {
                gameObject.GetComponent<Button>().interactable = false;//选择目标时禁用按钮
            }

            if(skillInfoCotrol.usingSkill.skillType == SkillType.SingleBuff || skillInfoCotrol.usingSkill.skillType == SkillType.SingleAtk)
            {
                //只有单体技能才需要选择单体目标
                SpawnTargetSelectionButtons(); 
            }
            else
            {
                bool isAtk = skillInfoCotrol.usingSkill.skillType == SkillType.TeamAtk;
                if(isAtk)
                {
                    ChooseEnemyTeam.SetActive(true);
                    ChoosePlayerTeam.SetActive(false);
                }
                else
                {
                    ChooseEnemyTeam.SetActive(false);
                    ChoosePlayerTeam.SetActive(true);
                }
            }
        }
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
        skillInfoCotrol.usingSkill = null;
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

    // 生成选择目标按钮
    private void SpawnTargetSelectionButtons()
    {
        //先清除残留的目标按钮（避免重复生成）
        ClearTargetSelectionButtons();
        bool isAtk = skillInfoCotrol.usingSkill.skillType == SkillType.SingleAtk;

        if (isAtk)
        {
            //生成敌方目标按钮
            for (int j = 0; j < EnemyMonsterList.Count; j++)
            {
                Monster enemyTarget = EnemyMonsterList[j];

                GameObject targetBtn = Instantiate(ChooseTargetButtonPrefab, parent.transform);
                targetBtn.transform.localPosition = place[j]; // 敌方位置：place[0-2]
                if(!enemyTarget.isAlive)
                {
                    targetBtn.GetComponent<Button>().interactable = false;
                }
                spawnedTargetButtons.Add(targetBtn); // 存入列表管理
                Button btnComponent = targetBtn.GetComponent<Button>();
                if (btnComponent != null)
                {
                    btnComponent.onClick.AddListener(() =>
                    {
                        OnTargetButtonClicked(enemyTarget);
                    });
                }
            }
        }
        else
        {
            //生成己方目标按钮
            for (int j = 0; j < PlayersMonsterList.Count; j++)
            {
                Monster playerTarget = PlayersMonsterList[j];

                int placeIndex = j + 3; // 己方位置：place[3-5]
                GameObject targetBtn = Instantiate(ChooseTargetButtonPrefab, parent.transform);
                targetBtn.transform.localPosition = place[placeIndex];
                spawnedTargetButtons.Add(targetBtn); // 存入列表管理

                Button btnComponent = targetBtn.GetComponent<Button>();
                if (btnComponent != null)
                {
                    btnComponent.onClick.AddListener(() =>
                    {
                        OnTargetButtonClicked(playerTarget);
                    });
                }
            }
        }
    }

    // 目标按钮点击后统一执行的重置逻辑
    private void OnTargetButtonClicked(Monster targetMonster)
    {
        //执行技能
        viewMonster.UseSkill(skillInfoCotrol.usingSkill.skillTypeName, targetMonster);

        //技能使用后立即检查死亡（防止技能负面效果/反弹等导致即时死亡）
        if (CheckBattleEndCondition())
        {
            ClearTargetSelectionButtons();
            return;
        }

        //清除目标按钮
        ClearTargetSelectionButtons();
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoCotrol.usingSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAttacked)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";

        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    // 清除所有生成的目标选择按钮
    private void ClearTargetSelectionButtons()
    {
        if (spawnedTargetButtons == null || spawnedTargetButtons.Count == 0) return;

        // 销毁所有目标按钮
        foreach (var btn in spawnedTargetButtons)
        {
            if (btn != null)
            {
                Destroy(btn);
            }
        }
        // 清空列表
        spawnedTargetButtons.Clear();
    }

    public void ChooseEnemyTeamButtonOnClick()
    {
        viewMonster.UseSkill(skillInfoCotrol.usingSkill.skillTypeName, enemyTeam);
        if (CheckBattleEndCondition()) return;
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoCotrol.usingSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAttacked)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";
        ChooseEnemyTeam.SetActive(false);
        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    public void ChoosePlayerTeamButtonOnClick()
    {
        viewMonster.UseSkill(skillInfoCotrol.usingSkill.skillTypeName, playerTeam);
        if (CheckBattleEndCondition()) return;
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoCotrol.usingSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAttacked)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";
        ChoosePlayerTeam.SetActive(false);
        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    // 跳过敌方回合（测试用）
    public void SkipEnemyTurn_Test()
    {
        enemyTeam.ExecuteForAllMonsters((m) =>
        {
            m.alreadyAttacked = true;
        });
    }

    void Info_Q()
    {
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(false);
        MonsterInfo.SetActive(true);
        monsterInfoCotrol.ShowMonsterInfo();
        currentPage = PageInUI.Info;
    }

    void Skill_W()
    {
        MonsterInfo.SetActive(false);
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(true);
        skillInfoCotrol.ShowSkillInfo();
        currentPage = PageInUI.Skill;
    }

    void Buff_E()
    {
        MonsterInfo.SetActive(false);
        SkillInfo.SetActive(false);
        BuffInfo.SetActive(true);
        buffInfoCotrol.ShowBuffInfo();
        currentPage = PageInUI.Buff;
    }

    public void OnDestroy()
    {
        ClearTargetSelectionButtons();
    }
}

public enum BattleState
{
    ChooseSkill,
    ChooseTarget,
    EnemyTurn,
    Victory,
    Failure,
}

public enum PageInUI
{
    Info,
    Skill,
    Buff,
}
