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
        range = (ScrollRect.rect.height -ViewProtRect.rect.height) / 2f;
        Vector3 pos = ScrollRect.localPosition;
        pos.y = Mathf.Lerp(-1 * range, range, slider.value);
        ScrollRect.localPosition = pos;
    }
    /*
    public void InverseSetPos()
    {
        slider.value = Mathf.InverseLerp(-1 * range, range, ScrollRect.localPosition.y);
    }
    */
}
