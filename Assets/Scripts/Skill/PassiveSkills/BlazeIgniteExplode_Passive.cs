using System;
using UnityEngine;

public class BlazeIgniteExplode_Passive : Skill, IPassiveSkill
{
    private int[] fireMaxLevelAdd = { 5, 10, 10 };
    private float[] igniteProbability = { 33f, 50f, 66f };
    private float[] explodeDamageCoef = { 0.33f, 0.5f, 0.66f };
    private int[] explodeFireLayers = { 6, 8, 10 };

    public override string description =>
        $"【被动】熔岩史莱姆专属技能\n" +
        $"战斗开始时，使敌方所有魔物的着火debuff最大等级+{fireMaxLevelAdd[skillLevel - 1]}\n" +
        $"每次攻击有{igniteProbability[skillLevel - 1]}%几率为目标添加2层着火debuff\n" +
        $"自身死亡后，对敌方每个魔物造成自身最大生命值×{explodeDamageCoef[skillLevel - 1]}的火系伤害，" +
        $"并添加{explodeFireLayers[skillLevel - 1]}层着火debuff\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public BlazeIgniteExplode_Passive(Monster owner, int skillLevel = 1)
        : base(owner, price: 6, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "燃爆殉身";
        skillTypeName = Skills.BlazeIgniteExplode_Passive;
        factions.Add(Faction.Speacial);
    }

    /// <summary>
    /// 战斗开始时触发：提升敌方着火debuff最大等级
    /// </summary>
    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        if (owner.team?.other == null) return;

        // 对敌方所有魔物添加着火debuff最大等级加成
        owner.team.other.ExecuteForAllMonsters(enemy =>
        {
            //Fire_DeBuff fire_ = enemy.buffManager.GetBuff(BuffType.Fire) as Fire_DeBuff;
            enemy.buffManager.GetBuff(BuffType.Fire).maxLevel += fireMaxLevelAdd[skillLevel - 1];
        });
    }

    /// <summary>
    /// 攻击时触发：概率添加着火debuff
    /// </summary>
    private void OnMonsterAttack(MonsterAttackEventArgs args)
    {
        // 仅处理自身发起的攻击
        if (args.who != owner) return;

        float finalProb = igniteProbability[skillLevel - 1] * owner.luck.Value();
        if (owner.Lucky(finalProb, "攻击附加着火debuff"))
        {
            args.target.AddBuff(owner, BuffType.Fire, addLevel: 2);
        }
    }

    /// <summary>
    /// 自身死亡时触发：爆炸伤害+附加着火debuff
    /// </summary>
    private void OnMonsterDeath(MonsterDeathEventArgs args)
    {
        if (args.who != owner || owner.team?.other == null) return;

        float explodeDamage = owner.maxHealth.Value() * explodeDamageCoef[skillLevel - 1];
        Damage explosion = new Damage(explodeDamage, DamageType.Fire);
        bool otherTeamMembersAllDead = true;
        owner.team.ExecuteForAllMonsters(monster =>
        {
            if (monster != args.who)
            {
                if (monster.isAlive)
                {
                    //只要有一个其他队员还活着，就不满足全队阵亡的条件
                    otherTeamMembersAllDead = false;
                }
            }
        });
        //最后一个死亡时不触发爆炸伤害
        if(!otherTeamMembersAllDead)
        {
            // 对敌方所有魔物造成伤害并添加着火debuff
            owner.team.other.ExecuteForAllMonsters(enemy =>
            {
                if (enemy.isAlive)
                {
                    enemy.Hurt(owner, explosion);
                    enemy.AddBuff(owner, BuffType.Fire, addLevel: explodeFireLayers[skillLevel - 1]);
                }
            });
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            // 订阅战斗开始、攻击、自身死亡事件
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnMonsterAttack);
            owner.eventAggregator.Subscribe<MonsterDeathEventArgs>(OnMonsterDeath);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            // 取消所有事件订阅
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnMonsterAttack);
            owner.eventAggregator.Unsubscribe<MonsterDeathEventArgs>(OnMonsterDeath);
            isSubscribe = false;
        }
    }
}