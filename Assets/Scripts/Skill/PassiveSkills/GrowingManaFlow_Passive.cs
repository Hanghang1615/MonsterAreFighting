using System.Collections.Generic;
using UnityEngine;

public class GrowingManaFlow_Passive : Skill, IPassiveSkill
{
    readonly int[] magicAdd = { 10, 15, 20 };

    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        "每叠加3层老化时为自己添加1层魔力输送\n" +
        $"并为自己添加{magicAdd[skillLevel - 1]}点魔力\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public GrowingManaFlow_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 8, Rarity.Blue, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "渐生魔力";
        skillTypeName = Skills.GrowingManaFlow_Passive;
        factions.Add(Faction.Old);
        factions.Add(Faction.ReMagic);
        factions.Add(Faction.None);
    }

    private void OnGrowingOld(MonsterOldEventArgs args)
    {
        if (args.who != owner)
            return;
        int level = args.who.buffManager.GetBuff(BuffType.Old).level;
        //每叠加3层老化时触发效果
        if (level > 0 && level % 3 == 0)
        {
            owner.AddBuff(null, BuffType.GiveMagic, addLevel: 1, needPublish: false);
            owner.AddMagic(null, magicAdd[skillLevel - 1], needPublish: false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            owner.OldMode = true;
            owner.eventAggregator.Subscribe<MonsterOldEventArgs>(OnGrowingOld);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.OldMode = false;
            owner.eventAggregator.Unsubscribe<MonsterOldEventArgs>(OnGrowingOld);
            isSubscribe = false;
        }
    }
}