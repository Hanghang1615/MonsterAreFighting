using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MonsterInfoCotrol : MonoBehaviour
{
    Monster viewMonster;
    public List<TMP_Text> infoList = new();

    public RectTransform ListScroll;//列表Content
    public RectTransform ViewPort;

    public void ShowMonsterInfo()
    {
        if (infoList.Count < 12 || viewMonster == null) return;
        infoList[0].text = $"弱点属性: {DamegeTypeToString(viewMonster.weaknesses)}";
        infoList[1].text = $"抗性属性: {DamegeTypeToString(viewMonster.resistances)}";
        infoList[2].text = $"护盾值:  {viewMonster.shield}";
        infoList[3].text = $"生命值/最大生命值: {viewMonster.health}/{viewMonster.maxHealth.ValueI()}";
        infoList[4].text = $"魔法值/最大魔法值: {viewMonster.magic}/{viewMonster.maxMagic.ValueI()}";
        infoList[5].text = $"魔力恢复: {viewMonster.reMagic.ValueI()}";
        infoList[6].text = $"攻击力: {viewMonster.attack.ValueI()}";
        infoList[7].text = $"防御力/伤害减免率: {viewMonster.defense.ValueI()} / {viewMonster.relief.Value() * 100}%";
        infoList[8].text = $"暴击率/暴击伤害: {viewMonster.critRate.Value() * 100}% / {viewMonster.critDamage.Value() * 100}%";
        infoList[9].text = $"幸运值: {viewMonster.luck.Value()}";
        infoList[10].text = $"闪避率: {viewMonster.dodge.Value()}%";
        infoList[11].text = $"命中率: {viewMonster.hitRate.Value()}%";
    }

    public void ClearInfo()
    {
        if (infoList.Count < 12) return;
        infoList[0].text = $"弱点属性:";
        infoList[1].text = $"抗性属性: ";
        infoList[2].text = $"护盾值: ";
        infoList[3].text = $"生命值/最大生命值:";
        infoList[4].text = $"魔法值/最大魔法值: ";
        infoList[5].text = $"魔力恢复:";
        infoList[6].text = $"攻击力: ";
        infoList[7].text = $"防御力/伤害减免率:";
        infoList[8].text = $"暴击率/暴击伤害: ";
        infoList[9].text = $"幸运值: ";
        infoList[10].text = $"闪避率: ";
        infoList[11].text = $"命中率: ";
    }

    public void SetMonster(Monster m)
    {
        viewMonster = m;
    }

    public string DamegeTypeToString(List<DamageType> typeList)
    {
        if(typeList == null || typeList.Count == 0) return "无";

        return string.Join("、", typeList.Select(type =>
        {
            return type switch
            {
                DamageType.Wind => "风",
                DamageType.Fire => "火",
                DamageType.Dirt => "土",
                DamageType.Water => "水",
                DamageType.Physical => "物理",
                DamageType.Magic => "魔法",
                DamageType.Debuff => "减益",
                DamageType.None => "无属性",
                _ => "未知",
            };
        }));

    }
}
