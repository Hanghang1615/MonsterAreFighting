using System.Collections.Generic;
using UnityEngine;

public class ThickSkinned_Passive : Skill, IPassiveSkill
{
    readonly float[] reliefAddPerOld = { 0.03f, 0.05f, 0.08f };

    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        $"每次获得老化时增加{reliefAddPerOld[skillLevel - 1] * 100}%伤害减免\n" +
        $"当前等级：{skillLevel}|无法主动释放";

    public ThickSkinned_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 5, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "皮糙肉厚";
        skillTypeName = Skills.ThickSkinned_Passive;
        factions.Add(Faction.Old);
        factions.Add(Faction.None);
    }

    private void OnGrowingOld(MonsterOldEventArgs args)
    {
        if (args.who != owner)
            return;

        //每次获得老化时，为自身添加对应比例的伤害减免（加区加成）
        owner.relief.RemoveAdditive(this);
        owner.relief.AddAdditive(this, AdditiveType.PreAdd, reliefAddPerOld[skillLevel - 1] * owner.buffManager.GetBuff(BuffType.Old).level);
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
            //取消老化事件订阅，移除所有该技能添加的伤害减免加成
            owner.eventAggregator.Unsubscribe<MonsterOldEventArgs>(OnGrowingOld);
            owner.relief.RemoveAdditive(this);
            isSubscribe = false;
        }
    }
}