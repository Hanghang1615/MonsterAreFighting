using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// 提示框管理器（单例，全局调用）
/// </summary>
public class TipsManager : MonoBehaviour
{
    public static TipsManager Instance { get; private set; }
    public float fadeInDuration = 0.3f; // 淡入时长（秒）
    public float fadeOutDuration = 0.5f; // 淡出时长（秒）
    public Color defaultTipsColor = Color.red; // 默认提示颜色（小字红色）

    // 拖入场景中创建的 TipsText 组件
    public TMP_Text tipsText;

    private void Awake()
    {
        // 单例逻辑（确保全局唯一）
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 切换场景不销毁
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化：默认隐藏提示
        if (tipsText != null)
        {
            tipsText.gameObject.SetActive(false);
            tipsText.fontStyle = FontStyles.Bold;
        }
    }

    /// <summary>
    /// 显示提示（默认 2 秒后自动消失）
    /// </summary>
    /// <param name="tipsContent">提示文字</param>
    /// <param name="tipsColor">提示颜色（默认红色）</param>
    /// <param name="showDuration">显示时长（默认 2 秒，不包括淡入淡出）</param>
    public void ShowTips(string tipsContent, Color? tipsColor = null, float showDuration = 2f)
    {
        if (tipsText == null)
        {
            Debug.LogError("TipsManager：未赋值 tipsText 组件！");
            return;
        }

        // 停止当前所有协程（避免多次点击导致效果混乱）
        StopAllCoroutines();

        // 设置提示文字和颜色
        tipsText.text = tipsContent;
        tipsText.color = tipsColor ?? defaultTipsColor; // 优先用自定义颜色，没有则用默认
        tipsText.gameObject.SetActive(true);

        // 启动淡入→停留→淡出的协程
        StartCoroutine(FadeInAndOutCoroutine(showDuration));
    }

    /// <summary>
    /// 延迟隐藏提示的协程
    /// </summary>
    private IEnumerator HideTipsCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        tipsText.gameObject.SetActive(false);
    }

    /// <summary>
    /// 立即隐藏提示
    /// </summary>
    public void HideTipsImmediately()
    {
        if (tipsText != null)
        {
            tipsText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 淡入→停留→淡出的协程
    /// </summary>
    private IEnumerator FadeInAndOutCoroutine(float stayDuration)
    {
        // 1. 淡入效果：透明度从 0 → 1
        float elapsedTime = 0f;
        while (elapsedTime < fadeInDuration)
        {
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInDuration);
            SetTextAlpha(alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        SetTextAlpha(1f); // 确保淡入完全

        // 2. 停留指定时长
        yield return new WaitForSeconds(stayDuration);

        // 3. 淡出效果：透明度从 1 → 0
        elapsedTime = 0f;
        while (elapsedTime < fadeOutDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);
            SetTextAlpha(alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        SetTextAlpha(0f); // 确保淡出完全
        tipsText.gameObject.SetActive(false); // 隐藏提示框
    }

    /// <summary>
    /// 辅助方法：设置文字透明度（保留 RGB 颜色，只改 Alpha）
    /// </summary>
    private void SetTextAlpha(float alpha)
    {
        Color currentColor = tipsText.color;
        currentColor.a = Mathf.Clamp01(alpha); // 确保 Alpha 在 0~1 范围内
        tipsText.color = currentColor;
    }
}