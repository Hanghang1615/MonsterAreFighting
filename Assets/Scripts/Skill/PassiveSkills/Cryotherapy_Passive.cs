using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cryotherapy_Passive : Skill, IPassiveSkill
{
    private int[] extRemoveLevel = { 3, 4, 5 };

    public override string description =>
        $"【被动】在为队友移除着火debuff时会额外移除{extRemoveLevel[skillLevel - 1]}层\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public Cryotherapy_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, unlockLevel: 0, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = 0; // 被动技能无魔力消耗
        skillName = "低温疗法";
        skillTypeName = Skills.Cryotherapy_Passive;
        factions.Add(Faction.Cure);
    }

    private void OnBuffRemove(MonsterRemoveBuffEventArgs args)
    {
        if (args.cause != owner || !args.who.isAlive)
            return;
        if (args.type == BuffType.Fire)
        {
            //不发布事件，以免递归调用
            args.who.RemoveBuff(owner, BuffType.Fire, extRemoveLevel[skillLevel - 1], false);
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