using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ViewCotrol : MonoBehaviour
{
    // 435 -435
    float range = 435f;
    public Slider slider;
    public RectTransform ViewProtRect;
    public RectTransform ScrollRect;

    public void Start()
    {

        //Debug.Log(ViewProtRect.rect.height);
        //Debug.Log(ScrollRect.rect.height);
        //Debug.Log(range);
    }


    public void Update()
    {
        SetPos();
    }
    public void SetPos()
    {
        float temp = ScrollRect.rect.height - ViewProtRect.rect.height;
        //Debug.Log(temp);
        if (temp <= 0)
        {
            // 固定内容到可视区域中心（或顶部/底部，根据需求调整）
            Vector3 pos = ScrollRect.localPosition;
            pos.y = (ViewProtRect.rect.height - ScrollRect.rect.height) / 2f;
            ScrollRect.localPosition = pos;
            slider.interactable = false;
            return;
        }
        else
        {
            // 内容高度 > 可视区域时，正常执行滚动逻辑

            range = temp / 2f;
            Vector3 pos = ScrollRect.localPosition;
            pos.y = Mathf.Lerp(-1 * range, range, slider.value);
            ScrollRect.localPosition = pos;
            slider.interactable = true; // 恢复Slider交互
        }

    }

}
/*
public void InverseSetPos()
{
    slider.value = Mathf.InverseLerp(-1 * range, range, ScrollRect.localPosition.y);
}
*/

