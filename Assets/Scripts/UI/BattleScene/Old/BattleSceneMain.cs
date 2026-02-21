/*
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;
using static UnityEngine.EventSystems.EventTrigger;

public class BattleSceneMain : MonoBehaviour
{
    public BattleState state;//战斗状态
    BattlePageInUI currentPage;//当前页面
    //List<Monster> PlayersMonsterList = new();
    List<Monster> EnemyMonsterList = new();
    //Team playerTeam;
    Team enemyTeam;

    List<GameObject> SimpleInfoButtonList = new();

    Monster viewMonster;
    public TMP_Text monsterName;
    public TMP_Text comboValue;

    public GameObject MonsterInfo;//属性
    public GameObject SkillInfo;//技能
    public GameObject BuffInfo;//buff
    public GameObject RelicInfo;//遗物

    public GameObject simpleInfoPrefab;//简易信息预制体
    public GameObject parent;//简易信息预制体父物体
    public List<Vector3> place;//简易信息预制体位置列表
    public GameObject ChooseTargetButtonPrefab;//选择目标按钮预制体
    public Button UseSkillButton;//使用技能按钮
    public GameObject levelUpBook;//升级界面
    public GameObject BattleBook;//战斗界面

    public GameObject ChooseEnemyTeam;//选择敌方队伍按钮
    public GameObject ChoosePlayerTeam;//选择我方队伍按钮

    public MonsterInfoCotrol monsterInfoCotrol;
    public BuffInfoCotrol buffInfoCotrol;
    public SkillInfoCotrol skillInfoCotrol;
    public RelicInfoCotrol relicInfoCotrol;
    public LevelUpView levelUpView;

    private List<GameObject> spawnedTargetButtons = new(); // 存储生成的目标按钮

    private Coroutine battleCoroutine; // 战斗流程协程引用
    void Start()
    {
        skillInfoCotrol.battleScene = this;
        levelUpBook.SetActive(false);
        Test_InitializeMonsters();
        GenerateSimpleInfoUI();
        SetupDefaultView();
        AddTests();
        state = BattleState.ChooseSkill;
        Info_Q();

        battleCoroutine = StartCoroutine(BattleFlowCoroutine());
    }
    public void Update()
    {
        //仅玩家怪物且存活时可使用技能
        if (Input.GetKeyDown(KeyCode.F) && state == BattleState.ChooseSkill && currentPage == BattlePageInUI.Skill && viewMonster != null && viewMonster.isPlayer && viewMonster.isAlive)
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
                case BattlePageInUI.Info:
                    MonsterInfoRefreshButton();
                    break;
                case BattlePageInUI.Buff:
                    BuffInfoRefreshButton();
                    break;
                case BattlePageInUI.Skill:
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
            Relic_E();
        }
        else if(Input.GetKeyDown(KeyCode.B))
        {
            Buff_B();
        }

        // 实时检查战斗结束（处理技能/DEBUFF导致的即时死亡）
        if (state != BattleState.Victory && state != BattleState.Failure)
        {
            CheckBattleEndCondition();
        }

    }
    /// <summary>
    /// 战斗主流程协程
    /// </summary>
    private IEnumerator BattleFlowCoroutine()
    {
        //Time.timeScale = 1f;
        // 战斗开始初始化
        state = BattleState.ChooseSkill;
        GameData.playerTeam.BattleStart();
        enemyTeam.BattleStart();
        TipsManager.Instance.ShowTips("-战斗开始-");
        yield return new WaitForSeconds(2f);

        // 回合循环
        while (true)
        {
            // ========== 玩家回合 ==========
            state = BattleState.ChooseSkill;
            TipsManager.Instance.ShowTips("-玩家回合开始-");
            UseSkillButton.interactable = true;
            GameData.playerTeam.RoundStart();
            comboValue.text = $"{GameData.playerTeam.combo}";
            if (CheckBattleEndCondition()) yield break; // 检查是否全灭

            // 等待玩家所有魔物行动完毕（已攻击/死亡）
            yield return new WaitUntil(() =>
                GameData.playerTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
            );

            if (CheckBattleEndCondition()) yield break;

            // 玩家回合结束
            TipsManager.Instance.ShowTips("-玩家回合结束-");
            GameData.playerTeam.RoundEnd();
            yield return new WaitForSeconds(2f);

            // ========== 敌人回合 ==========
            state = BattleState.EnemyTurn;
            TipsManager.Instance.ShowTips("-敌人回合开始-");
            UseSkillButton.interactable = false; // 敌方回合禁用使用技能按钮
            enemyTeam.RoundStart();

            if (CheckBattleEndCondition()) yield break;

            // 敌人AI行动
            int enemyNumber = enemyTeam.AliveMonsterCount;
            for (int i = 0; i < enemyNumber * 2; i++) 
            {

                yield return new WaitForSeconds(2.5f);
                EnemyRandomAction();
            }

            // 等待敌人全部行动完毕
            yield return new WaitUntil(() =>
                enemyTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
            );

            if (CheckBattleEndCondition()) yield break;

            // 敌人回合结束
            TipsManager.Instance.ShowTips("-敌人回合结束-");
            enemyTeam.RoundEnd();
            yield return new WaitForSeconds(2f);
        }
    }

    private void Test_InitializeMonsters()
    {
        Monster m4 = new Monster("怪物E4");
        Monster m5 = new Monster("怪物E5");
        Monster m6 = new Monster("怪物E6");
        //playerTeam = GameData.playerTeam;
        enemyTeam = new Team(m4, m5, m6);
        GameData.playerTeam.Init();
        enemyTeam.Init();
        enemyTeam.ExecuteForAllMonsters((m) =>
        {
            m.maxHealth.baseValue = 400;
            m.health = 400;
        });
        GameData.playerTeam.other = enemyTeam;
        enemyTeam.other = GameData.playerTeam;
        GameData.playerTeam.ExecuteForAllMonsters((m) =>
        {
            m.isPlayer = true;
        });
        BatchExecutor.Execute(EnemyMonsterList.Add, m4, m5, m6);
    }
    private void AddTests()
    {
        
        GameData.playerTeam.monsterList[0].resistances.Add(DamageType.Fire);
        GameData.playerTeam.monsterList[0].resistances.Add(DamageType.Physical);
        BatchExecutor.Execute(skill => GameData.playerTeam.monsterList[0].AddSkill(skill),
            Skills.IceBoltSkill, Skills.IceBoltSkill,
            Skills.IceScorchSkill, Skills.IceScorchSkill, Skills.IceScorchSkill,
            Skills.MoreFreezing_Passive,
            Skills.MoreFrostbite_Passive, Skills.MoreFrostbite_Passive
        );
        BatchExecutor.Execute(skill => GameData.playerTeam.monsterList[1].AddSkill(skill),
            Skills.FrostEssenceHealSkill, Skills.FrostEssenceHealSkill, Skills.FrostEssenceHealSkill,
            Skills.RegenHealSkill, Skills.RegenHealSkill,
            Skills.CritHeal_Passive, Skills.CritHeal_Passive, Skills.CritHeal_Passive,
            Skills.HealSurplus_Passive,
            Skills.IceShieldSkill,
            Skills.IceBoltSkill,
            Skills.LifeReverseSkill, Skills.LifeReverseSkill,
            Skills.RegenSpread_Passive,Skills.RegenSpread_Passive,Skills.RegenSpread_Passive
        );
        BatchExecutor.Execute(skill => GameData.playerTeam.monsterList[2].AddSkill(skill),
            Skills.IceStormSkill, Skills.IceStormSkill,
            Skills.IceSpikeSkill, Skills.IceSpikeSkill,
            Skills.IceBoltSkill,
            Skills.RegenHealSkill, Skills.RegenHealSkill,
            Skills.LifeReverseSkill, Skills.LifeReverseSkill,
            Skills.PowerfulFreeze_Passive, Skills.PowerfulFreeze_Passive
        );
        
        
        BatchExecutor.Execute(skill => EnemyMonsterList[0].AddSkill(skill),
            Skills.IceBoltSkill, Skills.IceBoltSkill,
            Skills.IceScorchSkill, Skills.IceScorchSkill, Skills.IceScorchSkill,
            Skills.MoreFrostbite_Passive
        );
        BatchExecutor.Execute(skill => EnemyMonsterList[1].AddSkill(skill),
            Skills.FrostEssenceHealSkill, Skills.FrostEssenceHealSkill, Skills.FrostEssenceHealSkill,
            Skills.RegenHealSkill, Skills.RegenHealSkill,
            Skills.CritHeal_Passive, Skills.CritHeal_Passive, Skills.CritHeal_Passive,
            Skills.HealSurplus_Passive,
            Skills.IceShieldSkill,
            Skills.IceBoltSkill,
            Skills.LifeReverseSkill, Skills.LifeReverseSkill
        );
        BatchExecutor.Execute(skill => EnemyMonsterList[2].AddSkill(skill),
            Skills.IceStormSkill, Skills.IceStormSkill,
            Skills.IceSpikeSkill, Skills.IceSpikeSkill,
            Skills.IceBoltSkill,
            Skills.RegenHealSkill, Skills.RegenHealSkill
        );
        
        enemyTeam.ExecuteForAllMonsters(m =>
        {
            m.maxHealth.baseValue = 5;
            m.health = 5;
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
                    if (!monster.isAlive)
                        monsterName.text = "×" + monster.mName + "×";
                    else if (!viewMonster.alreadyAction)
                        monsterName.text = $"{viewMonster.mName}:";
                    else
                        monsterName.text = $"*{viewMonster.mName}:";
                    UseSkillButton.interactable = false; // 敌方怪物不能通过UI使用技能
                    switch(currentPage)
                    {
                        case BattlePageInUI.Info:
                            MonsterInfoRefreshButton();
                            break;
                        case BattlePageInUI.Buff:
                            BuffInfoRefreshButton();
                            break;
                        case BattlePageInUI.Skill:
                            SkillInfoRefreshButton();
                            break;
                        case BattlePageInUI.Relic:
                            RelicInfoRefreshButton();
                            break;
                    }
                });
            }
            SimpleInfoButtonList.Add(simpleInfo);
            if (i == 3) break;
        }
        i = 3;
        foreach (Monster monster in GameData.playerTeam.monsterList)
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
                    if (!monster.isAlive)
                        monsterName.text = "×" + monster.mName + "×";
                    else if (!viewMonster.alreadyAction)
                        monsterName.text = $"{viewMonster.mName}:";
                    else
                        monsterName.text = $"*{viewMonster.mName}:";

                    UseSkillButton.interactable = (viewMonster.isAlive && state != BattleState.EnemyTurn);//仅存活的玩家怪物能通过UI使用技能
                    switch (currentPage)
                    {
                        case BattlePageInUI.Info:
                            MonsterInfoRefreshButton();
                            break;
                        case BattlePageInUI.Buff:
                            BuffInfoRefreshButton();
                            break;
                        case BattlePageInUI.Skill:
                            SkillInfoRefreshButton();
                            break;
                        case BattlePageInUI.Relic:
                            RelicInfoRefreshButton();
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
        viewMonster = GameData.playerTeam.monsterList[0];//默认查看第一个玩家怪物信息
        monsterName.text = $"{viewMonster.mName}:";
        comboValue.text = $"{0}";
        monsterInfoCotrol.SetMonster(viewMonster);
        MonsterInfo.SetActive(false);
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(false);
        ChooseEnemyTeam.SetActive(false);
        ChoosePlayerTeam.SetActive(false);
    }

    /// <summary>
    /// 检查战斗结束条件
    /// </summary>
    private bool CheckBattleEndCondition()
    {
        bool playerAllDead = GameData.playerTeam.AllIsDead();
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
            TipsManager.Instance.ShowTips($"-敌人队伍全灭！战斗胜利-\n全体经验+{GameData.CurrentFloor}!");
            GameData.playerTeam.ExecuteForAllMonsters(m =>
            {
                m.exp += (GameData.CurrentFloor);
            });
            levelUpView.Init(GameData.playerTeam.monsterList);
            BattleBook.SetActive(false);
            levelUpBook.SetActive(true);
            StopBattleCoroutine();
            return true;
        }

        return false;
    }

    /// <summary>
    /// 停止战斗协程
    /// </summary>
    private void StopBattleCoroutine()
    {
        if (battleCoroutine != null)
        {
            StopCoroutine(battleCoroutine);
            battleCoroutine = null;
        }
        // 根据结果设置最终状态
        state = GameData.playerTeam.AllIsDead() ? BattleState.Failure : BattleState.Victory;
    }

    /// <summary>
    /// 取消技能选择
    /// </summary>
    private void CancelSkillSelection()
    {
        state = BattleState.ChooseSkill;
        skillInfoCotrol.currentSkill = null;
        skillInfoCotrol.description.text = "";
        TipsManager.Instance.ShowTips("-已取消技能选择-");
        ClearTargetSelectionButtons();
        ChooseEnemyTeam.SetActive(false);
        ChoosePlayerTeam.SetActive(false);
        foreach (GameObject gameObject in SimpleInfoButtonList)
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
    }

    public void UsingSkillButtonOnClick()
    {
        Debug.Log(state);
        if (state == BattleState.ChooseTarget || state == BattleState.EnemyTurn) return;
        if (skillInfoCotrol.currentSkill == null)
        {
            TipsManager.Instance.ShowTips("请先选择一个技能再使用！");
            return;
        }
        else
        {
            if (viewMonster.alreadyAction)
            {
                TipsManager.Instance.ShowTips("该怪物本回合已行动！\n无法再次使用技能！");
                return;
            }
            if (!viewMonster.isAlive)
            {
                TipsManager.Instance.ShowTips("该怪物已经死亡！");
                return;
            }
            else if (skillInfoCotrol.currentSkill.isPassive) 
            {
                TipsManager.Instance.ShowTips("被动技能无法主动使用！\n请选择其他技能！");
                return;
            }
            else if(skillInfoCotrol.currentSkill.isExtraAction && viewMonster.alreadyExtraAction)
            {
                TipsManager.Instance.ShowTips("该怪物本回合已经进行过额外行动！\n请选择其他技能！");
                return;
            }
            int skillMagicCost = skillInfoCotrol.currentSkill.MagicExpend;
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

            if(skillInfoCotrol.currentSkill.skillType == SkillType.SingleBuff || skillInfoCotrol.currentSkill.skillType == SkillType.SingleAtk)
            {
                //只有单体技能才需要选择单体目标
                SpawnTargetSelectionButtons(); 
            }
            else
            {
                bool isAtk = skillInfoCotrol.currentSkill.skillType == SkillType.TeamAtk;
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
        skillInfoCotrol.currentSkill = null;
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

    public void RelicInfoRefreshButton()
    {
        relicInfoCotrol.SetMonster(viewMonster);
        relicInfoCotrol.ShowRelicInfo();
        relicInfoCotrol.currentRelic = null;
        relicInfoCotrol.description.text = "";
        Vector3 pos = relicInfoCotrol.ListScroll.localPosition;
        pos.y = (relicInfoCotrol.ViewPort.rect.height - relicInfoCotrol.ListScroll.rect.height) / 2f;
        relicInfoCotrol.ListScroll.localPosition = pos;
    }

    // 生成选择目标按钮
    private void SpawnTargetSelectionButtons()
    {
        //先清除残留的目标按钮（避免重复生成）
        ClearTargetSelectionButtons();
        bool isAtk = skillInfoCotrol.currentSkill.skillType == SkillType.SingleAtk;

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
            for (int j = 0; j < GameData.playerTeam.monsterList.Count; j++)
            {
                Monster playerTarget = GameData.playerTeam.monsterList[j];

                int placeIndex = j + 3; // 己方位置：place[3-5]
                GameObject targetBtn = Instantiate(ChooseTargetButtonPrefab, parent.transform);
                targetBtn.transform.localPosition = place[placeIndex];
                if (!playerTarget.isAlive)
                {
                    targetBtn.GetComponent<Button>().interactable = false;
                }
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
        viewMonster.UseSkill(skillInfoCotrol.currentSkill.skillTypeName, targetMonster);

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
        skillInfoCotrol.currentSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAction)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";

        comboValue.text = $"{GameData.playerTeam.combo}";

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
        viewMonster.UseSkill(skillInfoCotrol.currentSkill.skillTypeName, enemyTeam);
        if (CheckBattleEndCondition()) return;
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoCotrol.currentSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAction)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";

        comboValue.text = $"{GameData.playerTeam.combo}";
        ChooseEnemyTeam.SetActive(false);
        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    public void ChoosePlayerTeamButtonOnClick()
    {
        viewMonster.UseSkill(skillInfoCotrol.currentSkill.skillTypeName, GameData.playerTeam);
        if (CheckBattleEndCondition()) return;
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoCotrol.currentSkill = null;
        skillInfoCotrol.description.text = "";
        if (!viewMonster.alreadyAction)
            monsterName.text = $"{viewMonster.mName}:";
        else
            monsterName.text = $"*{viewMonster.mName}:";

        comboValue.text = $"{GameData.playerTeam.combo}";
        ChoosePlayerTeam.SetActive(false);
        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    public void Info_Q()
    {
        BuffInfo.SetActive(false);
        SkillInfo.SetActive(false);
        RelicInfo.SetActive(false);
        MonsterInfo.SetActive(true);
        monsterInfoCotrol.SetMonster(viewMonster);
        monsterInfoCotrol.ShowMonsterInfo();
        currentPage = BattlePageInUI.Info;
    }

    public void Skill_W()
    {
        MonsterInfo.SetActive(false);
        BuffInfo.SetActive(false);
        RelicInfo.SetActive(false);
        SkillInfo.SetActive(true);
        skillInfoCotrol.SetMonster(viewMonster);
        skillInfoCotrol.ShowSkillInfo();
        currentPage = BattlePageInUI.Skill;
    }

    public void Relic_E()
    {
        MonsterInfo.SetActive(false);
        SkillInfo.SetActive(false);
        BuffInfo.SetActive(false);
        RelicInfo.SetActive(true);
        relicInfoCotrol.SetMonster(viewMonster);
        relicInfoCotrol.ShowRelicInfo();
        currentPage = BattlePageInUI.Relic;
    }

    public void Buff_B()
    {
        MonsterInfo.SetActive(false);
        SkillInfo.SetActive(false);
        RelicInfo.SetActive(false);
        BuffInfo.SetActive(true);
        buffInfoCotrol.SetMonster(viewMonster);
        buffInfoCotrol.ShowBuffInfo();
        currentPage = BattlePageInUI.Buff;
    }

    /// <summary>
    /// 随机未行动敌人执行随机可执行技能（适配AI目标选择逻辑）
    /// 规则：单体伤害50%优先残血；单体增益按类型智能选择目标；群体技能直接释放
    /// </summary>
    private void EnemyRandomAction(Skill usableSkill = null)
    {
        // 1. 获取敌方随机未行动的存活攻击者
        Monster attacker = enemyTeam.GetRandomAliveUnattackedMonster();
        if (attacker == null)
        {
            Debug.Log("敌方已无未行动的存活怪物！");
            return;
        }

        // 2. 获取可用技能实例
        usableSkill ??= attacker.GetRandomUsableSkillInstance();
        bool actionSuccess = false;
        string actionTip = string.Empty;

        // 3. 按技能类型适配AI释放逻辑
        switch (usableSkill.skillType)
        {
            case SkillType.SingleAtk: // 单体伤害：50%优先玩家残血，50%随机
                {
                    List<Monster> playerAliveMonsters = GameData.playerTeam.GetMonsters(m => m.isAlive);
                    if (playerAliveMonsters.Count == 0)
                    {
                        Debug.Log("玩家方已无存活目标，单体攻击失败！");
                        return;
                    }

                    Monster target;
                    float attackRate = UnityEngine.Random.value;
                    if (attackRate < 0.5f)
                    {
                        // 50%概率：攻击玩家方血量最低者（按血量百分比排序）
                        target = playerAliveMonsters
                            .OrderBy(m => (float)m.health / m.maxHealth.ValueI())
                            .First();
                        actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                    }
                    else
                    {
                        // 50%概率：随机攻击玩家方存活目标
                        target = GameData.playerTeam.GetRandomMonster();
                        actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                    }

                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, target);
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }

            case SkillType.TeamAtk: // 群体伤害：直接对玩家全队释放
                {
                    if (GameData.playerTeam.AllIsDead())
                    {
                        Debug.Log("玩家方已全灭，群体攻击失败！");
                        return;
                    }

                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, GameData.playerTeam);
                    actionTip = actionSuccess
                        ? $"{attacker.mName} 对玩家全队使用了【{usableSkill.skillName}】！"
                        : string.Empty;
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }

            case SkillType.SingleBuff: // 单体增益：按AI类型智能选择目标
                {
                    List<Monster> allyCandidates = enemyTeam.GetMonsters(m => m.isAlive && !m.alreadyAction);
                    if (allyCandidates.Count == 0)
                    {
                        Debug.Log("敌方无可用增益目标，单体增益失败！");
                        return;
                    }

                    // 按BuffSkillTypeAI执行不同逻辑
                    bool needSwitchSkill = false;
                    Monster target = null;
                    switch (usableSkill.typeToAI)
                    {
                        case BuffSkillTypeAI.Cure: // 治疗：非满血则选残血，全满血则切换技能
                            {
                                // 检查是否有非满血队友
                                bool hasNotFullHealth = allyCandidates.Any(m => m.health < m.maxHealth.ValueI());
                                if (!hasNotFullHealth)
                                {
                                    Debug.Log("敌方队友均已满血，治疗技能无效，切换基础攻击！");
                                    needSwitchSkill = true;
                                    break;
                                }

                                // 选择血量最低者
                                target = allyCandidates
                                    .OrderBy(m => (float)m.health / m.maxHealth.ValueI())
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Shiled: // 加盾：选血量最低→护盾最低
                            {
                                // 先按血量百分比排序，再按护盾值排序
                                target = allyCandidates
                                    .OrderBy(m => (float)m.health / m.maxHealth.ValueI())
                                    .ThenBy(m => m.shield)
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Buff: // 普通增益：随机选择
                            {
                                target = allyCandidates[UnityEngine.Random.Range(0, allyCandidates.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.reMoveBuff: // 移除减益：选减益最多者，无则切换
                            {
                                // 计算每个队友的减益数量
                                var debuffCountDict = allyCandidates.ToDictionary(
                                    m => m,
                                    m => m.buffManager.CountBuff(isPositive: false) // 减益数量（isPositive=false）
                                );
                                int maxDebuffCount = debuffCountDict.Values.Max();

                                if (maxDebuffCount == 0)
                                {
                                    Debug.Log("敌方队友均无减益，移除减益技能无效，切换基础攻击！");
                                    needSwitchSkill = true;
                                    break;
                                }

                                // 选择减益最多的队友（多个则随机）
                                List<Monster> maxDebuffMonsters = debuffCountDict
                                    .Where(kv => kv.Value == maxDebuffCount)
                                    .Select(kv => kv.Key)
                                    .ToList();
                                target = maxDebuffMonsters[UnityEngine.Random.Range(0, maxDebuffMonsters.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Magic: // 魔力维护：选魔力最低者
                            {
                                // 检查是否有魔力未满的队友
                                bool hasNotFullMagic = allyCandidates.Any(m => m.magic < m.maxMagic.ValueI());

                                // 选择魔力最低者（按魔力百分比排序）
                                target = allyCandidates
                                    .OrderBy(m => (float)m.magic / m.maxMagic.ValueI())
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        default: // 其他类型：随机选择
                            {
                                target = allyCandidates[UnityEngine.Random.Range(0, allyCandidates.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }
                    }

                    // 需切换技能时，重新执行一次基础攻击行动
                    if (needSwitchSkill)
                    {
                        EnemyRandomAction(attacker.SkillList.Find(s => s.skillTypeName == Skills.NormalAttack));
                        return;
                    }

                    // 执行技能
                    if (target != null)
                    {
                        actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, target);
                        if (!actionSuccess)
                            Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    }
                    break;
                }

            case SkillType.TeamBuff: // 群体增益：直接对敌方全队释放
                {
                    if (enemyTeam.AllIsDead())
                    {
                        Debug.Log("敌方已全灭，群体增益失败！");
                        return;
                    }

                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, enemyTeam);
                    actionTip = actionSuccess
                        ? $"{attacker.mName} 对友方全队使用了【{usableSkill.skillName}】！"
                        : string.Empty;
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }
        }

        // 仅显示玩家可见的使用提示（失败信息已通过Debug输出）
        if (!string.IsNullOrEmpty(actionTip))
        {
            TipsManager.Instance.ShowTips(actionTip);
        }
    }

    public void LevelUpViewCloseButtonOnClick()
    {
        SceneManager.LoadScene("LevelMapScene");
    }

    public void OnDestroy()
    {
        ClearTargetSelectionButtons();
    }
}

*/