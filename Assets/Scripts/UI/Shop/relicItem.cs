using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class relicItem : MonoBehaviour
{
    public Relic relic;
    public Button button;
    public TMP_Text nameText;
    public TMP_Text alreadyText;

    public bool alreadyBuy = false;//该位置是否已经被购买
}
