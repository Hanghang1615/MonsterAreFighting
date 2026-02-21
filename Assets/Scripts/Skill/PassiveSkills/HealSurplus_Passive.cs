using System;
using UnityEngine;


public class HealSurplus_Passive : Skill, IPassiveSkill
{
    private float[] convertRatio = { 0.7f, 0.8f, 0.9f };

    public override string description =>
        $"【被动】治疗友方时，若治疗量超过目标当前缺失生命值，多余部分的{convertRatio[skillLevel - 1] * 100}%将转换为护盾\n"
      + $"当前等级：{skillLevel}|无法主动释放";

    public HealSurplus_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 8, Rarity.Blue, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "治疗过剩";
        skillTypeName = Skills.HealSurplus_Passive;
        factions.Add(Faction.Cure);
        factions.Add(Faction.None);
    }


    private void OnBattleStart(MonsterBattleStartEventArgs args)
    {
        owner.team.ExecuteForAllMonsters(monster =>
        {
            monster.eventAggregator.Subscribe<MonsterHealEventArgs>(OnMonsterHeal);
        });
    }

    private void OnMonsterHeal(MonsterHealEventArgs args)
    { 
        if (args.cause != owner || !args.who.isAlive)
            return;
        int missingHealth = args.who.maxHealth.ValueI() - args.who.health;

        if (args.hp <= missingHealth)
            return;

        float shieldValue = (args.hp - missingHealth) * convertRatio[skillLevel - 1];
        shieldValue = Mathf.Max(1, Mathf.RoundToInt(shieldValue)); // 确保至少1点护盾
        args.who.AddShield(owner, shieldValue);
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(OnBattleStart);
            isSubscribe = false;
        }
    }
}