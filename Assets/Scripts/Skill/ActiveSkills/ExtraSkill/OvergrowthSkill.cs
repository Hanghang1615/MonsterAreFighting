using System.Collections.Generic;
using UnityEngine;

public class OvergrowthSkill : Skill, IActiveSkill<Team>
{
    readonly int[] addOldLevel = { 2, 3, 3 };
    readonly int[] trueDamage = { 20, 15, 10 };

    public override string description =>
        "【群体增益/额外行动】为自己添加" + $"{addOldLevel[skillLevel - 1]}层老化，\n" +
        $"受到{trueDamage[skillLevel - 1]}点无属性真实伤害\n" +
        "(无视防御力减伤;无视护盾值;不可闪避)\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}" +
        $"【额外行动】:不会结束怪物的行动\n" +
        $"每回合每只怪物只能使用一次额外行动";

    public OvergrowthSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 8, Rarity.Blue, SkillType.TeamBuff, skillLevel)
    {
        magicExpend = new int[] { 25, 25, 20 };
        skillName = "过度生长";
        skillTypeName = Skills.OvergrowthSkill;
        factions.Add(Faction.None);
        factions.Add(Faction.Old);
        isExtraAction = true;
        typeToAI = BuffSkillTypeAI.Buff;
    }

    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        owner.AddBuff(owner, BuffType.Old, addOldLevel[skillLevel - 1], needPublish: false);
        Damage damage = new Damage(trueDamage[skillLevel - 1], true, true, false, DamageType.None);
        owner.Hurt(Attacker.Instance, damage, false);

        return true;
    }
}