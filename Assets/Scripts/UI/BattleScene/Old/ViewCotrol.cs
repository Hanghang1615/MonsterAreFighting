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
        slider.onValueChanged.AddListener(delegate { SetPos(); });
        
        // 绑定 ScrollRect 的滑动事件到 InverseSetPos
        ScrollRect scrollRectComponent = ScrollRect.GetComponentInParent<ScrollRect>();
        if (scrollRectComponent != null)
        {
            scrollRectComponent.onValueChanged.AddListener(delegate { InverseSetPos(); });
        }
    }


    public void Update()
    {

    }
    public void SetPos()
    {
        float temp = ScrollRect.rect.height - ViewProtRect.rect.height;
        //Debug.Log(temp);
        if (temp <= 0)
        {
            Vector3 pos = ScrollRect.localPosition;
            pos.y = 0;
            ScrollRect.localPosition = pos;
            return;
        }
        else
        {
            range = temp / 2f;
            Vector3 pos = ScrollRect.localPosition;
            pos.y = Mathf.Lerp(-1 * range, range, slider.value);
            ScrollRect.localPosition = pos;
        }
    }

    public void InverseSetPos()
    {
        float temp = ScrollRect.rect.height - ViewProtRect.rect.height;
        if (temp <= 0)
        {
            slider.value = 0.5f;
        }
        else
        {
            range = temp / 2f;
            slider.value = Mathf.InverseLerp(-range, range, ScrollRect.localPosition.y);
        }
    }
}

