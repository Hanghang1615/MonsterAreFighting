using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct Damage
{
    public float value;
    public bool ignoreDefense;//是否无视防御力？
    public bool ignoreSheil;//是否无视护盾值？
    public bool canDodge;//是否可以闪避?
    public List<DamageType> type;
    public bool isCrit;//是否暴击了

    public Damage(float value, bool ignoreDefense = false, bool ignoreSheil = false, bool canDodge = true, params DamageType[] types)
    {
        this.value = value;
        type = new List<DamageType>(types);
        this.ignoreDefense = ignoreDefense;
        this.ignoreSheil = ignoreSheil;
        this.canDodge = canDodge;
        isCrit = false;
    }
    public Damage(float value, params DamageType[] types)
    {
        this.value = value;
        type = new List<DamageType>(types);
        ignoreDefense = false;
        ignoreSheil = false;
        canDodge = true;
        isCrit = false;
    }
    public Damage(float value, List<DamageType> type, bool ignoreDefense = false, bool ignoreSheil = false, bool canDodge = true)
    {
        this.value = value;
        this.type = type;
        this.ignoreDefense = ignoreDefense;
        this.ignoreSheil = ignoreSheil;
        this.canDodge = canDodge;
        isCrit = false;
    }
}

