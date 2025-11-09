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

        //创建两个不同的 Monster 实例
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

        Debug.Log($"<color=yellow>添加20层着火</color>");
        target.buffManager.AddBuff(BuffType.fire, 20);

        Debug.Log($"<color=red>{target.mName}血量:{target.health}(500)</color>");

        Debug.Log($"<color=yellow>实际应该只有10层着火</color>");
        Debug.Log($"{target.buffManager.GetBuff(BuffType.fire).description}");

        Debug.Log($"<color=yellow>RoundStart</color>");
        target.RoundStart();

        Debug.Log($"<color=red>{target.mName}血量:{target.health}(450)</color>");
        Debug.Log($"<color=yellow>实际应该只有5层着火</color>");
        Debug.Log($"{target.buffManager.GetBuff(BuffType.fire).description}");

        Debug.Log($"<color=yellow>RoundStart</color>");
        target.RoundStart();

        Debug.Log($"<color=red>{target.mName}血量:{target.health}(425)</color>");
        Debug.Log($"<color=yellow>实际应该只有2层着火</color>");
        Debug.Log($"{target.buffManager.GetBuff(BuffType.fire).description}");

    }
}
