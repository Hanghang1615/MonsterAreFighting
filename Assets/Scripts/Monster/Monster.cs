using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// 魔物
/// </summary>
// 基础
public partial class Monster : ITeamOrMonster
{
    #region 基础属性

    public readonly EventAggregator eventAggregator = new();

    [Header("基础属性")]
    public Data maxHealth = new(500);   //最大生命值
    public Data maxMagic = new(120);    //最大魔力值
    public Data attack = new(60);       //攻击力
    public Data defense = new(50);      //防御力
    public Data reMagic = new(40);      //魔力恢复
    public Data cure = new(50);         //治愈力
    public Data critRate = new(0.1f);   //暴击率(f)
    public Data critDamage = new(1.5f); //暴击伤害倍率(f)
    public Data relief = new(0.2f);     //伤害减免（所到的伤害=伤害-防御力*伤害减免）(f)
    public Data luck = new(1);          //幸运值(f)
    public Data dodge = new(0);         //闪避率(%)
    public Data hitRate = new(100);     //命中率(%)

    public int exp = 0;//经验
    
    // 只读，从n-1级升到n级需要经验n点
    public int level => exp <= 0 ? 0 : (int)((Mathf.Sqrt(1 + 8 * exp) - 1) / 2);


    public string mName = "父类";
    /// <summary>
    /// 回合内是否已进行过攻击
    /// </summary>
    public bool alreadyAttacked;

    [Header("当前状态")]
    public int health;
    public int magic;
    public int shield;
    public bool isAlive;

    [Header("其他属性")]
    public readonly List<DamageType> weaknesses = new List<DamageType>();
    public readonly List<DamageType> resistances = new List<DamageType>();

    public BuffManager buffManager;

    public readonly List<Skill> SkillList = new List<Skill>();//技能列表
    public readonly List<Skill> AllSkillList = new List<Skill>();//总技能池

    public int maxRelicCount = 3; // 最大携带遗物数量
    public readonly List<Relic> equippedRelics = new List<Relic>(); // 已装备的遗物列表

    public Team team;//所属队伍

    #endregion
    public Monster() { }
    /// <summary>
    /// 魔物初始化
    /// </summary>
    public virtual void Initialize()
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
        health = maxHealth.ValueI();
        magic = maxMagic.ValueI();
        shield = 0;

        buffManager = new BuffManager(this);
        buffManager.initialize();

    }

    /// <summary>
    /// 回合开始
    /// </summary>
    public virtual void RoundStart()
    {
        if (!isAlive) return;
        alreadyAttacked = false;
        MonsterRoundStartEventArgs e = new MonsterRoundStartEventArgs() { who = this };
        eventAggregator.Publish(ref e);

        if (alreadyAttacked) return;
        AddMagic(null, reMagic.Value());
    }

    /// <summary>
    /// 战斗开始
    /// </summary>
    public virtual void BattleStart()
    {
        Initialize();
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
        MonsterBattleEndEventArgs e = new MonsterBattleEndEventArgs() { who = this };
        eventAggregator.Publish(ref e);
        eventAggregator.ClearAllSubscribers();
    }

    //private void Start() { }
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
        if (damage.canDodge && Lucky(dodge * luck, "闪避"))
        {
            Debug.Log($" {mName} 躲开了 {cause.mName} 的攻击!");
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

        if (health < 0)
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
        if (!Lucky(hitRate * luck, "命中"))
        {
            Debug.Log($" {mName} 打歪了...");
            return;
        }

        if(needPublish)
        {
            var attackArgs = new MonsterAttackEventArgs { who = this, target = target, damage = damage };
            eventAggregator.Publish(ref attackArgs);
            damage = attackArgs.damage;
        }

        damage.value = Mathf.Floor(damage.value);
        Debug.Log($" {mName} 对 {target.mName} 发动了伤害为 {damage.value} 的攻击!");
        target.Hurt(this, damage);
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
        cause ??= Attacker.Instance;

        if(needPublish)
        {
            var healArgs = new MonsterHealEventArgs { who = this, cause = cause, hp = hp };
            eventAggregator.Publish(ref healArgs);
            hp = healArgs.hp;
        }
        
        Debug.Log($" {cause.mName} 为 {mName} 恢复了 {hp} 点生命值!");
        health += (int)hp;
        health = Math.Min(health, maxHealth.ValueI());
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
            var magicExpendArgs = new MonsterMagicExpendEventArgs { magic = m };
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
        isAlive = false;
        Debug.Log($" {mName} 已永远离开了我们");

        MonsterDeathEventArgs e = new();
        eventAggregator.Publish(ref e);

        eventAggregator.ClearAllSubscribers();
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
                    times = times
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
    /// <typeparam name="TSkill">技能类型（必须继承 Skill，且有 Monster 为参数的构造函数）</typeparam>
    /// <param name="skillLevel">初始技能等级（新学习时生效，默认1级）</param>
    /// <param name="addLevel">已学会时叠加的等级（默认0级，不叠加）</param>
    /// <returns>添加成功返回true</returns>
    public bool AddSkill<TSkill>(int skillLevel = 1, int addLevel = 0, bool needPublish = true) where TSkill : Skill
    {
        Type skillType = typeof(TSkill);
        Skill existingSkill = SkillList.Find(skill => skill.GetType() == skillType);

        //已拥有该技能，叠加等级
        if (existingSkill != null)
        {
            addLevel = Mathf.Max(addLevel, 0);
            if (addLevel <= 0 || existingSkill.skillLevel == 3)
            {
                Debug.Log($"{mName} 已学会[{existingSkill.skillName}]！");
                return false;
            }

            existingSkill.skillLevel += addLevel; // 利用skillLevel的set访问器自动限制1-3级

            // 输出日志（显示实际最终等级）
            Debug.Log($"{mName} 已学会[{existingSkill.skillName}]，叠加{addLevel}级，最终等级：{existingSkill.skillLevel}");
            return true;
        }

        //未拥有该技能，新建技能实例

        // 查找构造函数（参数为 Monster,int）
        var constructor = skillType.GetConstructor(new[] { typeof(Monster), typeof(int) });
        if (constructor == null)
        {
            Debug.LogError($"{skillType.Name} 缺少[public 构造函数(Monster owner,int skillLevel)]，无法创建实例！");
            return false;
        }

        //动态创建技能实例
        Skill newSkill = (Skill)constructor.Invoke(new object[] { this, skillLevel });

        if(needPublish)
        {
            var addSkillArgs = new MonsterAddSkillEventArgs
            {
                who = this,
                skillType = skillType
            };
            eventAggregator.Publish(ref addSkillArgs);
        }
        

        newSkill.OnEquip(this);//装备时触发，用于被动技能绑定事件等
        //添加到列表
        SkillList.Add(newSkill);
        Debug.Log($"{mName} 成功学会技能：{skillLevel}级[{newSkill.skillName}]");
        return true;
    }

    /// <summary>
    /// 删除技能（遗忘技能）
    /// </summary>
    /// <typeparam name="TSkill">要删除的技能类型（必须继承 Skill）</typeparam>
    /// <returns>删除成功返回true，未找到返回false</returns>
    public bool RemoveSkill<TSkill>() where TSkill : Skill
    {
        Type skillType = typeof(TSkill);

        // 查找技能列表中该类型的技能
        Skill skillToRemove = SkillList.Find(skill => skill.GetType() == skillType);
        if (skillToRemove == null)
        {
            Debug.Log($"{mName} 未拥有技能[{skillType.Name}]，无法删除！");
            return false;
        }

        skillToRemove.OnUnequip();//移除时触发，用于解绑事件等
        // 从列表中移除
        SkillList.Remove(skillToRemove);
        Debug.Log($"{mName} 成功遗忘技能：{skillToRemove.skillName}");
        return true;
    }

    /// <summary>
    /// 删除技能重载：通过技能索引删除技能
    /// </summary>
    /// <param name="skillIndex">技能列表中的索引</param>
    /// <returns>删除成功返回true</returns>
    public bool RemoveSkill(int skillIndex)
    {
        if (skillIndex < 0 || skillIndex >= SkillList.Count)
        {
            return false;
        }

        Skill removedSkill = SkillList[skillIndex];
        removedSkill.OnUnequip();//移除时触发，用于解绑事件等
        SkillList.RemoveAt(skillIndex);
        Debug.Log($"{mName} 成功遗忘技能：{removedSkill.skillName}");
        return true;
    }

    /// <summary>
    /// 使用指定技能
    /// </summary>
    /// <param name="target">技能目标（单体魔物）</param>
    /// <returns>使用成功返回true，失败返回false</returns>
    public bool UseSkill<TSkill, T>(T target,bool needPublish = true)
        where T : class, ITeamOrMonster
        where TSkill : Skill, ISkill<T>
    {

        // 查找技能列表中该类型的技能
        Skill targetSkill = SkillList.Find(skill => skill.GetType() == typeof(TSkill));
        if (targetSkill == null)
        {
            Debug.Log($"{mName} 未学会该技能！");
            return false;
        }

        // 泛型约束已保证是 ISkill <T>，直接强转
        ISkill<T> skillWithExecute = (ISkill<T>)targetSkill;
        Debug.Log($"{mName} 尝试使用技能[{targetSkill.skillName}]！");

        // 先执行技能，再根据结果决定是否发布事件
        bool skillExecuteSuccess = skillWithExecute.Execute(target);

        // 只有技能执行成功，才发布「技能使用事件」
        if (skillExecuteSuccess && needPublish)
        {
            var useSkillArgs = new MonsterUseSkillEventArgs
            {
                who = this,
                skillType = typeof(TSkill),
                target = target
            };
            eventAggregator.Publish(ref useSkillArgs);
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
    /// 使用指定技能重载：通过技能索引使用技能
    /// </summary>
    /// <param name="skillIndex">技能列表中的索引（从0开始）</param>
    /// <param name="target">技能目标</param>
    /// <returns>使用成功返回true</returns>
    public bool UseSkill<T>(int skillIndex, T target) where T : class, ITeamOrMonster
    {
        if (skillIndex < 0 || skillIndex >= SkillList.Count)
        {
            Debug.Log($"{mName} 技能索引无效！索引：{skillIndex}，技能总数：{SkillList.Count}");
            return false;
        }

        Skill targetSkill = SkillList[skillIndex];



        // 泛型约束已保证是 ISkill <T>，直接强转
        ISkill<T> skillWithExecute = (ISkill<T>)targetSkill;
        Debug.Log($"{mName} 尝试使用技能[{targetSkill.skillName}]！");

        // 先执行技能，再判断是否发布事件
        bool skillExecuteSuccess = skillWithExecute.Execute(target);

        if (skillExecuteSuccess)
        {
            // 发布“使用技能”事件
            var useSkillArgs = new MonsterUseSkillEventArgs
            {
                who = this,
                skillType = targetSkill.GetType(),
                target = target
            };
            eventAggregator.Publish(ref useSkillArgs);
            Debug.Log($"{mName} 技能[{targetSkill.skillName}]使用成功！");
            return true;
        }
        else
        {
            Debug.Log($"{mName} 技能[{targetSkill.skillName}]使用失败！");
            return false;
        }
    }
    #endregion
    #region 遗物相关方法
    /// <summary>
    /// 泛型添加遗物（参考 AddSkill 逻辑）
    /// 自动创建遗物实例+装备，无需传入实例，直接用类型调用
    /// </summary>
    /// <typeparam name="TRelic">要添加的遗物类型（必须继承 Relic）</typeparam>
    /// <returns>添加+装备成功返回true，失败返回false</returns>
    public bool AddRelic<TRelic>() where TRelic : Relic
    {
        Type relicType = typeof(TRelic);

        //是否超出最大携带数量
        if (equippedRelics.Count >= maxRelicCount)
        {
            Debug.LogWarning($"{mName} 无法添加[{relicType.Name}]：数量超限！");
            return false;
        }
        //是否重复装备同一类型遗物
        if (equippedRelics.Exists(r => r.GetType() == relicType))
        {
            Debug.LogWarning($"{mName} 已装备[{relicType.Name}]，无需重复添加！");
            return false;
        }
        //遗物类型是否有公开无参构造函数
        var constructor = relicType.GetConstructor(Type.EmptyTypes);
        if (constructor == null)
        {
            Debug.LogError($"{relicType.Name} 缺少公开无参构造函数，无法创建实例！");
            return false;
        }
        // 直接反射创建普通类实例（不用AddComponent）

        TRelic newRelic = (TRelic)constructor.Invoke(null);

        //绑定到当前魔物
        bool equipSuccess = newRelic.OnEquip(this);
        if (equipSuccess)
        {
            equippedRelics.Add(newRelic);
            Debug.Log($"{mName} 获得遗物：{newRelic.relicName}！");
            return true;
        }
        else
        {
            Debug.LogError($"{mName} 添加{relicType.Name}失败！");
            return false;
        }
    }

    /// <summary>
    /// 泛型卸下遗物（参考 RemoveSkill 逻辑）
    /// 通过类型卸下对应遗物，无需传入实例
    /// </summary>
    /// <typeparam name="TRelic">要卸下的遗物类型</typeparam>
    /// <returns>卸下成功返回true，未找到返回false</returns>
    public bool RemoveRelic<TRelic>() where TRelic : Relic
    {
        Type relicType = typeof(TRelic);

        // 是否已装备的该类型遗物
        Relic relicToRemove = equippedRelics.Find(r => r.GetType() == relicType);
        if (relicToRemove == null)
        {
            Debug.LogWarning($"{mName} 未装备[{relicType.Name}]，无法卸下！");
            return false;
        }
        // 调用之前的卸下方法
        bool unequipSuccess = relicToRemove.OnUnequip();
        if (unequipSuccess)
        {
            // 卸下后销毁遗物对象
            equippedRelics.Remove(relicToRemove);
            Debug.Log($"{mName} 成功卸下遗物：{relicToRemove.relicName}！");
            return true;
        }
        return false;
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
          $"生命值/最大生命值: {health}/{maxHealth.ValueI()}\n" +
          $"魔法值/最大魔法值: {magic}/{maxMagic.ValueI()}\n" +
          $"魔力恢复:{reMagic.ValueI()} \n" +
          $"护盾值: {shield}\n" +
          $"攻击力: {attack.ValueI()}\n" +
          $"防御力/伤害减免率: {defense.ValueI()}/ {relief.Value()}\n" +
          $"暴击率/暴击伤害: {critRate.Value()}/{critDamage.Value()}\n" +
          $"幸运值: {luck.Value()}\n" +
          $"闪避率: {dodge.Value()}\n" +
          $"命中率: {hitRate.Value()}\n" +
          $"弱点属性: {string.Join(", ", weaknesses)}\n" +
          $"抗性属性: {string.Join(", ", resistances)}\n" +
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

    public Monster(string name)
    {
        this.mName = name;
    }


    /*public void Attack(Monster target, float damage_, params DamageType[] damageTypes)
    {
        Attack(target, new(damage_, damageTypes));
    }
    */
}