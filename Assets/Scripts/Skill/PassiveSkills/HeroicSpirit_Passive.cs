using System.Collections.Generic;
using UnityEngine;

public class HeroicSpirit_Passive : Skill, IPassiveSkill
{
    readonly int[] magicRecover = { 4, 5, 6 };

    public override string description =>
        $"【被动】造成暴击时立刻恢复{magicRecover[skillLevel - 1]}点魔力值\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public HeroicSpirit_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "英雄气概";
        skillTypeName = Skills.HeroicSpirit_Passive;
        factions.Add(Faction.Crit);
        factions.Add(Faction.None);
        factions.Add(Faction.ReMagic);
    }

    private void OnMonsterAttack(MonsterAttackEventArgs args)
    {
        if (args.damage.isCrit)
        {
            owner.AddMagic(null, magicRecover[skillLevel - 1], needPublish: false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            owner.eventAggregator.Subscribe<MonsterAttackEventArgs>(OnMonsterAttack);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterAttackEventArgs>(OnMonsterAttack);
            isSubscribe = false;
        }
    }
}