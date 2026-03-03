using System.Collections.Generic;
using UnityEngine;

public class SlimeInfection_Passive : Skill, IPassiveSkill
{
    readonly int[] frostbiteMaxAdd = { 5, 10, 10 };
    readonly int[] addFrostbiteLevel = { 2, 3, 5 };

    public override string description =>
        "【被动】战斗开始时，使敌方魔物的冻伤Debuff最大等级+" + $"{frostbiteMaxAdd[skillLevel - 1]}\n" +
        $"回合结束时，为冻伤层数最低的敌人施加{addFrostbiteLevel[skillLevel - 1]}层冻伤\n" +
        (skillLevel == 3 ? "3级时，战斗开始为敌方随机魔物添加五层冻伤\n" : "") +
        $"当前等级：{skillLevel}|无法主动释放";

    public SlimeInfection_Passive(Monster owner, int skillLevel = 1)
         : base(owner, price: 4, Rarity.Green, SkillType.Passive, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 0, 0, 0 };
        skillName = "粘液感染";
        skillTypeName = Skills.SlimeInfection_Passive;
        factions.Add(Faction.Speacial);
    }

    private void OnOwnerRoundEnd(MonsterRoundEndEventArgs args)
    {
        if (args.who != owner) return;
        if (owner.team.other == null || owner.team.other.AllIsDead()) return;

        //查找敌方冻伤层数最低的魔物
        Monster minFrostbiteEnemy = null;
        int minLevel = int.MaxValue;
        owner.team.other.ExecuteForAllMonsters(enemy =>
        {
            int frostbiteLevel = enemy.buffManager.GetBuff(BuffType.Frostbite).level;
            if (frostbiteLevel < minLevel)
            {
                minLevel = frostbiteLevel;
                minFrostbiteEnemy = enemy;
            }
        });

        //为目标添加对应层数冻伤
        if (minFrostbiteEnemy != null)
        {
            minFrostbiteEnemy.AddBuff(owner, BuffType.Frostbite, addFrostbiteLevel[skillLevel - 1], needPublish: false);
        }
    }

    public void OnBattleStart()
    {
        if (!isSubscribe && owner != null)
        {
            //战斗开始提升敌方冻伤Buff最大等级
            owner.team.other?.ExecuteForAllMonsters((enemy) =>
            {
                enemy.buffManager.GetBuff(BuffType.Frostbite).maxLevel += frostbiteMaxAdd[skillLevel - 1];
            });

            //3级额外效果：为敌方随机魔物添加5层冻伤
            if (skillLevel == 3)
            {
                Monster randomEnemy = owner.team.other?.GetRandomMonster();
                randomEnemy?.AddBuff(owner, BuffType.Frostbite, addLevel: 5, needPublish: false);
            }

            //订阅自身回合结束事件，实现每回合给最低冻伤敌人加冻伤
            owner.eventAggregator.Subscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
            isSubscribe = true;
        }
    }

    public void OnBattleEnd()
    {
        if (isSubscribe && owner != null)
        {
            owner.eventAggregator.Unsubscribe<MonsterRoundEndEventArgs>(OnOwnerRoundEnd);
            isSubscribe = false;
        }
    }
}