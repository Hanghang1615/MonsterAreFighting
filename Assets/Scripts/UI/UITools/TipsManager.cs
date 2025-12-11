using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// 带淡入淡出效果的提示框管理器（单例）
/// </summary>
public class TipsManager : MonoBehaviour
{
    public static TipsManager Instance { get; private set; }

    [Header("提示框配置")]
    public TMP_Text tipsText; // 拖入提示文字组件
    public float fadeInDuration = 0.3f; // 淡入时长（秒）
    public float fadeOutDuration = 0.5f; // 淡出时长（秒）
    public Color defaultTipsColor = Color.red; // 默认提示颜色（小字红色）

    private Color _originalColor; // 保存原始颜色（用于恢复透明度）

    private void Awake()
    {
        // 单例逻辑
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);//场景切换时不销毁
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始化：隐藏提示，保存原始颜色
        if (tipsText != null)
        {
            _originalColor = tipsText.color;
            // 默认设置透明度为 0（隐藏状态）
            SetTextAlpha(0f);
            tipsText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 显示提示（带淡入淡出，支持自定义文字、颜色、显示时长）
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
    /// 立即隐藏提示（强制终止所有效果）
    /// </summary>
    public void HideTipsImmediately()
    {
        if (tipsText == null) return;
        StopAllCoroutines();
        SetTextAlpha(0f);
        tipsText.gameObject.SetActive(false);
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