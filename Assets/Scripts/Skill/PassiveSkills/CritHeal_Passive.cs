using System;
using UnityEngine;

public class CritHeal_Passive : Skill, ISkill<Monster>
{
    private float[] critRateBonus = { 0f, 0.05f, 0.1f };
    private float[] critMultiplierBonus = { 0f, 0.05f, 0.1f };

    public override string description =>
        $"【被动】有暴击率(+{critRateBonus[skillLevel - 1] * 100}%)的概率将治疗量×暴击伤害倍率(+{critMultiplierBonus[skillLevel - 1] * 100}%)\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public CritHeal_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 8, Rarity.Blue, unlockLevel: 2, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "暴击治疗";
    }


    public bool Execute(Monster _)
    {
        return false;//被动技能无法主动释放
    }

    private float GetFinalCritRate()
    {
        float baseCritRate = owner == null ? 0f : owner.critRate.Value();
        return baseCritRate + critRateBonus[skillLevel - 1];
    }


    private float GetFinalCritMultiplier()
    {
        float baseCritDamage = owner == null ? 1f : owner.critDamage.Value();
        return baseCritDamage + critMultiplierBonus[skillLevel - 1];
    }

    private void OnMonsterHeal(MonsterHealEventArgs args)
    {
        if (args.cause != owner || !args.who.isAlive)
            return;

        if (owner.Lucky(GetFinalCritRate() * 100, "暴击治疗"))
        {
            args.hp *= GetFinalCritMultiplier(); // 提升治疗量
        }
    }

    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        owner.team.ExecuteForAllMonsters(monster =>
        {
            // 高优先级订阅，确保在其他治疗相关效果之前处理
            monster.eventAggregator.Subscribe<MonsterHealEventArgs>(OnMonsterHeal, priority: 3);
        });
    }


    public override bool OnEquip(Monster monster)
    {
        owner = monster;
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            isSubscribe = true;
        }
        return true;
    }


    public override bool OnUnequip()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            isSubscribe = false;
        }
        return base.OnUnequip();
    }
}