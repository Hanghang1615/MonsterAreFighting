using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoreFreezing_Passive : Skill, ISkill<Monster>
{
    public int[] moreLevel = { 1, 2, 2 };

    public override string description =>
        $"【被动】战斗开始时，使敌方魔物的冻结Debuff最大等级+{moreLevel[skillLevel - 1]}\n"
      + "3级时，在战斗开始时为敌方随机魔物添加一层冻结\n"
      + $"当前等级：{skillLevel}|无法主动释放";

    public MoreFreezing_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, unlockLevel: 1, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "多重冻结";
    }

    public bool Execute(Monster _)
    {
        return false;//被动技能无法主动释放
    }

    void MoreFreezing(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            monster.buffManager.GetBuff(BuffType.freezing).maxLevel += moreLevel[skillLevel - 1];
        });
        if(skillLevel == 3)
        {
            Monster target = owner.team.other.GetRandomAliveMonster();
            if (target != null)
            {
                target.AddBuff(owner, BuffType.freezing);
            }
        }
    }

    public override bool OnEquip(Monster monster)
    {
        owner = monster;
        if (!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(MoreFreezing);
            isSubscribe = true;
        }
        return true;
    }
    public override bool OnUnequip()
    {
        if (isSubscribe)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(MoreFreezing);
            isSubscribe = false;
        }
        return base.OnUnequip();
    }
}
