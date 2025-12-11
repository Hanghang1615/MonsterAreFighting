using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// 简易信息控制器
/// </summary>
public class SimpleInfoCotrol : MonoBehaviour
{
    public TMP_Text monsterName;
    public Slider shield;
    public Slider health;
    public Slider magic;

    public Monster monster;


    public void Update()
    {
        if (monster == null) return;
        if (!monster.isAlive)
            monsterName.text = "×" + monster.mName + "×";
        else if (monster.alreadyAction)
            monsterName.text = "*" + monster.mName;
        else
            monsterName.text = monster.mName;
        shield.value = monster.shield / monster.maxHealth;
        health.value = monster.health / monster.maxHealth;
        magic.value = monster.magic / monster.maxMagic;
    }

    public void SetMonster(Monster m)
    {
        if (m == null || m == Attacker.Instance) return;
        monster = m;
    }
}
