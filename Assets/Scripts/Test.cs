using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Test : MonoBehaviour
{
    /*
        测试寒冰相关的4个新主动技能
     */
    void Start()
    {
        /*
        GameObject attackerObj = new GameObject("攻击魔物");
        attackerObj.AddComponent<MonsterComponent>();
        Monster attacker = attackerObj.GetComponent<MonsterComponent>().self;
        attacker.mName = "攻击魔物";
        GameObject targetObj = new GameObject("受伤魔物");
        targetObj.AddComponent<MonsterComponent>();
        Monster target = targetObj.GetComponent<MonsterComponent>().self;
        target.mName = "受伤魔物";
        */
        Monster attacker = new Monster("攻击魔物");
        Monster target = new Monster("测试魔物");
        Monster m1 = new Monster("魔物1");
        Monster m2 = new Monster("魔物2");
        Monster m3 = new Monster("魔物3");
        Monster m4 = new Monster("魔物4");
        Team team1 = new Team(attacker, m1, m2);
        Team team2 = new Team(target, m3, m4);
        
        team1.Initialize();
        team2.Initialize();

        team1.SetOtherTeam(team2);
        team2.SetOtherTeam(team1);

        Debug.Log("<color=yellow>检查队伍是否加入成功</color>");
        target.team.ExecuteForAllMonsters((monster) => monster.PrintSimpleMonsterInfo(), false);
        attacker.team.ExecuteForAllMonsters((monster) => monster.PrintSimpleMonsterInfo(), false);


        Debug.Log("<color=yellow>测试魔物初始信息</color>");
        target.PrintMonsterInfo();
        target.buffManager.PrintBuffsInfo(false);

        Debug.Log("<color=yellow>添加冻结buff</color>");
        target.AddBuff(attacker, BuffType.Freezing);
        target.PrintMonsterInfo();
        target.buffManager.PrintBuffsInfo(false);

        Debug.Log("<color=yellow>m1,m2添加被动技能</color>");
        m1.AddSkill(SkillFactory.CreateSkill(Skills.MoreFreezing_Passive, m1), 2);
        m2.AddSkill(SkillFactory.CreateSkill(Skills.MoreFreezing_Passive, m2), 2);
        team1.BattleStart();

        Debug.Log("<color=yellow>继续添加冻结buff至5级</color>");
        target.AddBuff(attacker, BuffType.Freezing, 4);
        target.PrintMonsterInfo();
        target.buffManager.PrintBuffsInfo(false);

        Debug.Log("<color=yellow>回合开始</color>\n"
            + "attacker未添加被动的情况下检查是否可以回蓝\n"
            +"（应该可以回蓝）");
        target.RoundStart();

        attacker.AddSkill(SkillFactory.CreateSkill(Skills.PowerfulFreeze_Passive, attacker));
        attacker.BattleStart();

        Debug.Log("<color=yellow>回合开始</color>\n"
            + "attacker添加被动以后检查是否可以回蓝\n"
            + "（应该不可以回蓝，并且冻结层数改为1）");
        target.RoundStart();

        target.PrintMonsterInfo();
        target.buffManager.PrintBuffsInfo(false);

        target.BattleEnd();
        attacker.BattleEnd();
    }
}
/*
 备忘录：
1.如果技能让Monster类修改了属性，一定要添加对应的BattleEnd事件处理，防止属性永久变化
 */