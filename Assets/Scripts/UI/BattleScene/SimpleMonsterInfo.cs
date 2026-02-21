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

    public Monster monster;


    public void Update()
    {
        if (monster == null) return;
        if (!monster.isAlive)
            AliveTips.text = "X";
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
    }

    public void SetMonster(Monster m)
    {
        if (m == null || m == Attacker.Instance) return;
        monster = m;
        switch(monster.monsterType)
        {
            case MonsterType.IceSlime:
                monsterImage.sprite = Resources.Load<Sprite>("TR/Spiked_Ice_Slime");
                break;
            case MonsterType.IceElemental:
                monsterImage.sprite = Resources.Load<Sprite>("TR/Ice_Elemental"); 
                break;
            case MonsterType.SnowMan:
                monsterImage.sprite = Resources.Load<Sprite>("TR/SnowMan");
                break;
        }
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
