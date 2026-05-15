using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 魔物
/// </summary>
// 基础
public partial class Monster : ITeamOrMonster
{
    //事件发生顺序：Init() -> BattleStart() -> |***RoundStart() -> UseSkill() -> RoundEnd()***| -> BattleEnd()
    
    private static readonly Color DamageColor = new Color(1f, 0.2f, 0.2f); // 红色（受伤）
    private static readonly Color HealColor = new Color(0.2f, 1f, 0.2f); // 绿色（回血）
    private static readonly Color ZeroColor = new Color(0.7f, 0.7f, 0.7f); // 灰色（0值）
    private static readonly Color CritColor = new Color(1f, 0.5f, 0.0f); // 橙色（暴击）
    
    #region 基础属性

    public readonly EventAggregator eventAggregator = new();

    [Header("基础属性")]
    public Data maxHealth = new(200);   //最大生命值
    public Data maxMagic = new(90);    //最大魔力值
    public Data attack = new(50);       //攻击力
    public Data defense = new(50);      //防御力
    public Data reMagic = new(45);      //魔力恢复
    public Data cure = new(50);         //治愈力
    /// <summary>
    /// 暴击率(f)
    /// </summary>
    public Data critRate = new(0.1f);   
    /// <summary>
    /// 暴击伤害倍率(f)
    /// </summary>
    public Data critDamage = new(1.5f); 
    /// <summary>
    /// 伤害减免（所到的伤害=伤害-防御力*伤害减免）(f)
    /// </summary>
    public Data relief = new(0.2f);     
    public Data luck = new(1);          //幸运值(f)
    /// <summary>
    /// 闪避率(%)
    /// </summary>
    public Data dodge = new(0);         
    /// <summary>
    /// 命中率(%)
    /// </summary>
    public Data hitRate = new(100);

    public int exp = 0;//经验
    public int level = 0;//等级
    // 只读，从n-1级升到n级需要经验n点
    public int spentExp => level * (level + 1) / 2;//已花费的经验
    public int currentExp => exp - spentExp;//当前剩余的经验值

    public string mName = "父类";
    public string description = "这是Monster的描述";
    /// <summary>
    /// 回合内是否已进行过行动
    /// </summary>
    public bool alreadyAction;
    /// <summary>
    /// 回合内是否已进行过额外行动
    /// </summary>
    public bool alreadyExtraAction;

    public bool isBoss = false;//是否为Boss
    public int BossActionTimes;//Boss行动了几次，每回合可行动两次
    /// <summary>
    /// 老化模式，开启后每回合会自动添加Old_Buff
    /// </summary>
    public bool OldMode = false;

    public Image monsterImage;//怪物图片
    public GameObject monsterGO;//怪物对象

    [Header("当前状态")]
    public int health;
    public int magic;
    public int shield;
    public bool isAlive;

    [Header("其他属性")]
    public readonly List<DamageType> weaknesses = new();
    public readonly List<DamageType> resistances = new();
    public MonsterType monsterType = MonsterType.NONE;

    public BuffManager buffManager;

    public readonly List<Skill> SkillList = new();//技能列表
    /// <summary>
    /// 该魔物可以刷新的所有技能列表，存储类型为Skills枚举
    /// </summary>
    public HashSet<Skills> AllSkills = new();

    public int maxRelicCount = 3; // 最大携带遗物数量
    public readonly List<Relic> RelicList = new(); // 遗物列表

    public Team team;//所属队伍
    public bool isPlayer = false;//是否为玩家队伍成员
    #endregion
    #region 流程相关
    public Monster() {
        health = maxHealth.ValueI();
        GetSkills();
        AddSkill(Skills.NormalAttack);
        //monsterImage.sprite = Resources.Load<Sprite>("TR/Spiked_Ice_Slime");//修改怪物图片
    }
    public Monster(string name)
    {
        mName = name;
        health = maxHealth.ValueI();
        GetSkills();
        AddSkill(Skills.NormalAttack);
        //monsterImage.sprite = Resources.Load<Sprite>("TR/Spiked_Ice_Slime");//修改怪物图片
    }
    /// <summary>
    /// 魔物初始化
    /// </summary>
    public virtual void Init()
    {
        maxHealth.ClearAllAdditives();
        maxMagic.ClearAllAdditives();
        attack.ClearAllAdditives();
        defense.ClearAllAdditives();
        reMagic.ClearAllAdditives();
        cure.ClearAllAdditives();
        critRate.ClearAllAdditives();
        critDamage.ClearAllAdditives();
        relief.ClearAllAdditives();
        luck.ClearAllAdditives();
        dodge.ClearAllAdditives();
        hitRate.ClearAllAdditives();

        isAlive = true;

        if(isPlayer && level > 0)
        {
            maxHealth.AddAdditive(this, AdditiveType.PostAdd, 5 * level);
            attack.AddAdditive(this, AdditiveType.PostAdd, level);
            cure.AddAdditive(this, AdditiveType.PostAdd, level);
        }

        health = GameData.gameMode switch
        {
            GameMode.Normal => Math.Max(health, (int)(maxHealth.Value() * 0.5)),
            GameMode.Hard => Math.Max(health, (int)(maxHealth.Value() * 0.25)),
            GameMode.NIGHTMARE => Math.Max(health, (int)(maxHealth.Value() * 0.05)),
            _ => Math.Max(health, (int)(maxHealth.Value() * 0.5)),
        };
        if(!isPlayer)
            health = maxHealth.ValueI();
        magic = maxMagic.ValueI();
        shield = 0;

        buffManager = new BuffManager(this);
        buffManager.Init();
        
    }
    /// <summary>
    /// 将技能添加到AllSkills列表中，供刷新时选择使用
    /// </summary>
    protected virtual void GetSkills()
    {
        foreach (var skill in SkillFactory.GetSkillsByFactions(Faction.Default))
        {// 获取所有默认的技能
            AllSkills.Add(skill);
        }
    }

    /// <summary>
    /// 设置基础属性
    /// </summary>
    protected void SetInfos(int maxHP,int maxMG,int atk,int def,float rlf,int reMG,int cur)
    {
        maxHealth.baseValue = maxHP;
        maxMagic.baseValue = maxMG;
        attack.baseValue = atk;
        defense.baseValue = def;
        relief.baseValue = rlf;
        reMagic.baseValue = reMG;
        cure.baseValue = cur;
    }

    /// <summary>
    /// 回合开始
    /// </summary>
    public virtual void RoundStart()
    {
        if (!isAlive) return;
        alreadyAction = false;
        alreadyExtraAction = false;
        BossActionTimes = 0;
        MonsterRoundStartEventArgs e = new MonsterRoundStartEventArgs() { who = this };
        eventAggregator.Publish(ref e);

        if (alreadyAction) return;

        AddMagic(null, reMagic.Value());
        if (OldMode) AddBuff(null, BuffType.Old, addLevel: 1, needPublish: false);
    }

    /// <summary>
    /// 战斗开始
    /// </summary>
    public virtual void BattleStart()
    {

        //再装备所有已装备的遗物效果
        if (RelicList.Count != 0)
        {
            foreach (var relic in RelicList)
            {
                relic.OnBattleStart(this);
            }
        }
        //再装备所有被动技能效果
        if (SkillList.Count != 0)
        {
            foreach (var skill in SkillList)
            {
                if(skill.isPassive)
                {
                    if (skill is IPassiveSkill passiveSkill)
                    {
                        passiveSkill.OnBattleStart();
                    }
                }
            }
        }

        //最后发布事件
        MonsterBattleStartEventArgs e = new MonsterBattleStartEventArgs() { who = this };
        eventAggregator.Publish(ref e);
    }

    /// <summary>
    /// 回合结束
    /// </summary>
    public virtual void RoundEnd()
    {
        MonsterRoundEndEventArgs e = new MonsterRoundEndEventArgs() { who = this };
        eventAggregator.Publish(ref e);
    }

    /// <summary>
    /// 战斗结束
    /// </summary>
    public virtual void BattleEnd() 
    {
        //先发布事件
        MonsterBattleEndEventArgs e = new MonsterBattleEndEventArgs() { who = this };
        eventAggregator.Publish(ref e);

        //再清除所有已装备的遗物效果
        if (RelicList.Count != 0)
        {
            foreach (var relic in RelicList)
            {
                relic.OnBattleEnd();
            }
        }
        //再清除所有被动技能效果
        if (SkillList.Count != 0)
        {
            foreach (var skill in SkillList)
            {
                if (skill.isPassive)
                {
                    if (skill is IPassiveSkill passiveSkill)
                    {
                        passiveSkill.OnBattleEnd();
                    }
                }
            }
        }

        //最后清除所有订阅的事件，确保彻底清空
        eventAggregator.ClearAllSubscribers();
    }
    #endregion
}

//常用方法
public partial class Monster
{
    #region 基础方法
    /// <summary>
    /// 受伤
    /// </summary>
    /// <param name="cause">造成伤害的魔物</param>
    /// <param name="damage">伤害</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void Hurt(Monster cause, Damage damage, bool needPublish = true)
    {
        cause ??= Attacker.Instance;
        float damageValue = damage.value;

        //闪避
        if (damage.canDodge && Lucky(dodge * luck, "闪避攻击"))
        {
            FloatingTextManager.Instance.ShowFloatingText("0", monsterGO.transform.position, ZeroColor);
            return; 
        }

        if (!damage.ignoreDefense)//没有无视防御力的话
            damageValue = Mathf.Floor(damageValue - defense * relief);//自身防御力减伤

        //根据伤害类型修正伤害
        //每个弱点类型伤害x1.5
        float coef = 1;
        int weaknessCount = 0;
        int resistanceCount = 0;

        //计算每种伤害类型对应的弱点和抗性数量
        foreach (DamageType damageType in damage.type)
        {
            if (weaknesses.Contains(damageType))
                weaknessCount++;
            if (resistances.Contains(damageType))
                resistanceCount++;
        }
        if (weaknessCount - resistanceCount > 0)
            coef = 1.5f;
        else if (weaknessCount - resistanceCount < 0)
            coef = 0.5f;

        damageValue *= coef;
        damage.value = damageValue;

        if (needPublish)
        {
            var hurtArgs = new MonsterHurtEventArgs { who = this, cause = cause, damage = damage };
            eventAggregator.Publish(ref hurtArgs);
            damage = hurtArgs.damage;
        }

        damage.value = Mathf.Max(0, damage.value);

        Debug.Log($" {mName} 受到了 {cause.mName} 的 {damageValue} 点伤害");

        // 显示受伤浮动数字
        if (monsterGO != null)
        {
            string damageText = ((int)damage.value).ToString();
            Color showColor = damage.value == 0 ? ZeroColor : DamageColor;
            if (damage.value != 0 && damage.isCrit) showColor = CritColor;
            FloatingTextManager.Instance.ShowFloatingText(damageText, monsterGO.transform.position, showColor);
        }
       

        if (!damage.ignoreSheil)//如果没有无视护盾值
        {
            //扣血、盾
            if (shield >= damage.value)//盾够承受伤害
                shield -= (int)damage.value;
            else//盾不够承受伤害
            {
                health -= (int)damage.value - shield;
                shield = 0;
            }
        }
        else
            health -= (int)damage.value;

        if (health <= 0)
            Die();
    }

    /// <summary>
    /// 攻击某个魔物
    /// </summary>
    /// <param name="target">目标魔物</param>
    /// <param name="damage">攻击数据</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void Attack(Monster target, Damage damage, bool needPublish = true)
    {
        if(target==null)
        {
            Debug.LogError("<color=red>攻击目标为空！</color>");
            return;
        }
        if (!Lucky(hitRate * luck, "攻击命中")) 
        {
            FloatingTextManager.Instance.ShowFloatingText("0", target.monsterGO.transform.position, ZeroColor);
            return; 
        }

        //根据combo增伤
        damage.value *= (1 + team.combo * 0.05f);

        if (Lucky(critRate * luck, "造成暴击"))
        {
            damage.value *= critDamage;
            damage.isCrit = true;
        }

        if (needPublish)
        {
            var attackArgs = new MonsterAttackEventArgs { who = this, target = target, damage = damage };
            eventAggregator.Publish(ref attackArgs);
            damage = attackArgs.damage;
        }

        damage.value = Mathf.Floor(damage.value);
        Debug.Log($" {mName} 对 {target.mName} 发动了伤害为 {damage.value} 的攻击!");
        target.Hurt(this, damage);

        team.combo++;
    }

    /// <summary>
    /// 治疗
    /// </summary>
    /// <param name="cause">治疗发起者</param>
    /// <param name="hp">治疗的血量</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void Heal(Monster cause, float hp, bool needPublish = true)
    {
        if (!isAlive) return;
        if (hp < 0) return;
        cause ??= Attacker.Instance;

        if(needPublish)
        {
            var healArgs = new MonsterHealEventArgs { who = this, cause = cause, hp = hp };
            eventAggregator.Publish(ref healArgs);
            hp = healArgs.hp;
        }
        
        Debug.Log($" {cause.mName} 为 {mName} 恢复了 {hp} 点生命值!");

        //显示回血浮动数字
        if(monsterGO != null)
        {
            string healText = ((int)hp).ToString();
            Color showColor = hp == 0 ? ZeroColor : HealColor;
            FloatingTextManager.Instance.ShowFloatingText(healText, monsterGO.transform.position, showColor);
        }


        health += (int)hp;
        health = Math.Min(health, maxHealth.ValueI());
        if (cause != Attacker.Instance)
            cause.team.combo++;
    }

    /// <summary>
    /// 添加护盾值
    /// </summary>
    /// <param name="cause">因为谁加的护盾</param>
    /// <param name="s">添加的护盾值</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void AddShield(Monster cause, float s, bool needPublish = true)
    {
        if (!isAlive) return;
        cause ??= Attacker.Instance;

        if(needPublish)
        {
            var addSheilArgs = new MonsterAddSheilEventArgs { who = this, cause = cause, sheil = s };
            eventAggregator.Publish(ref addSheilArgs);
            s = addSheilArgs.sheil;
        }

        Debug.Log($" {cause.mName} 为 {mName} 添加了 {s} 点护盾值!");
        shield += (int)s;
        shield = Math.Min(shield, maxHealth.ValueI());
        if(cause!= Attacker.Instance)
            cause.team.combo++;
    }

    /// <summary>
    /// 添加魔力值
    /// </summary>
    /// <param name="cause">因为谁加的魔力值</param>
    /// <param name="m">添加的魔力值</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void AddMagic(Monster cause, float m, bool needPublish = true)
    {
        if (!isAlive) return;
        cause ??= Attacker.Instance;

        if (needPublish)
        {
            var addMagicArgs = new MonsterAddMagicEventArgs { who = this, cause = cause, magic = m };
            eventAggregator.Publish(ref addMagicArgs);
            m = addMagicArgs.magic;
        }
        Debug.Log($" {cause.mName} 为 {mName} 添加了 {m} 点魔法值!");
        magic += (int)m;
        magic = Math.Min(magic, maxMagic.ValueI());
    }

    /// <summary>
    /// 花费魔力
    /// </summary>
    /// <param name="m">使用的魔力点数</param>
    /// <param name="needPublish">是否需要发布事件</param>
    public void MagicExpend(float m, bool needPublish = true)
    {
        if(needPublish)
        {
            var magicExpendArgs = new MonsterMagicExpendEventArgs { who = this,magic = m };
            eventAggregator.Publish(ref magicExpendArgs);
            m = magicExpendArgs.magic;
        }

        Debug.Log($" {mName} 消耗了 {m} 点魔法值");
        magic -= (int)m;
        magic = Math.Max(0, magic);
    }

    /// <summary>
    /// 魔物死亡逻辑
    /// </summary>
    public virtual void Die()
    {
        bool temIsAlive = false;
        
        Debug.Log($" {mName} 已永远离开了我们");

        MonsterDeathEventArgs e = new MonsterDeathEventArgs { who = this, tmpIsAlive = temIsAlive };
        eventAggregator.Publish(ref e);
        temIsAlive = e.tmpIsAlive;
        isAlive = temIsAlive;
        if (!isAlive) 
        {
            //只有真的死了才清除事件，防止被某些技能救活后事件被误删
            eventAggregator.ClearAllSubscribers();
        }
    }
    #endregion
    #region Buff相关方法
    /// <summary>
    /// 添加指定类型的Buff
    /// </summary>
    /// <param name="cause">因为谁加的Buff</param>
    /// <param name="type">Buff类型</param>
    /// <param name="addLevel">添加等级(默认只加1级)</param>
    /// <param name="maxLevel_ADD">增加的最大等级（默认为0不添加）</param>
    /// <param name="times">持续回合（默认-1表示永久）</param>
    public void AddBuff(Monster cause, BuffType type, int addLevel = 1, int maxLevel_ADD = 0, int times = -1, bool needPublish = true)
    {
        if (!isAlive) return;
        cause ??= Attacker.Instance;

        for(int i = 0; i < addLevel; i++)
        {
            if (needPublish)
            {
                var addBuffArgs = new MonsterAddBuffEventArgs
                {
                    who = this,
                    cause = cause,
                    type = type,
                    maxLevel_ADD = maxLevel_ADD,
                    times = times,
                    addLevel = addLevel,
                    addLevelCount = i + 1
                };
                eventAggregator.Publish(ref addBuffArgs);
                type = addBuffArgs.type;
                times = addBuffArgs.times;
                maxLevel_ADD = addBuffArgs.maxLevel_ADD;
            }

            Debug.Log($" {cause.mName} 为 {mName} 添加了 \"{type}\" 效果");
            buffManager.AddBuff(type, 1, maxLevel_ADD, times);
        }
    }

    /// <summary>
    /// 移除指定类型的Buff
    /// </summary>
    /// <param name="cause">因为谁移除的Buff</param>
    /// <param name="type">要移除的 Buff 类型</param>
    /// <param name="removeLevel">移除等级（默认移除1级）</param>
    public void RemoveBuff(Monster cause, BuffType type,int removeLevel = 1,bool needPublish = true)
    {
        if (!isAlive) return;
        cause ??= Attacker.Instance;

        if (removeLevel < 0) 
        {
            removeLevel = buffManager.GetBuff(type).level;
        }
        for (int i = 0; i < removeLevel; i++) 
        {
            if(needPublish)
            {
                var removeBuffArgs = new MonsterRemoveBuffEventArgs { who = this, cause = cause, type = type };
                eventAggregator.Publish(ref removeBuffArgs);
                type = removeBuffArgs.type;
            }

            Debug.Log($" {cause.mName} 为 {mName} 移除了 \"{type}\" 效果");
            buffManager.RemoveBuff(type);
        }
    }


    #endregion
    #region 技能相关方法
    /// <summary>
    /// 添加技能到技能列表
    /// </summary>
    /// <param name="skill">要添加的技能实例</param>
    /// <param name="addLevel">未学会时添加addLevel级/已学会时叠加addLevel级</param>
    /// <returns>添加成功返回true</returns>
    public bool AddSkill(Skill skill, int addLevel = 1)
    {
        if (skill == null) return false;

        skill.owner = this;

        // 检查是否已拥有同类型技能
        Skill existingSkill = SkillList.Find(s => s.GetType() == skill.GetType());

        // 已拥有该技能，叠加等级
        if (existingSkill != null)
        {
            existingSkill.skillLevel += addLevel;//skillLevel会自己限制在1-3，否则不做修改
            Debug.Log($"{mName} 的技能[{existingSkill.skillName}]升至{existingSkill.skillLevel}级");
            return true;
        }

        // 未拥有该技能，添加到列表
        skill.skillLevel = addLevel;//skillLevel会自己限制在1-3，否则不做修改
        SkillList.Add(skill);
        Debug.Log($"{mName} 成功学会技能：{skill.skillLevel}级[{skill.skillName}]");
        return true;
    }

    /// <summary>
    /// 删除技能（遗忘技能）
    /// </summary>
    /// <param name="skill">要删除的技能实例</param>
    /// <returns>删除成功返回true</returns>
    public bool RemoveSkill(Skill skill)
    {
        if (skill == null || skill.skillTypeName == Skills.NormalAttack) return false;

        if (!SkillList.Contains(skill))
        {
            Debug.Log($"{mName} 未学会技能[{skill.skillName}]，无法删除！");
            return false;
        }

        // 若为被动技能，执行卸载逻辑
        if (skill.isPassive)
        {
            if (skill is IPassiveSkill passiveSkill)
            {
                passiveSkill.OnBattleEnd();
            }
        }

        // 从列表移除
        SkillList.Remove(skill);
        Debug.Log($"{mName} 成功遗忘技能：{skill.skillName}");
        return true;
    }


    /// <summary>
    /// 使用指定技能
    /// </summary>
    /// <param name="type">要使用的技能枚举类型</param>
    /// <param name="target">技能目标（Monster/Team）</param>
    /// <returns>使用成功返回true</returns>
    public bool UseSkill<T>(Skills type, T target) where T : class, ITeamOrMonster
    {
        if (type == Skills.none)return false;

        Skill targetSkill = SkillList.Find(skill => skill.skillTypeName == type);
        if (targetSkill == null)
        {
            Debug.Log($"{mName} 未学会技能[{type}]，无法使用！");
            return false;
        }

        if (targetSkill.isPassive)
        {
            Debug.Log($"{mName} 无法主动使用被动技能[{targetSkill.skillName}]！");
            return false;
        }

        if (!(targetSkill is IActiveSkill<T> activeSkill))
        {
            Debug.Log($"{mName} 技能[{targetSkill.skillName}]不是有效的{typeof(T).Name}目标主动技能（未实现IActiveSkill<{typeof(T).Name}>接口）！");
            return false;
        }

        Debug.Log($"{mName} 尝试使用技能[{targetSkill.skillName}]");

        if(magic < targetSkill.MagicExpend)
        {
            Debug.Log($"{mName} 没有足够的魔力释放[{targetSkill.skillName}]！");
            return false;
        }
        MagicExpend(targetSkill.MagicExpend);
        //执行技能效果
        bool skillExecuteSuccess = activeSkill.Execute(target);

        //技能执行成功后发布事件
        if (skillExecuteSuccess)
        {
            var useSkillArgs = new MonsterUseSkillEventArgs
            {
                who = this,
                skillType = targetSkill.GetType(),
                target = target
            };
            eventAggregator.Publish(ref useSkillArgs);
            if (targetSkill.isExtraAction)
                alreadyExtraAction = true;
            else
            {
                if (!isBoss)
                {
                    alreadyAction = true;
                }
                else
                {
                    BossActionTimes++;
                    if (BossActionTimes >= 2)
                        alreadyAction = true;
                }
            }
            Debug.Log($"{mName} 技能[{targetSkill.skillName}]使用成功！");
            return true;
        }
        else
        {
            Debug.Log($"{mName} 技能[{targetSkill.skillName}]使用失败！");
            return false;
        }
    }

    /// <summary>
    /// 添加技能重载：通过技能类型添加技能
    /// </summary>
    /// <param name="type">添加的技能类型</param>
    /// <param name="addLevel">添加的等级</param>
    /// <returns></returns>
    public bool AddSkill(Skills type, int addLevel = 1)
    {
        return AddSkill(SkillFactory.CreateSkill(type,this), addLevel);
    }
    #endregion
    #region 遗物相关方法
    /// <summary>
    /// 添加遗物
    /// </summary>
    /// <param name="relic">要添加的遗物实例</param>
    /// <returns>添加成功返回true</returns>
    public bool AddRelic(Relic relic)
    {
        if (relic == null)
        {
            Debug.LogError($"{mName} 无法添加空遗物！");
            return false;
        }

        // 检查是否超出最大携带数量
        if (RelicList.Count >= maxRelicCount)
        {
            Debug.LogWarning($"{mName} 无法添加遗物[{relic.relicName}]：数量超限（最大{maxRelicCount}个）！");
            return false;
        }

        // 检查是否重复添加同一类型遗物
        if (RelicList.Exists(r => r.GetType() == relic.GetType()))
        {
            Debug.LogWarning($"{mName} 已添加遗物[{relic.relicName}]，不可重复装备！");
            return false;
        }

        // 添加到列表（不执行 OnEquip，仅存储）
        RelicList.Add(relic);
        Debug.Log($"{mName} 获得遗物：{relic.relicName}（战斗开始后自动装备）！");
        return true;
    }

    /// <summary>
    /// 卸下遗物
    /// </summary>
    /// <param name="relic">要移除的遗物实例</param>
    /// <returns>移除成功返回true</returns>
    public bool RemoveRelic(Relic relic)
    {
        if (relic == null)
        {
            Debug.LogError($"{mName} 无法移除空遗物！");
            return false;
        }

        if (!RelicList.Contains(relic))
        {
            Debug.LogWarning($"{mName} 未装备遗物[{relic.relicName}]，无法移除！");
            return false;
        }

        // 若已装备（战斗中），先执行卸下逻辑
        if (relic.isEquipped)
        {
            relic.OnBattleEnd();
        }

        // 从列表移除
        RelicList.Remove(relic);
        Debug.Log($"{mName} 成功移除遗物：{relic.relicName}！");
        return true;
    }

    /// <summary>
    /// 添加遗物重载：通过遗物类型添加遗物
    /// <para>非测试时不建议调用此函数，因为会直接创建一个新的遗物</para>
    /// <para>游戏实际过程同一遗物只有一个</para>
    /// </summary>
    /// <param name="type">遗物类型</param>
    public bool AddRelic(Relics type)
    {
        return AddRelic(RelicFactory.CreateRelic(type));
    }

    #endregion
}

//一些小方法
public partial class Monster
{
    /// <summary>
    /// 有x%的概率返还true
    /// </summary>

    public bool Lucky(float x, string e)
    {
        float a = UnityEngine.Random.Range(0f, 100f);
        if (a < x)
        {
            Debug.Log($" {mName} 触发了概率为 {x}% 的 {e} 事件");
            return true;
        }
        else
            return false;
    }

    /// <summary>
    /// 输出怪物的基本信息
    /// </summary>
    public void PrintMonsterInfo()
    {
        Debug.Log($"怪物名称: {mName}\n" +
          $"弱点属性: {string.Join(", ", weaknesses)}\n" +
          $"抗性属性: {string.Join(", ", resistances)}\n" +
          $"护盾值: {shield}\n" +
          $"生命值/最大生命值: {health}/{maxHealth.ValueI()}\n" +
          $"魔法值/最大魔法值: {magic}/{maxMagic.ValueI()}\n" +
          $"魔力恢复:{reMagic.ValueI()} \n" +
          $"攻击力: {attack.ValueI()}\n" +
          $"防御力/伤害减免率: {defense.ValueI()}/ {relief.Value()}\n" +
          $"暴击率/暴击伤害: {critRate.Value()}/{critDamage.Value()}\n" +
          $"幸运值: {luck.Value()}\n" +
          $"闪避率: {dodge.Value()}\n" +
          $"命中率: {hitRate.Value()}\n" +
          $"是否存活: {isAlive}");
    }

    /// <summary>
    /// 输出怪物的简易信息（核心状态概览）
    /// </summary>
    public void PrintSimpleMonsterInfo()
    {
        Debug.Log($"怪物名称: {mName}\n" +
                  $"护盾值: {shield}/{maxHealth.ValueI()}\n" +
                  $"生命值: {health}/{maxHealth.ValueI()}\n" +
                  $"魔力值: {magic}/{maxMagic.ValueI()}");
    }

    /// <summary>
    /// 攻击某个魔物（重载）
    /// </summary>
    /// <param name="target">目标魔物</param>
    /// <param name="ignoreDefense">是否无视防御力(x)</param>
    /// <param name="ignoreSheil">是否无视护盾值(x)</param>
    /// <param name="canDodge">是否可以闪避(√)</param>
    /// <param name="damageTypes">伤害类型，可以传多个</param>
    public void Attack(Monster target, float damage_, bool ignoreDefense = false, bool ignoreSheil = false, bool canDodge = true, params DamageType[] damageTypes)
    {
        Attack(target, new(damage_, ignoreDefense, ignoreSheil, canDodge, damageTypes));
    }

    /// <summary>
    /// 随机获取一个可执行的主动技能实例（适配AI优先级逻辑）
    /// 规则：80%优先额外攻击技能，20%选普通主动技能；无可用则返回基础攻击
    /// </summary>
    /// <returns>可执行的技能实例</returns>
    public Skill GetRandomUsableSkillInstance()
    {
        // 筛选所有可用主动技能（非被动、魔力足够、未执行主行动）
        List<Skill> allUsableSkills = SkillList
            .Where(skill =>
                !skill.isPassive
                && magic >= skill.MagicExpend // 改用对外可访问的MagicExpend字段
                && !alreadyAction
                && (skill.isExtraAction ? !alreadyExtraAction : true)//额外行动需未执行
                && skill.skillTypeName != Skills.NormalAttack) 
            .ToList();

        if (allUsableSkills.Count == 0)
        {
            // 无可用主动技能：返回基础攻击
            Debug.Log($"{mName} 无可用主动技能，默认使用基础攻击");
            return SkillList.Find(skill => skill.skillTypeName == Skills.NormalAttack);
        }

        // 拆分：额外攻击技能 和 普通主动技能
        List<Skill> extraActionSkills = allUsableSkills
            .Where(skill => skill.isExtraAction)
            .ToList();
        List<Skill> normalActionSkills = allUsableSkills
            .Where(skill => !skill.isExtraAction)
            .ToList();

        // 80%概率优先选额外攻击（仅当有可用时）
        float randomRate = UnityEngine.Random.value;
        if (extraActionSkills.Count > 0 && randomRate < 0.8f)
        {
            int randomIndex = UnityEngine.Random.Range(0, extraActionSkills.Count);
            Skill selectedSkill = extraActionSkills[randomIndex];
            return selectedSkill;
        }

        // 20%概率或无额外攻击时，选普通主动技能
        if (normalActionSkills.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, normalActionSkills.Count);
            Skill selectedSkill = normalActionSkills[randomIndex];
            return selectedSkill;
        }
        else
        {
            return extraActionSkills[0];
        }
    }

    /// <summary>
    /// 随机获取n个不同的可刷新的技能枚举
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public List<Skills> GetRandomSkills(int n)
    {
        /*
        string log = $"[{mName}]AllSkills:";
        foreach (var sk in AllSkills)
        {
            log += sk.ToString() + ",";
        }
        Debug.Log(log);
        */
        if (AllSkills == null || AllSkills.Count == 0)
        {
            return new List<Skills>();
        }

        //创建副本，避免操作时修改原列表
        List<Skills> tempList = new List<Skills>(AllSkills);

        int takeCount = Math.Min(n, tempList.Count);

        if (takeCount <= 0)
        {
            return new List<Skills>();
        }

        //随机打乱列表，取前takeCount个
        var randomSkills = tempList.OrderBy(skill => UnityEngine.Random.value).Take(takeCount).ToList();

        return randomSkills;
    }

    /// <summary>
    /// 重载：随机获取n个不同的可刷新的技能枚举，排除指定技能
    /// </summary>
    /// <param name="n"></param>
    /// <param name="excludeSkills"></param>
    /// <returns></returns>
    public List<Skills> GetRandomSkills(int n, HashSet<Skills> excludeSkills = null)
    {
        /*string s = "";
        foreach(var sk in AllSkills)
        {
            s += sk.ToString() + ",";
        }
        Debug.Log($"[{mName}]AllSkills: {s}");*/

        if (AllSkills == null || AllSkills.Count == 0)
        {
            return new List<Skills>();
        }

        //筛选出 非排除 的技能
        List<Skills> tempList = new List<Skills>(AllSkills);
        if (excludeSkills != null && excludeSkills.Count > 0)
        {
            tempList = tempList.Where(skill => !excludeSkills.Contains(skill)).ToList();
        }
        int takeCount = Math.Min(n, tempList.Count);
        //若排除后无可用技能，直接用全部技能兜底
        if (takeCount <= 0)
        {
            tempList = new List<Skills>(AllSkills); //兜底：用所有技能
            takeCount = Math.Min(n, tempList.Count);
        }
        //随机取技能
        var randomSkills = tempList.OrderBy(skill => UnityEngine.Random.value).Take(takeCount).ToList();
        return randomSkills;
    }
}


