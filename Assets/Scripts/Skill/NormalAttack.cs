using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class NormalAttack : Skill, IActiveSkill<Monster>
{
    public override string description =>
        "【单体伤害】对目标造成1次自身攻击力点无属性伤害\n" +
        "不消耗魔力";
    public NormalAttack(Monster owner, int skillLevel = 1)
        : base(owner, price: 0, Rarity.White, SkillType.SingleAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 }; // 普通攻击不消化魔力
        skillName = "普通攻击";
        skillTypeName = Skills.NormalAttack;
        factions.Add(Faction.Speacial);
    }


    public bool Execute(Monster target)
    {
        if (!Check(target)) return false;
        Damage damage = new(owner.attack.Value(), false, false, true, DamageType.None);
        owner.Attack(target, damage);
        return true;
    }
}
