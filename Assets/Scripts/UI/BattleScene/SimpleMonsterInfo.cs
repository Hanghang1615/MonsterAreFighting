using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleMonsterInfo : MonoBehaviour
{
    public Image monsterImage;
    public TMP_Text AlreadyTips;
    public TMP_Text AliveTips;
    public Slider shield;
    public Slider health;
    public Slider magic;

    public Monster monster;


    public void Update()
    {
        if (monster == null) return;
        if (!monster.isAlive)
            AliveTips.text = "×";
        else
        {
            AliveTips.text = "";
            if (!monster.alreadyAction)
                AlreadyTips.text = "!";
            else
                AlreadyTips.text = "";
        }

        shield.value = monster.shield / monster.maxHealth;
        health.value = monster.health / monster.maxHealth;
        magic.value = monster.magic / monster.maxMagic;
    }

    public void SetMonster(Monster m)
    {
        if (m == null || m == Attacker.Instance) return;
        monster = m;
        monsterImage.sprite = monster.monsterType switch
        {
            MonsterType.IceSlime => Resources.Load<Sprite>("TR/Spiked_Ice_Slime"),
            MonsterType.IceElemental => Resources.Load<Sprite>("TR/Ice_Elemental"),
            MonsterType.SnowMan => Resources.Load<Sprite>("TR/SnowMan"),
            MonsterType.GoblinAxeman => Resources.Load<Sprite>("TR/Goblin_Axeman"),
            MonsterType.Hellhound => Resources.Load<Sprite>("TR/Hellhound"),
            MonsterType.LavaSlime => Resources.Load<Sprite>("TR/LavaSlime"),

            MonsterType.MourningWood => Resources.Load<Sprite>("TR/Mourning_Wood"),
            _ => Resources.Load<Sprite>("TR/none")
        };
        if (monsterImage != null)
        {
            monsterImage.SetNativeSize();
        }
        if(monster.isPlayer)
        {
            monsterImage.transform.localScale = new Vector3(monsterImage.transform.localScale.x * -1f, monsterImage.transform.localScale.y, 1f);
        }
        
    }
}
