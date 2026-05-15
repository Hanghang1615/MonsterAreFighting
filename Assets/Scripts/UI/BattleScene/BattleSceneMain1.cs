using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleSceneMain1 : MonoBehaviour
{
    private bool onClick = false;
    private bool Win_OnlyTest = false;//胜利测试开关,开启后直接获胜

    private bool ChooseEnemyTeamLock = false;//选择敌方队伍锁，开启后无法选择敌方队伍

    public BattleState state;//战斗状态
    public BattlePageInUI currentPage;//当前页面

    Monster viewMonster;
    Team enemyTeam;
    List<Monster> EnemyMonsterList = new();

    public SkillInfoPageControl skillInfoPageControl;
    public BuffInfoPageControl buffInfoPageControl;
    public RelicInfoPageControl relicInfoPageControl;

    private Coroutine battleCoroutine; // 战斗流程协程引用
    private bool isVictoryRewardGiven = false;//标记是否已发放胜利奖励

    public GameObject MonsterInfoPage;//属性页面
    public GameObject SkillInfoPage;//技能页面
    public GameObject BuffInfoPage;//buff页面
    public GameObject RelicInfoPage;//遗物页面
    public GameObject DescribePage;//描述页面
    public RectTransform skillButton;//技能按钮
    public RectTransform relicButton;//遗物按钮
    public RectTransform buffButton;//buff按钮

    public RectTransform TipsManger;//提示文本

    public Button UseSkillButton;//使用技能按钮

    public GameObject simpleInfoPrefab;//简易信息预制体
    public GameObject parent;//简易信息预制体父物体
    public List<RectTransform> position;//简易信息预制体位置列表
    List<GameObject> SimpleInfoButtonList = new();//简易信息预制体列表
    private Dictionary<Monster, Vector2> monsterPosition = new();
    private Dictionary<Monster, GameObject> monsterGameObject = new();

    public GameObject ChooseTargetButtonPrefab;//选择目标按钮预制体
    private List<GameObject> spawnedTargetButtons = new(); // 存储生成的目标按钮

    public TMP_Text viewMonsterName;//属性页面怪物名称文本
    public List<TMP_Text> infoList = new();//属性页面文本列表

    public GameObject ChooseEnemyTeam;//选择敌方队伍按钮
    public GameObject ChoosePlayerTeam;//选择我方队伍按钮

    public TMP_Text comboValue;//连击数文本
    public TMP_Text roundNumberValue;//回合数文本
    int roundNumber = 1;//当前回合数

    public LevelUpView levelUpView;//升级界面控制
    public GameObject levelUpBook;//升级界面

    public GameObject GameOverView;//失败界面
    public GameObject VictoryView;//胜利界面
    public GameObject RegenerationView;//回血界面
    public TMP_Text reviveCountdownText;   // 倒计时文本
    public TMP_Text revivePressCountText;  // 按空格次数文本

    public GameObject OnlyTestButtonGO;//作弊按钮
    public GameObject OnlyTestButtonGO1;//跳过回合按钮
    bool isGameOver = false;//是否游戏结束


    private bool _hasUsedReviveChance = false;//是否用过一次复活机会
    private bool _isInReviveWindow = false;//是否处于5秒复活窗口
    private Coroutine _reviveWindowCoroutine;//复活窗口协程
    private float _reviveRemainingTime; //复活倒计时剩余时间
    private int _revivePressCount = 0;  //空格按了多少次
    void Start()
    {
        OnlyTestButtonGO.SetActive(GameData.OnlyTestMode);
        OnlyTestButtonGO1.SetActive(GameData.OnlyTestMode);
        foreach (var monster in GameData.playerTeam.monsterList)
        {
            monster.isPlayer = true;
        }
        isGameOver = false;
        InitializeMonsters();
        GenerateSimpleInfoUI();
        MonsterInfoPage.SetActive(false);
        HideAll();
        AddTests();

        battleCoroutine = StartCoroutine(BattleFlowCoroutine());
    }

    void Update()
    {
        if (_isInReviveWindow && Input.GetKeyDown(KeyCode.Space))
        {
            ReviveTeam();
        }

        if (!isGameOver)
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

            if (viewMonster != null)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    switch (currentPage)
                    {
                        case BattlePageInUI.Skill:
                            Skill_Q();
                            break;
                        case BattlePageInUI.Relic:
                            Relic_W();
                            break;
                        case BattlePageInUI.Buff:
                            Buff_E();
                            break;
                    }
                }

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    Skill_Q();
                }
                else if (Input.GetKeyDown(KeyCode.W))
                {
                    Relic_W();
                }
                else if (Input.GetKeyDown(KeyCode.E))
                {
                    Buff_E();
                }
            }
            // 实时检查战斗结束（处理技能/DEBUFF导致的即时死亡）
            if (state != BattleState.Victory && state != BattleState.Failure)
            {
                CheckBattleEndCondition();
            }
        }


    }
    private void AddTests()
    {
        //GameData.playerTeam.ExecuteForAllMonsters(m => m.Hurt(null, new(150, DamageType.None), false));
    }
    private void InitializeMonsters()
    {
        if (!GameData.nextLevelisBoos)
        {
            EnemyMonsterList = GameData.GetRandomEnemys(GameData.playerTeam.monsterList.Count, 0);
            enemyTeam = new Team(EnemyMonsterList.ToArray());
        }
        else
        {
            //Boss关卡：
            EnemyMonsterList = new()
            {
                MonsterFactory.CreateMonster(MonsterType.MourningWood)
            };
            enemyTeam = new Team(EnemyMonsterList.ToArray());
        }


        GameData.playerTeam.other = enemyTeam;
        enemyTeam.other = GameData.playerTeam;

        GameData.playerTeam.Init();
        enemyTeam.Init();

        if(!GameData.nextLevelisBoos)
        {
            switch (GameData.CurrentFloor)
            {
                case 1://第一层
                       //什么都不做
                    break;
                case 2://第二层
                    switch (GameData.gameMode)
                    {
                        case GameMode.Normal:
                            //每个敌人多获取1个随机可用技能
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(1);
                                enemy.AddSkill(skills[0]);
                            });
                            break;
                        case GameMode.Hard:
                            //每个敌人多获取2个随机可用技能
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(2);
                                enemy.AddSkill(skills[0]);
                                enemy.AddSkill(skills[1]);
                            });
                            break;
                        case GameMode.NIGHTMARE:
                            //每个敌人多获取2个随机可用技能，且其中一个技能是2级
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(2);
                                enemy.AddSkill(skills[0], 2);
                                enemy.AddSkill(skills[1]);
                            });
                            break;
                    }
                    break;
                default://第三层
                    switch (GameData.gameMode)
                    {
                        case GameMode.Normal:
                            //每个敌人多获取2个随机可用技能
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(2);
                                enemy.AddSkill(skills[0]);
                                enemy.AddSkill(skills[1]);
                            });
                            break;
                        case GameMode.Hard:
                            //每个敌人多获取2个随机可用技能，且其中一个技能是2级
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(2);
                                enemy.AddSkill(skills[0], 2);
                                enemy.AddSkill(skills[1]);
                            });
                            break;
                        case GameMode.NIGHTMARE:
                            //每个敌人多获取3个随机可用技能，且其中2个技能是2级
                            enemyTeam.ExecuteForAllMonsters(enemy =>
                            {
                                List<Skills> skills = enemy.GetRandomSkills(3);
                                enemy.AddSkill(skills[0], 2);
                                enemy.AddSkill(skills[1], 2);
                                enemy.AddSkill(skills[2]);
                            });
                            break;
                    }
                    break;
            }
            float HPRate = -0.2f;
            string temKey = "key";
            enemyTeam.ExecuteForAllMonsters(enemy =>
            {
                switch (GameData.gameMode)
                {
                    case GameMode.Normal:
                        enemy.maxHealth.AddAdditive(temKey, AdditiveType.Multi, HPRate + 0.04f * LevelMapSceneMain.LevelIndex);
                        enemy.health = enemy.maxHealth.ValueI();
                        break;
                    case GameMode.Hard:
                        enemy.maxHealth.AddAdditive(temKey, AdditiveType.Multi, HPRate + 0.1f + 0.05f * LevelMapSceneMain.LevelIndex);
                        enemy.health = enemy.maxHealth.ValueI();
                        break;
                    case GameMode.NIGHTMARE:
                        enemy.maxHealth.AddAdditive(temKey, AdditiveType.Multi, HPRate + 0.2f + 0.05f * LevelMapSceneMain.LevelIndex);
                        enemy.health = enemy.maxHealth.ValueI();
                        enemy.attack.AddAdditive(temKey, AdditiveType.PreAdd, LevelMapSceneMain.LevelIndex - 1);
                        break;
                }
            });
        }
        else
        {
            //Boss关卡：
            string temKey = "key";
            enemyTeam.ExecuteForAllMonsters(enemy =>
            {
                switch (GameData.gameMode)
                {
                    case GameMode.Normal:
                        //什么都不做
                        break;
                    case GameMode.Hard:
                        //Boss血量增加100
                        enemy.maxHealth.AddAdditive(temKey, AdditiveType.PostAdd, 100);
                        enemy.health = enemy.maxHealth.ValueI();
                        enemy.attack.AddAdditive(temKey, AdditiveType.PreAdd, 5);
                        break;
                    case GameMode.NIGHTMARE:
                        //Boss血量增加200，攻击增加10
                        enemy.maxHealth.AddAdditive(temKey, AdditiveType.PostAdd, 200);
                        enemy.health = enemy.maxHealth.ValueI();
                        enemy.attack.AddAdditive(temKey, AdditiveType.PreAdd, 10);
                        break;
                }
            });
        }
    }

    private void HideAll()
    {
        DescribePage.SetActive(false);
        SkillInfoPage.SetActive(false);
        skillInfoPageControl.currentSkill = null;
        BuffInfoPage.SetActive(false);
        RelicInfoPage.SetActive(false);
        skillButton.localScale = Vector3.one;
        skillButton.anchoredPosition = new Vector2(123f, skillButton.anchoredPosition.y);
        relicButton.localScale = Vector3.one;
        relicButton.anchoredPosition = new Vector2(123f, relicButton.anchoredPosition.y);
        buffButton.localScale = Vector3.one;
        buffButton.anchoredPosition = new Vector2(123f, buffButton.anchoredPosition.y);
        GameOverView.SetActive(false);
        VictoryView.SetActive(false);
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
            simpleInfo.transform.localPosition = position[i++].localPosition;

            SimpleMonsterInfo monsterInfoCotrol = simpleInfo.GetComponent<SimpleMonsterInfo>();
            monsterInfoCotrol.SetMonster(monster);
            Button infoButton = simpleInfo.GetComponent<Button>();
            if (infoButton != null)
            {
                //绑定点击事件：点击时将viewMonster设为当前怪物
                infoButton.onClick.AddListener(() =>
                {
                    MonsterInfoPage.SetActive(true);
                    bool flag = viewMonster == monsterInfoCotrol.monster;
                    if (viewMonster == null || !flag)
                    {
                        HideAll();
                    }
                    viewMonster = monsterInfoCotrol.monster;
                    UseSkillButton.interactable = false; // 敌方怪物不能通过UI使用技能
                    if (flag)
                    {
                        switch (currentPage)
                        {
                            case BattlePageInUI.Skill:
                                Skill_Q();
                                break;
                            case BattlePageInUI.Relic:
                                Relic_W();
                                break;
                            case BattlePageInUI.Buff:
                                Buff_E();
                                break;
                        }
                    }
                    ShowMonsterInfo();
                });
            }
            SimpleInfoButtonList.Add(simpleInfo);
            monster.monsterGO = simpleInfo;
            monsterPosition.Add(monster, position[i - 1].localPosition);
            monsterGameObject.Add(monster, simpleInfo);
            if (i == 3) break;
        }
        i = 3;
        foreach (Monster monster in GameData.playerTeam.monsterList)
        {
            GameObject simpleInfo = Instantiate(
                simpleInfoPrefab,
                parent.transform
            );
            simpleInfo.transform.localPosition = position[i++].localPosition;

            SimpleMonsterInfo monsterInfoCotrol = simpleInfo.GetComponent<SimpleMonsterInfo>();
            monsterInfoCotrol.SetMonster(monster);
            Button infoButton = simpleInfo.GetComponent<Button>();
            if (infoButton != null)
            {
                //绑定点击事件：点击时将viewMonster设为当前怪物
                infoButton.onClick.AddListener(() =>
                {
                    MonsterInfoPage.SetActive(true);
                    bool flag = viewMonster == monsterInfoCotrol.monster;
                    if (viewMonster == null || !flag)
                    {
                        HideAll();
                    }
                    viewMonster = monsterInfoCotrol.monster;
                    UseSkillButton.interactable = (viewMonster.isAlive && state != BattleState.EnemyTurn);//仅存活的玩家怪物能通过UI使用技能
                    if (flag)
                    {
                        switch (currentPage)
                        {
                            case BattlePageInUI.Skill:
                                Skill_Q();
                                break;
                            case BattlePageInUI.Relic:
                                Relic_W();
                                break;
                            case BattlePageInUI.Buff:
                                Buff_E();
                                break;
                        }
                    }
                    ShowMonsterInfo();
                });
            }
            SimpleInfoButtonList.Add(simpleInfo);
            monster.monsterGO = simpleInfo;
            monsterPosition.Add(monster, position[i - 1].localPosition);
            monsterGameObject.Add(monster, simpleInfo);
            if (i == 6) break;
        }

    }

    /// <summary>
    /// 战斗主流程协程
    /// </summary>
    private IEnumerator BattleFlowCoroutine()
    {
        // 战斗开始初始化
        state = BattleState.ChooseSkill;
        GameData.playerTeam.BattleStart();
        enemyTeam.BattleStart();
        TipsManager.Instance.ShowTips("-战斗开始-");
        roundNumber = 1;
        roundNumberValue.text = $"{roundNumber}";
        yield return new WaitForSeconds(2f);

        bool playerFirst = GameData.gameMode switch
        {
            GameMode.Normal => true,                                //普通模式玩家先手
            GameMode.Hard => UnityEngine.Random.value > 0.1,        //困难模式90%玩家先手，10%敌人先手
            GameMode.NIGHTMARE => UnityEngine.Random.value > 0.3,   //噩梦模式70%玩家先手，30%敌人先手
            _ => true
        };

        if(GameData.nextLevelisBoos) playerFirst = true;            //Boss关卡强制玩家先手
        //playerFirst = true;
        if (playerFirst)
        {
            //回合循环
            while (true)
            {
                //玩家回合
                state = BattleState.ChooseSkill;
                TipsManager.Instance.ShowTips("-玩家回合开始-");
                UseSkillButton.interactable = true;
                GameData.playerTeam.RoundStart();
                comboValue.text = $"{GameData.playerTeam.combo}";
                if (CheckBattleEndCondition()) yield break; //检查是否全灭

                if (roundNumber >= 10)
                {
                    GameData.playerTeam.ExecuteForAllMonsters(m => m.attack.AddAdditive("RoundLimit", AdditiveType.Multi, 0.1f));
                }

                //等待玩家所有魔物行动完毕（已攻击/死亡）
                yield return new WaitUntil(() =>
                    GameData.playerTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
                );

                if (CheckBattleEndCondition()) yield break;

                //玩家回合结束
                TipsManager.Instance.ShowTips("-玩家回合结束-");
                GameData.playerTeam.RoundEnd();
                yield return new WaitForSeconds(2f);

                //敌人回合
                state = BattleState.EnemyTurn;
                TipsManager.Instance.ShowTips("-敌人回合开始-");
                UseSkillButton.interactable = false; //敌方回合禁用使用技能按钮
                enemyTeam.RoundStart();

                if (CheckBattleEndCondition()) yield break;

                if (roundNumber >= 10)
                {
                    enemyTeam.ExecuteForAllMonsters(m => m.attack.AddAdditive("RoundLimit", AdditiveType.Multi, 0.1f));
                }

                //敌人AI行动
                if (!GameData.nextLevelisBoos)
                {
                    int enemyNumber = enemyTeam.AliveMonsterCount;
                    for (int i = 0; i < enemyNumber * 2; i++)
                    {

                        yield return new WaitForSeconds(2f);
                        yield return EnemyRandomAction();
                    }
                }
                else
                {
                    //Boss关卡：
                    yield return BossRandomAction();
                }

                //等待敌人全部行动完毕
                yield return new WaitUntil(() =>
                    enemyTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
                );

                if (CheckBattleEndCondition()) yield break;

                //敌人回合结束
                TipsManager.Instance.ShowTips("-敌人回合结束-");
                enemyTeam.RoundEnd();

                roundNumber++;
                roundNumberValue.text = $"{roundNumber}";

                yield return new WaitForSeconds(0.8f);
            }
        }
        else
        {
            //回合循环
            while (true)
            {
                //敌人回合
                state = BattleState.EnemyTurn;
                TipsManager.Instance.ShowTips("-敌人回合开始-");
                UseSkillButton.interactable = false; //敌方回合禁用使用技能按钮
                enemyTeam.RoundStart();

                if (CheckBattleEndCondition()) yield break;

                if (roundNumber >= 10)
                {
                    enemyTeam.ExecuteForAllMonsters(m => m.attack.AddAdditive("RoundLimit", AdditiveType.Multi, 0.1f));
                }

                //敌人AI行动
                if (!GameData.nextLevelisBoos)
                {
                    int enemyNumber = enemyTeam.AliveMonsterCount;
                    for (int i = 0; i < enemyNumber * 2; i++)
                    {

                        yield return new WaitForSeconds(2f);
                        yield return EnemyRandomAction();
                    }
                }
                else
                {
                    //Boss关卡：
                    yield return BossRandomAction();
                }

                //等待敌人全部行动完毕
                yield return new WaitUntil(() =>
                    enemyTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
                );

                if (CheckBattleEndCondition()) yield break;

                //敌人回合结束
                TipsManager.Instance.ShowTips("-敌人回合结束-");
                enemyTeam.RoundEnd();

                yield return new WaitForSeconds(0.8f);

                //玩家回合
                state = BattleState.ChooseSkill;
                TipsManager.Instance.ShowTips("-玩家回合开始-");
                UseSkillButton.interactable = true;
                GameData.playerTeam.RoundStart();
                comboValue.text = $"{GameData.playerTeam.combo}";
                if (CheckBattleEndCondition()) yield break; //检查是否全灭

                if (roundNumber >= 15)
                {
                    GameData.playerTeam.ExecuteForAllMonsters(m => m.attack.AddAdditive("RoundLimit", AdditiveType.Multi, 0.1f));
                }

                //等待玩家所有魔物行动完毕（已攻击/死亡）
                yield return new WaitUntil(() =>
                    GameData.playerTeam.AllIsAlreadyAttacked() || CheckBattleEndCondition()
                );

                if (CheckBattleEndCondition()) yield break;

                //玩家回合结束
                TipsManager.Instance.ShowTips("-玩家回合结束-");
                GameData.playerTeam.RoundEnd();

                roundNumber++;
                roundNumberValue.text = $"{roundNumber}";
                yield return new WaitForSeconds(2f);
            }
        }
            
    }

    public void Skill_Q()
    {
        BuffInfoPage.SetActive(false);
        RelicInfoPage.SetActive(false);
        SkillInfoPage.SetActive(true);
        skillButton.localScale = Vector3.one * 1.2f;
        skillButton.anchoredPosition = new Vector2(127f, skillButton.anchoredPosition.y);
        relicButton.localScale = Vector3.one;
        relicButton.anchoredPosition = new Vector2(123f, relicButton.anchoredPosition.y);
        buffButton.localScale = Vector3.one;
        buffButton.anchoredPosition = new Vector2(123f, buffButton.anchoredPosition.y);

        skillInfoPageControl.SetMonster(viewMonster);
        skillInfoPageControl.ShowSkillInfo();
        currentPage = BattlePageInUI.Skill;
    }

    public void Relic_W()
    {
        SkillInfoPage.SetActive(false);
        BuffInfoPage.SetActive(false);
        RelicInfoPage.SetActive(true);
        relicButton.localScale = Vector3.one * 1.2f;
        relicButton.anchoredPosition = new Vector2(127f, relicButton.anchoredPosition.y);
        skillButton.localScale = Vector3.one;
        skillButton.anchoredPosition = new Vector2(123f, skillButton.anchoredPosition.y);
        buffButton.localScale = Vector3.one;
        buffButton.anchoredPosition = new Vector2(123f, buffButton.anchoredPosition.y);

        relicInfoPageControl.SetMonster(viewMonster);
        relicInfoPageControl.ShowRelicInfo();
        currentPage = BattlePageInUI.Relic;
    }

    public void Buff_E()
    {
        SkillInfoPage.SetActive(false);
        RelicInfoPage.SetActive(false);
        BuffInfoPage.SetActive(true);
        buffButton.localScale = Vector3.one * 1.2f;
        buffButton.anchoredPosition = new Vector2(127f, buffButton.anchoredPosition.y);
        skillButton.localScale = Vector3.one;
        skillButton.anchoredPosition = new Vector2(123f, skillButton.anchoredPosition.y);
        relicButton.localScale = Vector3.one;
        relicButton.anchoredPosition = new Vector2(123f, relicButton.anchoredPosition.y);

        buffInfoPageControl.SetMonster(viewMonster);
        buffInfoPageControl.ShowBuffInfo();
        currentPage = BattlePageInUI.Buff;
    }

    /// <summary>
    /// 随机未行动敌人执行随机可执行技能（适配AI目标选择逻辑）
    /// 规则：单体伤害50%优先残血；单体增益按类型智能选择目标；群体技能直接释放
    /// </summary>
    private IEnumerator EnemyRandomAction(Skill usableSkill = null)
    {

        //获取敌方随机未行动的存活攻击者
        Monster attacker = enemyTeam.GetRandomAliveUnattackedMonster();
        if (attacker == null)
        {
            Debug.Log("敌方已无未行动的存活怪物！");
            yield break;
        }

        //获取可用技能实例
        usableSkill ??= attacker.GetRandomUsableSkillInstance();
        bool actionSuccess = false;
        string actionTip = string.Empty;

        //按技能类型适配AI释放逻辑
        switch (usableSkill.skillType)
        {
            case SkillType.SingleAtk: //单体伤害：
                {
                    List<Monster> playerAliveMonsters = GameData.playerTeam.GetMonsters(m => m.isAlive);
                    if (playerAliveMonsters.Count == 0)
                    {
                        Debug.Log("玩家方已无存活目标，单体攻击失败！");
                        yield break;
                    }

                    Monster target;
                    float attackRate = UnityEngine.Random.value;
                    if (GameData.gameMode == GameMode.NIGHTMARE)
                    {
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
                    }
                    else
                    {
                        // 普通/困难模式：直接随机攻击玩家方存活目标
                        target = GameData.playerTeam.GetRandomMonster();
                        actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                    }



                    yield return MoveTo(monsterGameObject[attacker], monsterPosition[target]);
                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, target);
                    yield return MoveTo(monsterGameObject[attacker], monsterPosition[attacker]);
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }

            case SkillType.TeamAtk: //群体伤害：直接对玩家全队释放
                {
                    if (GameData.playerTeam.AllIsDead())
                    {
                        Debug.Log("玩家方已全灭，群体攻击失败！");
                        yield break;
                    }
                    yield return MoveTo(monsterGameObject[attacker], new Vector2(0, -150f));
                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, GameData.playerTeam);
                    yield return MoveTo(monsterGameObject[attacker], monsterPosition[attacker]);
                    actionTip = actionSuccess
                        ? $"{attacker.mName} 对玩家全队使用了【{usableSkill.skillName}】！"
                        : string.Empty;
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }

            case SkillType.SingleBuff: //单体增益：按AI类型智能选择目标
                {
                    List<Monster> allyCandidates = enemyTeam.GetMonsters(m => m.isAlive && !m.alreadyAction);
                    if (allyCandidates.Count == 0)
                    {
                        Debug.Log("敌方无可用增益目标，单体增益失败！");
                        yield break;
                    }

                    //按BuffSkillTypeAI执行不同逻辑
                    bool needSwitchSkill = false;
                    Monster target = null;
                    switch (usableSkill.typeToAI)
                    {
                        case BuffSkillTypeAI.Cure: //治疗：非满血则选残血，全满血则切换技能
                            {
                                //检查是否有非满血队友
                                bool hasNotFullHealth = allyCandidates.Any(m => m.health < m.maxHealth.ValueI());
                                if (!hasNotFullHealth)
                                {
                                    Debug.Log("敌方队友均已满血，治疗技能无效，切换基础攻击！");
                                    needSwitchSkill = true;
                                    break;
                                }

                                //选择血量最低者
                                target = allyCandidates
                                    .OrderBy(m => (float)m.health / m.maxHealth.ValueI())
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Shiled: //加盾：选血量最低或护盾最低
                            {
                                //先按血量百分比排序，再按护盾值排序
                                target = allyCandidates
                                    .OrderBy(m => (float)m.health / m.maxHealth.ValueI())
                                    .ThenBy(m => m.shield)
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Buff: //普通增益：随机选择
                            {
                                target = allyCandidates[UnityEngine.Random.Range(0, allyCandidates.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.reMoveBuff: //移除减益：选减益最多者，无则切换
                            {
                                //计算每个队友的减益数量
                                var debuffCountDict = allyCandidates.ToDictionary(
                                    m => m,
                                    m => m.buffManager.CountBuff(isPositive: false) //减益数量（isPositive=false）
                                );
                                int maxDebuffCount = debuffCountDict.Values.Max();

                                if (maxDebuffCount == 0)
                                {
                                    Debug.Log("敌方队友均无减益，移除减益技能无效，切换基础攻击！");
                                    needSwitchSkill = true;
                                    break;
                                }

                                //选择减益最多的队友（多个则随机）
                                List<Monster> maxDebuffMonsters = debuffCountDict
                                    .Where(kv => kv.Value == maxDebuffCount)
                                    .Select(kv => kv.Key)
                                    .ToList();
                                target = maxDebuffMonsters[UnityEngine.Random.Range(0, maxDebuffMonsters.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        case BuffSkillTypeAI.Magic: //魔力维护：选魔力最低者
                            {
                                //检查是否有魔力未满的队友
                                bool hasNotFullMagic = allyCandidates.Any(m => m.magic < m.maxMagic.ValueI());

                                //选择魔力最低者（按魔力百分比排序）
                                target = allyCandidates
                                    .OrderBy(m => (float)m.magic / m.maxMagic.ValueI())
                                    .First();
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }

                        default: //其他类型：随机选择
                            {
                                target = allyCandidates[UnityEngine.Random.Range(0, allyCandidates.Count)];
                                actionTip = $"{attacker.mName} 对 {target.mName} 使用了【{usableSkill.skillName}】！";
                                break;
                            }
                    }

                    //需切换技能时，重新执行一次基础攻击行动
                    if (needSwitchSkill)
                    {
                        yield return EnemyRandomAction(attacker.SkillList.Find(s => s.skillTypeName == Skills.NormalAttack));
                        yield break;
                    }

                    //执行技能
                    if (target != null)
                    {

                        yield return MoveTo(monsterGameObject[attacker], monsterPosition[target]);
                        actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, target);
                        yield return MoveTo(monsterGameObject[attacker], monsterPosition[attacker]);
                        if (!actionSuccess)
                            Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    }
                    break;
                }

            case SkillType.TeamBuff: //群体增益：直接对敌方全队释放
                {
                    if (enemyTeam.AllIsDead())
                    {
                        Debug.Log("敌方已全灭，群体增益失败！");
                        yield break;
                    }
                    yield return MoveTo(monsterGameObject[attacker], new Vector2(0, -150f));
                    actionSuccess = attacker.UseSkill(usableSkill.skillTypeName, enemyTeam);
                    yield return MoveTo(monsterGameObject[attacker], monsterPosition[attacker]);
                    actionTip = actionSuccess
                        ? $"{attacker.mName} 对友方全队使用了【{usableSkill.skillName}】！"
                        : string.Empty;
                    if (!actionSuccess)
                        Debug.Log($"{attacker.mName} 释放【{usableSkill.skillName}】失败！");
                    break;
                }
        }

        //敌人操作提示
        if (!string.IsNullOrEmpty(actionTip))
        {
            TipsManager.Instance.ShowTips(actionTip);
        }

    }

    /// <summary>
    /// Boss行动：（目前只有哀悼之木一个Boss）
    /// </summary>
    /// <param name="usableSkill">需要重新选择时重新选择普通攻击</param>
    /// <returns></returns>
    private IEnumerator BossRandomAction(Skill usableSkill = null)
    {
        /*
        哀悼之木有4个技能：
        ThornWitheredRootSkill,//荆棘枯根
        ScorchedWoodBlazeSkill,//焦木焚焰
        WitheringBreathSkill,//枯萎吐息
        WitheredTreeRebirthSkill,//枯树再生（两回合冷却）
        在生命值大于50%时，在奇数回合先用枯萎吐息，随后在荆棘枯根和焦木焚焰中随机选择一个使用；
        在生命值小于等于50%时，先用枯树再生，随后在荆棘枯根和焦木焚焰中随机选择一个使用。
        其中，如果使用了枯树再生且没有过2回合，则不会使用枯树再生技能
        此时再看是否满足奇数回合去使用枯萎吐息（随后也是在荆棘枯根和焦木焚焰中随机选择一个使用）
        如果都不满足就是随机先后使用荆棘枯根和焦木焚焰
        生命值大于50%时，偶数回合也是随机先后使用荆棘枯根和焦木焚焰
        */
        //获取存活的哀悼之木Boss
        Monster boss = enemyTeam.GetRandomMonster(needAlive: true);
        if (boss == null || boss.monsterType != MonsterType.MourningWood || !boss.isAlive)
        {
            Debug.Log("未找到存活的哀悼之木Boss！");
            yield break;
        }

        //定义哀悼之木专属技能枚举，获取技能实例（避免配置错误）
        var skillThorn = boss.SkillList.Find(s => s.skillTypeName == Skills.ThornWitheredRootSkill);
        var skillFire = boss.SkillList.Find(s => s.skillTypeName == Skills.ScorchedWoodBlazeSkill);
        var skillBreath = boss.SkillList.Find(s => s.skillTypeName == Skills.WitheringBreathSkill);
        var skillRebirth = boss.SkillList.Find(s => s.skillTypeName == Skills.WitheredTreeRebirthSkill);
        var normalAttack = boss.SkillList.Find(s => s.skillTypeName == Skills.NormalAttack);

        //核心单体技能校验，无则执行基础攻击兜底
        if (skillThorn == null || skillFire == null || normalAttack == null)
        {
            Debug.LogError("哀悼之木未学会核心单体技能，执行基础攻击！");
            yield return EnemyRandomAction(normalAttack);
            yield break;
        }

        //枯树再生冷却跟踪
        int rebirthCD = (boss as MourningWood).rebirthCD;
        bool isRebirthCD = rebirthCD > 0;
        if (isRebirthCD) rebirthCD--; //冷却回合递减

        //核心变量：生命值百分比、本回合要执行的技能列表（最多2个，适配BossActionTimes）
        float hpPercent = (float)boss.health / boss.maxHealth.ValueI();
        List<Skill> skillToExecute = new List<Skill>();
        //随机获取单体伤害技能（荆棘枯根/焦木焚焰二选一）
        Skill GetRandomSingleAtk() => UnityEngine.Random.value > 0.5f ? skillThorn : skillFire;

        //严格按规则筛选本回合技能
        if (hpPercent <= 0.5f && !isRebirthCD && skillRebirth != null && boss.magic >= skillRebirth.MagicExpend)
        {
            //生命值≤50%+再生无冷却+魔力足够：先再生，再随机单体
            skillToExecute.Add(skillRebirth);
            skillToExecute.Add(GetRandomSingleAtk());
            rebirthCD = 2; //标记再生进入2回合冷却
        }
        else
        {
            //再生冷却/魔力不足/生命值>50%：按回合数规则执行
            if (roundNumber % 2 == 1 && skillBreath != null && boss.magic >= skillBreath.MagicExpend)
            {
                //奇数回合+魔力足够：先枯萎吐息（群体），再随机单体
                skillToExecute.Add(skillBreath);
                skillToExecute.Add(GetRandomSingleAtk());
            }
            else
            {
                //偶数回合/枯萎吐息魔力不足：随机先后执行两个单体伤害（荆棘+焚焰，顺序互斥）
                var firstSingle = GetRandomSingleAtk();
                var secondSingle = firstSingle == skillThorn ? skillFire : skillThorn;
                skillToExecute.Add(firstSingle);
                skillToExecute.Add(secondSingle);
            }
        }

        //保存枯树再生冷却
        (boss as MourningWood).rebirthCD = rebirthCD;

        //执行筛选后的技能（最多2次，适配BossActionTimes）
        for (int i = 0; i < skillToExecute.Count; i++)
        {
            Skill currentSkill = skillToExecute[i];
            //校验技能非空、Boss存活、魔力足够、未执行满2次行动（防止多执行）
            if (currentSkill == null || !boss.isAlive || boss.magic < currentSkill.MagicExpend || boss.BossActionTimes >= 2)
            {
                continue;
            }

            string actionTip = $"{boss.mName} 对{(currentSkill.skillType == SkillType.TeamAtk ? "玩家全队" : "玩家残血目标")}使用了【{currentSkill.skillName}】！";
            TipsManager.Instance.ShowTips(actionTip);
            Debug.Log($"{boss.mName} 执行技能：{currentSkill.skillName} | 剩余魔力：{boss.magic - currentSkill.MagicExpend} | 已行动次数：{boss.BossActionTimes}");

            //按技能类型执行，复用原有MoveTo移动逻辑
            switch (currentSkill.skillType)
            {
                case SkillType.SingleAtk: //单体伤害：荆棘枯根/焦木焚焰，优先攻击玩家残血
                    {
                        List<Monster> playerAlive = GameData.playerTeam.GetMonsters(m => m.isAlive);
                        if (playerAlive.Count == 0) break;
                        // 选玩家方血量百分比最低的目标（与小怪AI区分，提升Boss压迫感）
                        Monster target = playerAlive.OrderBy(m => (float)m.health / m.maxHealth.ValueI()).First();
                        // 移动→释放技能→返回原位（复用原有移动方法）
                        yield return MoveTo(monsterGameObject[boss], monsterPosition[target]);
                        boss.UseSkill(currentSkill.skillTypeName, target);
                        yield return MoveTo(monsterGameObject[boss], monsterPosition[boss]);
                        break;
                    }
                case SkillType.TeamAtk: //群体伤害：枯萎吐息，目标玩家全队
                    {
                        if (GameData.playerTeam.AllIsDead()) break;
                        //移动到指定位置→释放技能→返回原位
                        yield return MoveTo(monsterGameObject[boss], new Vector2(0, -150f));
                        boss.UseSkill(currentSkill.skillTypeName, GameData.playerTeam);
                        yield return MoveTo(monsterGameObject[boss], monsterPosition[boss]);
                        break;
                    }
                case SkillType.SingleBuff: //单体增益：枯树再生，强制目标自身
                    {
                        //原地释放
                        yield return MoveTo(monsterGameObject[boss], monsterPosition[boss]);
                        boss.UseSkill(currentSkill.skillTypeName, boss);
                        break;
                    }
                default:
                    //异常就执行基础攻击
                    yield return EnemyRandomAction(normalAttack);
                    break;
            }

            //技能执行后检查战斗结束，防止玩家被秒杀后Boss继续行动
            if (CheckBattleEndCondition()) yield break;
            //技能间添加短间隔，提升战斗体验
            if (i < skillToExecute.Count - 1)
            {
                yield return new WaitForSeconds(1f);
            }
        }

        //兜底：若技能执行失败/魔力不足，Boss未行动满2次则执行基础攻击
        if (boss.isAlive && boss.BossActionTimes < 2)
        {
            List<Monster> playerAlive = GameData.playerTeam.GetMonsters(m => m.isAlive);
            if (playerAlive.Count > 0)
            {
                Monster target = playerAlive[UnityEngine.Random.Range(0, playerAlive.Count)];
                yield return MoveTo(monsterGameObject[boss], monsterPosition[target]);
                boss.UseSkill(Skills.NormalAttack, target);
                yield return MoveTo(monsterGameObject[boss], monsterPosition[boss]);
            }
        }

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
            //第一次死亡触发5秒复活窗口
            if (!_hasUsedReviveChance)
            {
                
                StartReviveWindow(5f);
                TipsManager.Instance.ShowTips("-全队濒死！5秒内按空格每次全队回复2点生命值！-");
                return false; // 不判定失败
            }

            //用过复活机会才真正失败
            TipsManager.Instance.ShowTips("-玩家队伍全灭！战斗失败-");
            isGameOver = true;
            GameOverView.SetActive(true);
            StopBattleCoroutine();
            return true;
        }

        if ((enemyAllDead || Win_OnlyTest) && !isVictoryRewardGiven)
        {
            isVictoryRewardGiven = true;
            int baseCoin = GameData.gameMode switch
            {
                GameMode.Normal => 5,
                GameMode.Hard => 6,
                GameMode.NIGHTMARE => 7,
                _ => 4
            };
            TipsManager.Instance.ShowTips($"-敌人队伍全灭！战斗胜利-\n全体经验+{GameData.CurrentFloor}!\n获得{baseCoin + GameData.CurrentFloor * 2}金币");
            GameData.playerTeam.BattleEnd();
            enemyTeam.BattleEnd();
            GameData.playerTeam.ExecuteForAllMonsters(m =>
            {
                m.exp += (GameData.CurrentFloor);
            }, false);


            GameData.coin += baseCoin + GameData.CurrentFloor * 2;
            if(GameData.nextLevelisBoos)
            {
                isGameOver = true;
                VictoryView.SetActive(true);
            }
            else
            {
                levelUpView.Init(GameData.playerTeam.monsterList);
                levelUpBook.SetActive(true);
                TipsManger.localPosition = new Vector2(-420, 0);
                HideAll();
            }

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
        skillInfoPageControl.currentSkill = null;
        skillInfoPageControl.description.text = "";
        skillInfoPageControl.somethingText.text = "";
        skillInfoPageControl.describePage.SetActive(false);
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
        if (skillInfoPageControl.currentSkill == null)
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
            else if (skillInfoPageControl.currentSkill.isPassive)
            {
                TipsManager.Instance.ShowTips("被动技能无法主动使用！\n请选择其他技能！");
                return;
            }
            else if (skillInfoPageControl.currentSkill.isExtraAction && viewMonster.alreadyExtraAction)
            {
                TipsManager.Instance.ShowTips("该怪物本回合已经进行过额外行动！\n请选择其他技能！");
                return;
            }
            int skillMagicCost = skillInfoPageControl.currentSkill.MagicExpend;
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

            if (skillInfoPageControl.currentSkill.skillType == SkillType.SingleBuff || skillInfoPageControl.currentSkill.skillType == SkillType.SingleAtk)
            {
                //只有单体技能才需要选择单体目标
                SpawnTargetSelectionButtons();
            }
            else
            {
                bool isAtk = skillInfoPageControl.currentSkill.skillType == SkillType.TeamAtk;
                if (isAtk)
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

    // 生成选择目标按钮
    private void SpawnTargetSelectionButtons()
    {
        onClick = false;
        //先清除残留的目标按钮（避免重复生成）
        ClearTargetSelectionButtons();
        bool isAtk = skillInfoPageControl.currentSkill.skillType == SkillType.SingleAtk;

        if (isAtk)
        {
            //生成敌方目标按钮
            for (int j = 0; j < EnemyMonsterList.Count; j++)
            {
                Monster enemyTarget = EnemyMonsterList[j];

                GameObject targetBtn = Instantiate(ChooseTargetButtonPrefab, parent.transform);
                targetBtn.transform.localPosition = position[j].localPosition; // 敌方位置：[0-2]
                if (!enemyTarget.isAlive)
                {
                    targetBtn.GetComponent<Button>().interactable = false;
                }
                spawnedTargetButtons.Add(targetBtn); // 存入列表管理
                Button btnComponent = targetBtn.GetComponent<Button>();
                if (btnComponent != null)
                {
                    btnComponent.onClick.AddListener(() =>
                    {
                        if(!onClick)
                        {
                            onClick = true;
                            StartCoroutine(OnTargetButtonClicked(enemyTarget));
                        }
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
                targetBtn.transform.localPosition = position[placeIndex].localPosition;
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
                        if (!onClick)
                        {
                            onClick = true;
                            StartCoroutine(OnTargetButtonClicked(playerTarget));
                        }
                    });
                }
            }
        }
    }

    // 目标按钮点击后统一执行的重置逻辑
    private IEnumerator OnTargetButtonClicked(Monster targetMonster)
    {
        //执行技能
        yield return MoveTo(monsterGameObject[viewMonster], monsterPosition[targetMonster]);
        viewMonster.UseSkill(skillInfoPageControl.currentSkill.skillTypeName, targetMonster);
        yield return MoveTo(monsterGameObject[viewMonster], monsterPosition[viewMonster]);
        //技能使用后立即检查死亡（防止技能负面效果/反弹等导致即时死亡）
        if (CheckBattleEndCondition())
        {
            ClearTargetSelectionButtons();
            yield break;
        }

        //清除目标按钮
        ClearTargetSelectionButtons();
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoPageControl.currentSkill = null;
        skillInfoPageControl.description.text = "";
        skillInfoPageControl.somethingText.text = "";
        skillInfoPageControl.describePage.SetActive(false);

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

    public IEnumerator ChooseEnemyTeamButtonOnClickIEnumerator()
    {
        if(!ChooseEnemyTeamLock)
        {
            ChooseEnemyTeamLock = true;
            if (skillInfoPageControl.currentSkill == null) yield break;
            yield return MoveTo(monsterGameObject[viewMonster], new Vector2(0, -150f));
            viewMonster.UseSkill(skillInfoPageControl.currentSkill.skillTypeName, enemyTeam);
            yield return MoveTo(monsterGameObject[viewMonster], monsterPosition[viewMonster]);
            if (CheckBattleEndCondition()) yield break;
            // 重置战斗UI
            state = BattleState.ChooseSkill;
            skillInfoPageControl.currentSkill = null;
            skillInfoPageControl.description.text = "";
            skillInfoPageControl.somethingText.text = "";
            skillInfoPageControl.describePage.SetActive(false);

            comboValue.text = $"{GameData.playerTeam.combo}";
            ChooseEnemyTeam.SetActive(false);
            // 恢复简易信息按钮交互
            foreach (GameObject obj in SimpleInfoButtonList)
            {
                obj.GetComponent<Button>().interactable = true;
            }
            ChooseEnemyTeamLock = false;
        }

    }

    public IEnumerator ChoosePlayerTeamButtonOnClickIEnumerator()
    {
        if (skillInfoPageControl.currentSkill == null) yield break;
        yield return MoveTo(monsterGameObject[viewMonster], new Vector2(0, -150f));
        viewMonster.UseSkill(skillInfoPageControl.currentSkill.skillTypeName, GameData.playerTeam);
        yield return MoveTo(monsterGameObject[viewMonster], monsterPosition[viewMonster]);
        if (CheckBattleEndCondition()) yield break;
        // 重置战斗UI
        state = BattleState.ChooseSkill;
        skillInfoPageControl.currentSkill = null;
        skillInfoPageControl.description.text = "";
        skillInfoPageControl.somethingText.text = "";
        skillInfoPageControl.describePage.SetActive(false);

        comboValue.text = $"{GameData.playerTeam.combo}";
        ChoosePlayerTeam.SetActive(false);
        // 恢复简易信息按钮交互
        foreach (GameObject obj in SimpleInfoButtonList)
        {
            obj.GetComponent<Button>().interactable = true;
        }
    }

    public void ChooseEnemyTeamButtonOnClick()
    {
        StartCoroutine(ChooseEnemyTeamButtonOnClickIEnumerator());
    }
    public void ChoosePlayerTeamButtonOnClick()
    {
        StartCoroutine(ChoosePlayerTeamButtonOnClickIEnumerator());
    }

    public void LevelUpViewCloseButtonOnClick()
    {
        if(GameData.playerTeam.monsterList.Count < 3)
        {
            SceneManager.LoadScene("ChooseMonsterScene");
        }
        else
        {
            SceneManager.LoadScene("LevelMapScene");
        }
    }

    public void ShowMonsterInfo()
    {
        if (viewMonster == null) return;
        viewMonsterName.text = viewMonster.mName + ":";
        infoList[0].text = $"弱点属性: {DamegeTypeToString(viewMonster.weaknesses)}";
        infoList[1].text = $"抗性属性: {DamegeTypeToString(viewMonster.resistances)}";
        infoList[2].text = $"护盾值:  {viewMonster.shield}";
        infoList[3].text = $"生命值/最大生命值: {viewMonster.health}/{viewMonster.maxHealth.ValueI()}";
        infoList[4].text = $"魔法值/最大魔法值: {viewMonster.magic}/{viewMonster.maxMagic.ValueI()}";
        infoList[5].text = $"魔力恢复: {viewMonster.reMagic.ValueI()}";
        infoList[6].text = $"攻击力/治愈力: {viewMonster.attack.ValueI()}/{viewMonster.cure.ValueI()}";
        infoList[7].text = $"防御力/伤害减免率: {viewMonster.defense.ValueI()} / {viewMonster.relief.Value() * 100}%";
        infoList[8].text = $"暴击率/暴击伤害: {viewMonster.critRate.Value() * 100}% / {viewMonster.critDamage.Value() * 100}%";
        infoList[9].text = $"幸运值: {viewMonster.luck.Value()}";
        infoList[10].text = $"闪避率: {viewMonster.dodge.Value()}%";
        infoList[11].text = $"命中率: {viewMonster.hitRate.Value()}%";
    }

    public string DamegeTypeToString(List<DamageType> typeList)
    {
        if (typeList == null || typeList.Count == 0) return "无";

        return string.Join("、", typeList.Select(type =>
        {
            return type switch
            {
                DamageType.Wind => "风",
                DamageType.Fire => "火",
                DamageType.Dirt => "土",
                DamageType.Water => "水",
                DamageType.Physical => "物理",
                DamageType.Magic => "魔法",
                DamageType.Debuff => "减益",
                DamageType.None => "无属性",
                _ => "未知",
            };
        }));

    }

    public void WinButtonOnClick_OnlyTest()
    {
       Win_OnlyTest = true;
    }

    public void ReStartButtonOnClick()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void ExitButtonOnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnDestroy()
    {
        ClearTargetSelectionButtons();
        FloatingTextManager.Instance.ClearPool();
    }

    /// <summary>
    /// 让GameObject平滑移动到指定的localPosition位置（Vector2），返回可等待的协程（主流程可yield等待）
    /// </summary>
    /// <param name="targetObj">需要移动的GameObject</param>
    /// <param name="targetLocalPos">目标本地位置（Vector2）</param>
    /// <param name="duration">移动时长，默认0.5秒</param>
    /// <returns>移动协程（主流程可yield等待）</returns>
    private IEnumerator MoveGameObjectToLocalPos(GameObject targetObj, Vector2 targetLocalPos, float duration = 0.5f)
    {

        Vector2 startLocalPos = targetObj.transform.localPosition;
        float elapsedTime = 0f;

        //平滑移动逻辑（localPosition）
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration); //确保t在0-1之间，避免超界
                                                             //线性插值计算当前位置，赋值给localPosition
            targetObj.transform.localPosition = Vector2.Lerp(startLocalPos, targetLocalPos, t);

            //Debug.Log($"移动中：{targetObj.name} | 当前位置：{targetObj.transform.localPosition} | 进度：{t:F2}");
            yield return null; //等待一帧，保证平滑移动
        }

        //强制修正最终位置（避免插值精度问题导致的偏移）
        targetObj.transform.localPosition = targetLocalPos;
    }

    /// <summary>
    /// 外部调用：移动并阻塞主流程
    /// </summary>
    /// <param name="from">待移动的RectTransform</param>
    /// <param name="to">目标位置的RectTransform</param>
    /// <param name="duration">移动时长，默认0.5秒</param>
    /// <returns>可等待的移动协程</returns>
    public Coroutine MoveTo(GameObject from, Vector2 to, float duration = 0.3f)
    {
        return StartCoroutine(MoveGameObjectToLocalPos(from, to, duration));
    }

    #region 复活机制
    private void StartReviveWindow(float duration)
    {
        _isInReviveWindow = true;
        RegenerationView.SetActive(true);
        state = BattleState.Failure;
        UseSkillButton.interactable = false;
        _revivePressCount = 0; // 重置按次数

        UpdateReviveUI(); // 立刻刷新UI

        if (_reviveWindowCoroutine != null)
            StopCoroutine(_reviveWindowCoroutine);
        _reviveWindowCoroutine = StartCoroutine(ReviveWindowTimer(duration));
    }

    private IEnumerator ReviveWindowTimer(float duration)
    {
        //yield return new WaitForSeconds(duration);

        _reviveRemainingTime = duration;

        while (_reviveRemainingTime > 0 && _isInReviveWindow)
        {
            yield return null;
            _reviveRemainingTime -= Time.deltaTime;
            UpdateReviveUI(); // 每帧更新倒计时
        }

        _hasUsedReviveChance = true;
        _isInReviveWindow = false;
        RegenerationView.SetActive(false);
        //时间到仍全灭 
        if (GameData.playerTeam.AllIsDead())
        {
            TipsManager.Instance.ShowTips("-复活时间结束！-");
            isGameOver = true;
            GameOverView.SetActive(true);
            StopBattleCoroutine();
        }
        else
        {
            //救回来了，恢复战斗状态
            _isInReviveWindow = false;
            state = BattleState.ChooseSkill;
            UseSkillButton.interactable = true;
            TipsManager.Instance.ShowTips("-成功续命！-");
        }
    }

    private void ReviveTeam()
    {
        Debug.Log("全队回血");
        _revivePressCount++;
        GameData.playerTeam.ExecuteForAllMonsters(m =>
        {
            if (!m.isAlive)
            {
                m.isAlive = true;
                m.health = 2;
            }
            else
            {
                m.Heal(null, 2, false);
            }
        }, onlyAlive: false);

        UpdateReviveUI();
        ShowMonsterInfo();
        CheckBattleEndCondition();
    }
    #endregion

    public void SkipPlayerTurn()
    {
        GameData.playerTeam.ExecuteForAllMonsters(m => m.health = 1);
        GameData.playerTeam.ExecuteForAllMonsters(m => m.alreadyAction = true);
    }

    /// <summary>
    /// 刷新复活UI显示
    /// </summary>
    private void UpdateReviveUI()
    {
        if (reviveCountdownText != null)
            reviveCountdownText.text = $"剩余时间：{_reviveRemainingTime:F1} 秒";

        if (revivePressCountText != null)
            revivePressCountText.text = $"已经恢复 {_revivePressCount * 2} 点血量！";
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

public enum BattlePageInUI
{
    Skill,
    Relic,
    Buff,
}