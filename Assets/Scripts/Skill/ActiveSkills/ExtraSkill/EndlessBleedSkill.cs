using System.Collections.Generic;
using UnityEngine;

public class EndlessBleedSkill : Skill, IActiveSkill<Monster>
{
    readonly int[] bleedLevelThreshold = { 3, 2, 1 };

    public override string description =>
        $"【单体伤害/额外行动】若目标有流血debuff，则为目标施加1层流血\n" +
        $"若目标流血层数大于{bleedLevelThreshold[skillLevel - 1]}，则为目标施加1层无力\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}\n" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public EndlessBleedSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 4, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 10, 10, 10 };
        skillName = "血流不止";
        skillTypeName = Skills.EndlessBleedSkill;
        factions.Add(Faction.None);
        factions.Add(Faction.Bleeding);
        isExtraAction = true;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        int bleedLevel = target.buffManager.GetBuff(BuffType.Bleeding).level;

        // 目标有流血debuff则添加1层
        if (bleedLevel > 0)
        {
            target.AddBuff(owner, BuffType.Bleeding, addLevel: 1);
        }

        // 流血层数达标则添加无力
        if (bleedLevel > bleedLevelThreshold[skillLevel - 1])
        {
            target.AddBuff(owner, BuffType.Weakness, addLevel: 1);
        }

        return true;
    }
}