using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerfulFreeze_Passive : Skill, ISkill<Monster>
{
    public int[] debuffLevel = { 5, 5, 4 };

    public override string description =>
        $"【被动】当敌方魔物的冻结debuff层数达到{debuffLevel[skillLevel - 1]}层或以上时，" +
        "取消其本回合行动并移除所有冻结debuff\n" +
       $"当前等级：{skillLevel}|无法主动释放";


    public PowerfulFreeze_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price : 10, Rarity.Blue, unlockLevel : 4, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "强效冰冻";
    }

    public bool Execute(Monster _)
    {
        return false;//被动技能无法主动释放
    }

    public void PowerfulFreeze(MonsterBattleStartEventArgs args)
    {
        owner.team.other.ExecuteForAllMonsters((monster) =>
        {
            if(monster == null)
            {
                Debug.LogWarning("PowerfulFreeze_Passive: 目标魔物为空，无法订阅事件！");
                return;
            }
            monster.eventAggregator.Subscribe<MonsterRoundStartEventArgs>(TryToFreezing);
        });
    }

    public void TryToFreezing(MonsterRoundStartEventArgs args)
    {
        if(args.who.buffManager.GetBuff(BuffType.freezing).level >= debuffLevel[skillLevel - 1])
        {
            args.who.alreadyAttacked = true;//取消此次行动的能力
            Debug.Log($"[PowerfulFreeze_Passive]{args.who.mName}的冻结debuff达到{debuffLevel[skillLevel - 1]}层或以上!");
            args.who.RemoveBuff(null, BuffType.freezing, -1);//移除所有冻结debuff
        }
    }

    public override bool OnEquip(Monster monster)
    {
        owner = monster;
        if(!isSubscribe)
        {
            owner.eventAggregator.Subscribe<MonsterBattleStartEventArgs>(PowerfulFreeze);
            isSubscribe = true;
        }
        return true;
    }
    public override bool OnUnequip()
    {
        if(isSubscribe)
        {
            owner.eventAggregator.Unsubscribe<MonsterBattleStartEventArgs>(PowerfulFreeze);
            isSubscribe = false;
        }
        return base.OnUnequip();
    }
}
