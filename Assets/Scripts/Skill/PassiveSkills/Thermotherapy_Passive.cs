using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thermotherapy_Passive : Skill, IPassiveSkill
{
    private int[] extRemoveLevel = { 3, 4, 5 };
    public override string description =>
        $"【被动】在为队友移除冻伤debuff时会额外移除{extRemoveLevel}层\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public Thermotherapy_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, unlockLevel: 0, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 设置技能消耗魔力
        skillName = "保温疗法";
        skillTypeName = Skills.CritHeal_Passive;
        factions.Add(Faction.Cure);
    }

    private void OnBuffRemove(MonsterRemoveBuffEventArgs args)
    {
        if (args.cause != owner || !args.who.isAlive)return;
            
        if (args.type == BuffType.Frostbite)
        {
            //不发布事件，以免递归调用
            args.who.RemoveBuff(owner, BuffType.Frostbite, extRemoveLevel[skillLevel - 1], false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe)
        {
            owner.team.ExecuteForAllMonsters(monster =>
            {
                monster.eventAggregator.Subscribe<MonsterRemoveBuffEventArgs>(OnBuffRemove);
            });
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe)
        {
            owner.team.ExecuteForAllMonsters(monster =>
            {
                monster.eventAggregator.Unsubscribe<MonsterRemoveBuffEventArgs>(OnBuffRemove);
            });
            isSubscribe = false;
        }
    }
}
