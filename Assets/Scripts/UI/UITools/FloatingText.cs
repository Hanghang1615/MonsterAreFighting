using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text text; // 数字文本
    private Vector3 startPos; // 起始位置
    private Vector3 targetPos; // 目标位置
    private Color startColor; // 起始颜色
    private float duration = 1.2f; // 动画时长
    private float elapsedTime = 0f; // 已流逝时间

    // 初始化浮动数字
    public void Init(string content, Vector3 position, Color color)
    {
        text.text = content;
        text.color = color;
        startPos = position;
        // 随机偏移目标位置（向上浮动+随机左右）
        targetPos = startPos + new Vector3(Random.Range(-50f, 50f), Random.Range(80f, 120f), 0f);
        startColor = color;
        elapsedTime = 0f;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // 位置插值（缓动）
            transform.position = Vector3.Lerp(startPos, targetPos, t);

            // 透明度渐变（最后0.5秒淡出）
            Color newColor = startColor;
            if (t > 0.5f)
            {
                newColor.a = Mathf.Lerp(1f, 0f, (t - 0.5f) / 0.5f);
            }
            text.color = newColor;
        }
        else
        {
            // 动画结束后回收
            FloatingTextManager.Instance.RecycleFloatingText(this);
        }
    }

    // 外部设置文本（可选）
    public void SetText(string content)
    {
        text.text = content;
    }

    // 外部设置颜色（可选）
    public void SetColor(Color color)
    {
        text.color = color;
        startColor = color;
    }
}