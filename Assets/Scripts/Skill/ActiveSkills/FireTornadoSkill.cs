using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FireTornadoSkill : Skill, IActiveSkill<Team>
{
    private int[] total = { 10, 12, 15 };
    private float coef = 0.4f;
    private int[] probability = { 33, 40, 50 };

    public override string description =>
        $"【群体伤害】将{total[skillLevel - 1]}点权重随机分配到敌方存活魔物身上\n" +
        $"敌方剩余魔物为2时权重-3,为1时-5\n" +
        $"对每只魔物造成[权重×攻击力×{coef}]点[火系、魔法]伤害\n" +
        $"每层权重有{probability[skillLevel - 1]}%概率添加一层着火debuff\n" +
        $"当前等级：{skillLevel}|消耗魔力：{MagicExpend}";


    public FireTornadoSkill(Monster owner, int skillLevel = 1)
         : base(owner, price: 11, Rarity.Blue, SkillType.TeamAtk, skillLevel)
    {
        this.owner = owner;
        magicExpend = new int[] { 65, 65, 65 }; // 设置技能消耗魔力
        skillName = "火龙卷";
        skillTypeName = Skills.FireTornadoSkill;
        factions.Add(Faction.Atk);
        factions.Add(Faction.Fire);
        factions.Add(Faction.Burn);
    }
   
    /// <summary>
    /// 执行技能
    /// </summary>
    /// <param name="target">目标</param>
    /// <returns></returns>
    public bool Execute(Team target)
    {
        if (!Check(target)) return false;

        List<Monster> monsterList = owner.team.other.GetMonsters((monster) => monster.isAlive);
        int cout = monsterList.Count;
        if (cout == 0) return false;
        int[] AtkWeights = new int[cout];
        int[] BuffWeights = new int[cout];
        int times = total[skillLevel - 1];
        if (cout == 2) times -= 3;
        else if (cout == 1) times -= 5;
        for (int i = 0; i < times; i++) 
        {
            int j = UnityEngine.Random.Range(0, cout);
            AtkWeights[j]++;
            if (owner.Lucky(probability[skillLevel-1]*owner.luck, "[火龙卷]添加BUFF"))
            {
                BuffWeights[j]++;
            }
        }
        
        for (int i = 0; i < cout; i++) 
        {
            if (AtkWeights[i] == 0) continue;
            Damage damage = new(owner.attack.Value() * coef * AtkWeights[i], DamageType.Fire, DamageType.Magic);
            owner.Attack(monsterList[i], damage);
            monsterList[i].AddBuff(owner, BuffType.Fire, addLevel: BuffWeights[i]);
        }

        return true;
    }
}
