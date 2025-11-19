using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Old_Buff : Buff
{
    public override string description =>
        "该Buff没有任何效果" +
        "只有拥有对应被动时能获得对应增益";

    //默认0级不可获得
    public Old_Buff(Monster onwer, int maxLevel = 0, int times = -1) : base(onwer, maxLevel, times)
    {
        buffname = "老化";
        type = BuffType.Old;
        isPositive = true;
    }

    public override void AddEffect()
    {
        MonsterOldEventArgs args = new MonsterOldEventArgs { who = owner, Oldlevel = level };
        //发布老化事件，触发所有老化相关的效果
        owner.eventAggregator.Publish<MonsterOldEventArgs>(ref args);
    }
    public override void RemoveEffect()
    {
        level++;
        //该buff不能被移除，按理来说永远不会触发这个函数
    }

}
