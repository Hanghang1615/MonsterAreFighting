using System.Collections.Generic;
using UnityEngine;

public class Energized_Passive : Skill, IPassiveSkill
{
    readonly int[] energyAdd = { 2, 3, 5 };

    public override string description =>
        $"【被动】造成暴击时为自身增加{energyAdd[skillLevel - 1]}层能量\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public Energized_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "能量焕发";
        skillTypeName = Skills.Energized_Passive;
        factions.Add(Faction.Crit);
        factions.Add(Faction.None);
        factions.Add(Faction.Energy);
    }

    private void OnMonsterAttack(MonsterAttackEventArgs args)
    {
        if (args.damage.isCrit)
        {
            owner.AddBuff(null, BuffType.Energy, addLevel: energyAdd[skillLevel - 1], needPublish: false);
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