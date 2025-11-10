using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterComponent : MonoBehaviour
{
    public Monster self;

    private void Awake()
    {
        self = new Monster();
    }

    public void SetMonster(Monster monster)
    {
        self = monster;
    }
}
