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
        GameObject attackerObj = new GameObject("攻击魔物");
        attackerObj.AddComponent<MonsterComponent>();
        Monster attacker = attackerObj.GetComponent<MonsterComponent>().self;
        attacker.mName = "攻击魔物";
        GameObject targetObj = new GameObject("受伤魔物");
        targetObj.AddComponent<MonsterComponent>();
        Monster target = targetObj.GetComponent<MonsterComponent>().self;
        target.mName = "受伤魔物";

        attacker.Initialize();
        target.Initialize();

        target.PrintMonsterInfo();

        Debug.Log($"<color=yellow>添加debuff</color>");
        target.buffManager.AddBuff(BuffType.weakness, 2);
        target.buffManager.AddBuff(BuffType.brokendefense, 2);
        target.buffManager.AddBuff(BuffType.unlucky, 1);

        target.buffManager.PrintBuffsInfo(false);
        target.PrintMonsterInfo();

        target.buffManager.GetBuff(BuffType.weakness).maxLevel = 3;
        target.buffManager.GetBuff(BuffType.brokendefense).maxLevel = 3;
        target.buffManager.GetBuff(BuffType.unlucky).maxLevel = 3;

        Debug.Log($"<color=yellow>修改maxLevel后再次添加debuff</color>");
        target.buffManager.AddBuff(BuffType.weakness, 1);
        target.buffManager.AddBuff(BuffType.brokendefense, 1);
        target.buffManager.AddBuff(BuffType.unlucky, 2);

        target.buffManager.PrintBuffsInfo(false);
        target.PrintMonsterInfo();

        Debug.Log($"<color=yellow>移除debuff</color>");
        target.buffManager.RemoveBuff(BuffType.weakness);
        target.buffManager.RemoveBuff(BuffType.brokendefense, -1);
        target.buffManager.RemoveBuff(BuffType.unlucky);

        target.buffManager.PrintBuffsInfo(false);
        target.PrintMonsterInfo();

        target.buffManager.RemoveBuff(BuffType.unlucky, 2);
        target.PrintMonsterInfo();
    }
}
