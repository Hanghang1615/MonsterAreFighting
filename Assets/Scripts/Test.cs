using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Test : MonoBehaviour
{

    void Start()
    {

        // 创建两个不同的 Monster 实例
        //Monster attacker = new("攻击魔物");
        //Monster target = new("受伤魔物");
        GameObject attackerObj = new GameObject("攻击魔物");
        Monster attacker = attackerObj.AddComponent<Monster>();
        attacker.mName = "攻击魔物";

        GameObject targetObj = new GameObject("受伤魔物");
        Monster target = targetObj.AddComponent<Monster>();
        target.mName = "受伤魔物";

        attacker.Initialize();
        target.Initialize();

        //学习测试技能
        print("=== 第一步：未装备遗物，使用技能（无回血）===");
        print("应该是添加成功");
        attacker.AddSkill<TestSkill>();

        //未装备遗物，第一次使用技能（验证无回血）
        print("应该成功使用技能（未装备遗物）");
        attacker.health = 50;
        Debug.Log($"<color=green>[未装备遗物] {attacker.mName} 初始血量：{attacker.health}</color>");
        attacker.UseSkill<TestSkill, Monster>(target);
        print($"{target.mName}的血量为：{target.health}");
        Debug.Log($"<color=green>[未装备遗物] {attacker.mName} 技能后血量：{attacker.health}（无回血，血量不变）</color>");

        //创建并装备测试遗物
        print("=== 第二步：装备遗物，使用技能（有回血）===");
        attacker.AddRelic<TestRelic>();// 装备给攻击者

        //装备遗物后，第二次使用技能（验证回血生效）
        print("\n应该成功使用技能（已装备遗物）");
        Debug.Log($"<color=green>[已装备遗物] {attacker.mName} 技能前血量：{attacker.health}</color>");
        attacker.UseSkill<TestSkill, Monster>(target);
        print($"{target.mName}的血量为：{target.health}");
        Debug.Log($"<color=green>[已装备遗物] {attacker.mName} 技能后血量：{attacker.health}（应有10点回血）</color>");
        attacker.RemoveRelic<TestRelic>();// 卸下遗物
    }
}
