using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialEvent
{
    public string text;//文案
    public string description;//效果描述
    public Action applyEffect;  //事件效果执行逻辑


    public SpecialEvent(string text, string description, Action applyEffect)
    {
        this.text = text;
        this.description = description;
        this.applyEffect = applyEffect;
    }

    //执行事件效果
    public void Execute()
    {
        applyEffect.Invoke();
    }
}
