using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IcyStrikeSkill : Skill, IActiveSkill<Monster>
{
    private float[] damageCoef = { 1f, 1.2f, 1.4f };
    private string[] descriptionInfo = { "1-2", "2", "2-3" };

    public override string description =>
        $"【单体伤害】对目标造成1次攻击力×{damageCoef[skillLevel-1]}的[水系、魔法]伤害\n" +
        $"为目标添加{descriptionInfo[skillLevel - 1]}层冻结debuff\n" +
        $"随后对目标移除1层冻结" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public IcyStrikeSkill(Monster owner, int skillLevel = 1)
    : base(owner, price: 4, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 40, 40, 40 };
        skillName = "凛寒一击";
        skillTypeName = Skills.IcyStrikeSkill;
        factions.Add(Faction.Speacial);
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, DamageType.Water, DamageType.Magic);
        owner.Attack(target, damage);
        int addLevel = 1;
        switch(skillLevel)
        {
            case 1:
                addLevel = Random.Range(1, 3);//1-2
                break;
            case 2:
                addLevel = 2;
                break;
            case 3:
                addLevel = Random.Range(2, 4);//2-3
                break;
        }
        target.AddBuff(owner,BuffType.Freezing, addLevel);
        target.RemoveBuff(null, BuffType.Freezing, 1);

        return true;
    }
}
