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
        range = (ViewProtRect.rect.height - ScrollRect.rect.height) / 2f;
    }

    public void Update()
    {
        SetPos();
    }
    public void SetPos()
    {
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
