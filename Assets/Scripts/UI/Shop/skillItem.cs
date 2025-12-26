using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class skillItem : MonoBehaviour
{
    public Skill skill;
    public Button button;
    public TMP_Text nameText;
    public TMP_Text alreadyText;

    public bool alreadyBuy = false;//该位置是否已经被购买
    public int levelUpPrice = 10086;
}
