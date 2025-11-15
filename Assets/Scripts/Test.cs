using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Test : MonoBehaviour
{
    /*
        删除被动里不必要的（订阅战斗开始事件），因为发布事件之前就会触发被动技能的OnBattleStart()函数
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
        Monster atk1 = new Monster("攻击魔物1");
        Monster atk2 = new Monster("攻击魔物2");
        Monster atk3 = new Monster("攻击魔物3");
        Monster tar1 = new Monster("测试魔物1");
        Monster tar2 = new Monster("测试魔物2");
        Monster tar3 = new Monster("测试魔物3");
        Team atkTeam = new Team(atk1, atk2, atk3);
        Team tarTeam = new Team(tar1, tar2, tar3);
        
        atkTeam.Initialize();
        tarTeam.Initialize();

        atkTeam.SetOtherTeam(tarTeam);
        tarTeam.SetOtherTeam(atkTeam);

        //Debug.Log("<color=yellow>检查队伍是否加入成功</color>");
        //target.team.ExecuteForAllMonsters((monster) => monster.PrintSimpleMonsterInfo(), false);
        //attacker.team.ExecuteForAllMonsters((monster) => monster.PrintSimpleMonsterInfo(), false);

        //添加技能和遗物
        Debug.Log("<color=yellow>添加技能和遗物</color>");

        atk1.AddSkill(Skills.MoreFrostbite_Passive, 2);
        atk2.AddSkill(Skills.MoreFrostbite_Passive, 2);

        tar1.AddSkill(Skills.Thermotherapy_Passive, 1);
        tar2.AddSkill(Skills.Thermotherapy_Passive, 3);

        Debug.Log("<color=yellow>战斗开始</color>");
        atkTeam.Initialize();
        tarTeam.Initialize() ;
        atkTeam.BattleStart();
        tarTeam.BattleStart();
        
        Debug.Log("<color=yellow>atk第一回合</color>");
        atkTeam.RoundStart();
        tar3.AddBuff(atk1, BuffType.Frostbite, 30);
        atkTeam.RoundEnd();

        Debug.Log("<color=green>atk第一回合结束，打印信息</color>");
        tar3.buffManager.PrintBuffsInfo(false);
        /*
        tarTeam.ExecuteForAllMonsters((m) =>
        {
            m.PrintSimpleMonsterInfo();
            m.buffManager.PrintBuffsInfo(false);
        });
        */
        Debug.Log("<color=yellow>tar第一回合</color>");
        tarTeam.RoundStart();
        tar3.buffManager.PrintBuffsInfo(false);
        tar3.RemoveBuff(tar3, BuffType.Frostbite);
        tar3.buffManager.PrintBuffsInfo(false);
        tar3.RemoveBuff(tar1, BuffType.Frostbite);
        tar3.buffManager.PrintBuffsInfo(false);
        tar3.RemoveBuff(tar2, BuffType.Frostbite);
        tar3.buffManager.PrintBuffsInfo(false);
        tarTeam.RoundEnd();

        Debug.Log("<color=green>tar第一回合，打印信息</color>");
        /*
        tarTeam.ExecuteForAllMonsters((m) =>
        {
            m.PrintSimpleMonsterInfo();
            m.buffManager.PrintBuffsInfo(false);
        });
        */

        Debug.Log("<color=yellow>测试结束</color>");
        tar1.BattleEnd();
        atk1.BattleEnd();
    }
}
/*
 备忘录：
1.如果技能让Monster类修改了属性，一定要添加对应的BattleEnd事件处理，防止属性永久变化
 */