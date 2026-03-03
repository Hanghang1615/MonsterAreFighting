using System.Collections.Generic;
using UnityEngine;

public class ElementalAxeSkill : Skill, IActiveSkill<Monster>
{
    readonly float[] damageCoef = { 0.75f, 0.8f, 0.85f };
    readonly int[] bleedAddBase = { 1, 1, 1 };
    private readonly List<DamageType> randomElements = new() { DamageType.Fire, DamageType.Water, DamageType.Wind, DamageType.Dirt };

    public override string description =>
        $"【单体伤害】对目标造成2次攻击力×{damageCoef[skillLevel - 1]}的[随机元素、物理]伤害\n" +
        $"(随机元素：火/水/风/土中随机一种)\n" +
        $"必定为目标添加{bleedAddBase[skillLevel - 1]}层流血debuff\n" +
        $"如果随机的元素是目标的弱点则额外添加一层流血debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";

    public ElementalAxeSkill(Monster owner, int skillLevel = 1)
        : base(owner, price: 6, Rarity.Green, SkillType.SingleAtk, skillLevel)
    {
        magicExpend = new int[] { 50, 50, 50 };
        skillName = "元素飞斧";
        skillTypeName = Skills.ElementalAxeSkill;
        factions.Add(Faction.Physical);
        factions.Add(Faction.Atk);
        factions.Add(Faction.Bleeding);
        typeToAI = BuffSkillTypeAI.Other;
    }

    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;

        // 随机选择一种元素类型
        DamageType randomElement = randomElements[UnityEngine.Random.Range(0, randomElements.Count)];
        float singleDamage = owner.attack.Value() * damageCoef[skillLevel - 1];
        Damage damage = new Damage(singleDamage, false, false, true, randomElement, DamageType.Physical);

        // 造成2次伤害
        for (int i = 0; i < 2; i++)
        {
            owner.Attack(target, damage);
        }

        // 计算流血添加层数
        int bleedAdd = bleedAddBase[skillLevel - 1];
        if (target.weaknesses.Contains(randomElement))
        {
            bleedAdd++;
        }

        // 添加流血debuff
        target.AddBuff(owner, BuffType.Bleeding, bleedAdd);

        return true;
    }
}