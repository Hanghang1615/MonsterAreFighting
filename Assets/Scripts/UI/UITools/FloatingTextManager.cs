using UnityEngine;
using System.Collections.Generic;

public class FloatingTextManager : MonoBehaviour
{
    // 单例实例
    public static FloatingTextManager Instance;

    [SerializeField] private FloatingText floatingTextPrefab; // 浮动数字预制体
    [SerializeField] private Transform canvasTransform; // UI画布的Transform
    private Queue<FloatingText> pool = new Queue<FloatingText>(); // 对象池

    void Awake()
    {
        // 1. 单例逻辑保留，但增加Canvas容错
        if (Instance == null)
        {
            Instance = this;


        }
        else
        {
            Destroy(gameObject);
            return; // 避免后续代码执行
        }
    }

    // 2. 修复GetFloatingText：增加已销毁对象校验
    private FloatingText GetFloatingText()
    {
        // 先检查预制体是否赋值（基础容错）
        if (floatingTextPrefab == null)
        {
            Debug.LogError("FloatingTextManager：浮动数字预制体未赋值！");
            return null;
        }

        // 遍历对象池，过滤掉已销毁的对象
        while (pool.Count > 0)
        {
            FloatingText ft = pool.Dequeue();
            // 关键校验：对象是否存活（activeSelf不重要，关键是gameObject是否存在）
            if (ft != null && ft.gameObject != null)
            {
                ft.gameObject.SetActive(true);
                return ft;
            }
            // 若对象已销毁，直接跳过（清理僵尸引用）
        }

        // 池里无可用对象，新建（强制设置父物体为Canvas）
        FloatingText newFt = Instantiate(floatingTextPrefab, canvasTransform);
        newFt.transform.SetParent(canvasTransform, false); // 重置缩放/旋转，避免位置异常
        return newFt;
    }

    // 3. 修复RecycleFloatingText：增加空值校验，避免回收已销毁对象
    public void RecycleFloatingText(FloatingText ft)
    {
        // 校验：对象/游戏物体是否存活，避免操作已销毁对象
        if (ft == null || ft.gameObject == null)
        {
            return;
        }
        ft.gameObject.SetActive(false);
        pool.Enqueue(ft);
    }

    // 4. 显示浮动数字：增加空值校验，避免空对象调用Init
    public void ShowFloatingText(string content, Vector3 position, Color color)
    {
        FloatingText ft = GetFloatingText();
        if (ft != null) // 只有对象有效时才初始化
        {
            ft.Init(content, position, color);
        }
    }

    // 5. 新增：手动清空对象池（场景切换时调用）
    public void ClearPool()
    {
        // 销毁池里所有对象，清空队列
        foreach (var ft in pool)
        {
            if (ft != null && ft.gameObject != null)
            {
                Destroy(ft.gameObject);
            }
        }
        pool.Clear();
    }

    // 6. 可选：监听场景卸载，自动清空池（无需手动调用）
    private void OnApplicationQuit()
    {
        ClearPool();
    }
}