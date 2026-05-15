using System.Collections.Generic;
using UnityEngine;

public class PerpetualIceberg_Passive : Skill, IPassiveSkill
{
    readonly int[] addLevel = { 1, 2, 3 };


    public override string description =>
        "【被动】获得老化能力（每回合增加一层老化）\n" +
        "每叠加到第3层老化时,检查自身寒冰护盾层数是否到最高级\n" +
        "如果没有，则获得一层寒冰护盾\n" +
        $"否则为敌方所有魔物施加{addLevel[skillLevel - 1]}层冻伤debuff" +
        $"当前等级：{skillLevel}|无法主动释放";

    public PerpetualIceberg_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 10, Rarity.Blue, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "永恒冰山";
        skillTypeName = Skills.PerpetualIceberg_Passive;

        factions.Add(Faction.Water);
        factions.Add(Faction.Old);
    }

    private void OnGrowingOld(MonsterOldEventArgs args)
    {
        if (args.who != owner)
            return;
        int level = args.who.buffManager.GetBuff(BuffType.Old).level;
        // 仅当老化等级叠加到3的倍数时触发效果
        if (level > 0 && level % 3 == 0)
        {
            IceShield_Buff buff = owner.buffManager.GetBuff(BuffType.IceShield) as IceShield_Buff;
            if (buff.level < buff.maxLevel)
            {
                //寒冰护盾没到满级就升级
                owner.AddBuff(null, BuffType.IceShield, addLevel: 1, needPublish: false);//不发布事件
            }
            else//否则就给地方每个或者的魔物增加冻伤
            {
                if (owner.team.other == null)
                {
                    //Debug.LogWarning($"{owner.mName} 的被动【{skillName}】触发失败：未找到敌方队伍！");
                    return;
                }

                owner.team.other.ExecuteForAllMonsters((m) =>
                {
                    m.AddBuff(owner, BuffType.Frostbite);
                }, true);
            }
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

    /// <summary>
    /// 被动技能卸载（战斗结束时关闭老化模式+取消订阅）
    /// </summary>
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