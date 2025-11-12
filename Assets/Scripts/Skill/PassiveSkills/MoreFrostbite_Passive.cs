using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class MoreFrostbite_Passive : Skill, ISkill<Monster>
{
    public int[] moreLevel = { 5, 10, 10 };

    public override string description =>
        $"【被动】战斗开始时，使敌方魔物的冻结Debuff最大等级+{moreLevel[skillLevel - 1]}\n"
      + "3级时，在战斗开始时为敌方随机魔物添加5层冻伤\n"
      + $"当前等级：{skillLevel}|无法主动释放";

    public MoreFrostbite_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, unlockLevel: 1, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "多重冻伤";
    }

    public bool Execute(Monster _)
    {
        return false;//被动技能无法主动释放
    }

    void MoreFrosybite(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            monster.buffManager.GetBuff(BuffType.frostbite).maxLevel += moreLevel[skillLevel - 1];
        });
        if (skillLevel == 3)
        {
            Monster target = owner.team.other.GetRandomAliveMonster();
            if (target != null)
            {
                target.AddBuff(owner, BuffType.frostbite, 5);
            }
        }
    }

    public override bool OnEquip(Monster monster)
    {
        owner = monster;
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(MoreFrosybite);
            isSubscribe = true;
        }
        return true;
    }
    public override bool OnUnequip()
    {
        if (isSubscribe)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(MoreFrosybite);
            isSubscribe = false;
        }
        return base.OnUnequip();
    }
}
