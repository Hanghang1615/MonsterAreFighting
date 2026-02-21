using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgeBurst_Passive : Skill, IPassiveSkill
{
    private int[] damagePerStack = { 5, 7, 10 };

    public override string description =>
        $"【被动】获得老化能力（每回合增加一层老化）\n" +
        $"回合结束时，对敌方全队造成老化层数×{damagePerStack[skillLevel - 1]}点无属性伤害\n" +
        $"(无视防御力减伤；不可闪避)\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public AgeBurst_Passive(Monster owner, int skillLevel = 1)
        : base(owner, price: 6, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "年龄爆破";
        skillTypeName = Skills.AgeBurst_Passive;
        factions.Add(Faction.Old);
        factions.Add(Faction.None);
    }

    void OnMonsterRoundEnd(MonsterRoundEndEventArgs args)
    {
        int oldLevel = owner.buffManager.GetBuff(BuffType.Old).level;
        if (oldLevel <= 0) return;

        float totalDamage = oldLevel * damagePerStack[skillLevel - 1];
        Damage damage = new Damage(totalDamage, true, false, false, DamageType.None);
        owner.team.other.ExecuteForAllMonsters(monster => owner.Attack(monster, damage));
    }


    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.OldMode = true;
            owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnMonsterRoundEnd);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe)
        {
            owner.OldMode = false;
            owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnMonsterRoundEnd);
            isSubscribe = false;
        }
    }
}