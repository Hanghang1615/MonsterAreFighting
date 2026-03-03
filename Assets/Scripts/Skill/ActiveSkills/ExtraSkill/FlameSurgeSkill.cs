using System.Collections.Generic;
using UnityEngine;

public class FlameSurgeSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] fireLevelMulti = { 1.75f, 2f, 2f };
    const int defaultFireLevel = 3;

    public override string description =>
        $"【单体伤害/额外行动】若目标有着火debuff，则将着火层数×{fireLevelMulti[skillLevel - 1]}（向上取整）\n" +
        $"否则施加{defaultFireLevel}层着火debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}\n" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public FlameSurgeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 25, 25, 20 };
        skillName = "火焰涌动";
        skillTypeName = Skills.FlameSurgeSkill;
        factions.Add(Faction.None);
        factions.Add(Faction.Burn);
        isExtraAction = true;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        int currentFireLevel = target.buffManager.GetBuff(BuffType.Fire).level;

        if (currentFireLevel > 0)
        {
            // 着火层数乘法计算（向上取整）
            int newFireLevel = Mathf.CeilToInt(currentFireLevel * fireLevelMulti[skillLevel - 1]);
            if (newFireLevel > target.buffManager.GetBuff(BuffType.Fire).maxLevel) 
            {
                newFireLevel = target.buffManager.GetBuff(BuffType.Fire).maxLevel;
            }
            int addLevel = newFireLevel - currentFireLevel;
            if (addLevel > 0)
            {
                target.AddBuff(owner, BuffType.Fire, addLevel: addLevel, needPublish: false);
            }
        }
        else
        {
            // 无着火debuff时施加基础层数
            target.AddBuff(owner, BuffType.Fire, addLevel: defaultFireLevel, needPublish: false);
        }

        return true;
    }
}