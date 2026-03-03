using System.Collections.Generic;
using UnityEngine;

public class WitheredTreeRebirthSkill : Skill, IActiveSkill<Monster>
{
    const float healCoef = 2f;
    const float shieldCoef = 1f;
    const int addRegenLevel = 3;

    public override string description =>
        $"【单体增益】为目标恢复治愈力×{healCoef}的生命值、添加防御力×{shieldCoef}的护盾值\n" +
        $"为自身添加{addRegenLevel}层再生buff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public WitheredTreeRebirthSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 15, Rarity.Gold, SkillType.SingleBuff, skillLevel)
    {
        magicExpend = new int[] { 55, 55, 55 };
        skillName = "枯树再生";
        skillTypeName = Skills.WitheredTreeRebirthSkill;
        factions.Add(Faction.Speacial);
        typeToAI = BuffSkillTypeAI.Cure;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float healValue = owner.cure.Value() * healCoef;
        float shieldValue = owner.defense.Value() * shieldCoef;

        owner.Heal(owner, healValue, needPublish: false);
        owner.AddShield(owner, shieldValue, needPublish: false);
        owner.AddBuff(owner, BuffType.Regeneration, addLevel: addRegenLevel, needPublish: false);

        return true;
    }
}