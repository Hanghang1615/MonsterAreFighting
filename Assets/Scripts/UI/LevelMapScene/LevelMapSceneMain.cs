using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMapSceneMain : MonoBehaviour
{
    int levelNumber = 16;//关卡总层数


    public GameObject MapMain;
    public GameObject Lines;
    //缓存常驻的MapMain/Lines
    public GameObject _persistentMapMain;
    public GameObject _persistentLines;


    public GameObject mapNodePrefab;//节点预制体
    public Sprite lineSprite;//连线用的Sprite

    public static readonly List<int> NextNodesYIndex = new();//下一层节点索引列表
    public static int LevelIndex = 0;//当前层级索引
    public static LevelMapSceneMain Instance;
    //存储所有层的节点
    private readonly List<List<MapNode>> allLayerNodes = new();

    //每层节点的Y轴间距基数
    private float nodeYSpacing = 140f;
    //每层之间的X轴间距（根据MapMain宽度均分）
    private float layerXSpacing;


    public static bool isMapInitialized = false;

    private void Awake()
    {
        Debug.Log("<color=yellow>Awake</color>");
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            //首次加载时，把_persistentMapMain和_persistentLines常驻内存
            
            DontDestroyOnLoad(_persistentMapMain);
            DontDestroyOnLoad(_persistentLines);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Debug.Log("<color=yellow>Start</color>");


    }

    // 新增：场景加载完成后执行的回调函数
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        if (scene.name == "LevelMapScene")
        {
            MapMain = GameObject.Find("MainCanvas/All/Scroll View/Viewport/MapMain");
            if (MapMain == null)
            {
                Debug.LogError("未找到MapMain对象！");
                return;
            }
            Lines = MapMain.transform.Find("Lines").gameObject;
            if (!isMapInitialized)
            {
                ClearAllNodesAndLines();//
                MapInit();
                isMapInitialized = true;
            }

            Debug.Log("<color=yellow>OnSceneLoaded</color>");

            CloneAllChildrenToTarget(_persistentMapMain, MapMain);
            CloneAllChildrenToTarget(_persistentLines, Lines);

            foreach (Transform child in MapMain.transform)
            {
                // 跳过空的子物体
                if (child == null) continue;

                MapNode node = child.GetComponent<MapNode>();
                if (node != null)
                {
                    if (node.LayerIndex == LevelIndex + 1)
                    {
                        if (LevelIndex != 0)
                        {
                            if(NextNodesYIndex.Exists(n => n == node.YIndex))
                                node.button.interactable = true;
                            else
                                node.button.interactable = false;
                        }
                        else
                            node.button.interactable = true;
                    }
                    else
                        node.button.interactable = false;
                }
            }
        }
    }

    public void MapInit()
    {
        //获取MapMain的矩形区域，用于计算节点位置
        RectTransform mapMainRect = MapMain.GetComponent<RectTransform>();
        layerXSpacing = mapMainRect.rect.width * 2 / (levelNumber + 5);

        //初始化levelNumber层节点
        for (int layer = 1; layer <= levelNumber; layer++)
        {
            List<MapNode> currentLayerNodes = new();
            int nodeCount = GetNodeCountByLayer(layer);

            //计算当前层的X坐标（所有同层节点X坐标相同）
            //float layerXPos = (layer - 1) * layerXSpacing - mapMainRect.rect.width + layerXSpacing / 2f;
            float layerXPos = (layer + 2) * layerXSpacing - mapMainRect.rect.width;

            //计算当前层节点的Y坐标起始值（居中排布）
            float startYPos = (nodeCount - 1) * nodeYSpacing / 2f;
            //生成当前层的节点
            for (int i = 0; i < nodeCount; i++)
            {
                //创建节点对象
                GameObject nodeObj = Instantiate(mapNodePrefab, MapMain.transform);
                RectTransform nodeRect = nodeObj.GetComponent<RectTransform>();
                MapNode mapNode = nodeObj.GetComponent<MapNode>();
                mapNode.LayerIndex = layer;
                mapNode.YIndex = i + 1;

                //设置节点位置（居中排布）
                nodeRect.anchoredPosition = new Vector2(layerXPos, startYPos - i * nodeYSpacing);
                nodeRect.localScale = Vector3.one;

                //确定节点类型
                NodeType nodeType = GetNodeTypeByLayer(layer);
                //节点显示文本
                string displayText = GetNodeDisplayText(nodeType);

                //初始化节点
                mapNode.Init(layer, nodeType, displayText);

                currentLayerNodes.Add(mapNode);
            }

            allLayerNodes.Add(currentLayerNodes);
        }

        //生成节点之间的连线关系
        GenerateNodeConnections();

        //绘制连线
        DrawAllConnections();

        TransferAllChildrenToTarget(MapMain, _persistentMapMain);
        TransferAllChildrenToTarget(Lines, _persistentLines);
    }

    /// <summary>
    /// 根据层数获取节点数量
    /// </summary>
    private int GetNodeCountByLayer(int layer)
    {
        //第1层固定4个
        if (layer == 1) return 4;
        if (layer == levelNumber) return 1;
        int lastlayerCount = allLayerNodes[layer - 2].Count;
        float randomVal = UnityEngine.Random.value;
        int count = lastlayerCount;
        if (randomVal < 0.45f)
        {
            if (count == 2) count += UnityEngine.Random.Range(0, 2);
            else if (count == 5) count += UnityEngine.Random.Range(-1, 1);
            else
            {
                float val = UnityEngine.Random.value;
                if (val < 0.4f) count += 1;
                else if (val < 0.8f) count -= 1;
            }
        }
        else
        {
            count += UnityEngine.Random.value < 0.5f ? 2 : -2;
        }

        // 限制范围
        return Mathf.Clamp(count, 2, 5);
    }

    /// <summary>
    /// 根据层数获取节点类型
    /// </summary>
    private NodeType GetNodeTypeByLayer(int layer)
    {
        // 最后1层固定Boss
        if (layer == levelNumber) return NodeType.Boss;
        // 第5层、第10层固定Shop
        if (layer == 5 || layer == 10) return NodeType.Shop;
        // 第1层固定Normal
        if (layer == 1) return NodeType.Normal;

        // 其他层按占比随机：Normal(45%)、Random(35%)、Shop(10%)、NewMonster(10%)
        float randomVal = UnityEngine.Random.value;
        if (randomVal < 0.45f) return NodeType.Normal;
        else if (randomVal < 0.8f) return NodeType.Random;
        else if (randomVal < 0.9f) return NodeType.Shop;
        else return NodeType.NewMonster;
    }

    /// <summary>
    /// 获取节点显示文本
    /// </summary>
    private string GetNodeDisplayText(NodeType type)
    {
        switch (type)
        {
            case NodeType.Normal: return $"战斗";
            case NodeType.Boss: return $"Boss";
            case NodeType.Shop: return $"商店";
            case NodeType.NewMonster: return $"招纳";
            case NodeType.Random: return $"?";
            default: return $"XXX";
        }
    }

    /// <summary>
    /// 生成节点之间的连接关系
    /// </summary>
    private void GenerateNodeConnections()
    {
        // 遍历每一层（最后一层不需要连接）
        for (int layer = 0; layer < allLayerNodes.Count - 1; layer++)
        {
            List<MapNode> currentLayer = allLayerNodes[layer];
            List<MapNode> nextLayer = allLayerNodes[layer + 1];
            int currentCount = currentLayer.Count;
            int nextCount = nextLayer.Count;

            int diff = currentCount - nextCount;
            int tempCount = 0;
            int i = 0; int j = 0;
            while (true)
            {
                if (i >= currentCount || j >= nextCount)break;
                currentLayer[i].NextNodes.Add(nextLayer[j]);
                if (diff < 0)//需要1连多
                {
                    if (currentCount - i > Mathf.Abs(diff))//还能先不1连多
                    {
                        if (tempCount >= 2 || UnityEngine.Random.Range(0, 2) < 1) { i++; j++; tempCount = 0; }//50%概率1连1
                        else { j++; diff++; tempCount++; } //50%概率1连多
                    }
                    else { j++; diff++; tempCount++; }//必须1连多
                }
                else if (diff > 0)//需要多连1
                {
                    if (nextCount - j > Mathf.Abs(diff))//还能先不多连1
                    {
                        if (UnityEngine.Random.Range(0, 2) < 1) { i++; j++; tempCount = 0; }//50%概率1连1
                        else { i++; diff--; tempCount = 0; }//50%概率多连1
                    }
                    else { i++; diff--; tempCount = 0; }//必须多连1
                }
                else//现在刚好
                {
                    if (currentCount - i >= 3)//剩余三个及以上，可以1连多或多连1
                    {
                        if(tempCount >=2)
                        {
                            int temp = UnityEngine.Random.Range(0, 2);
                            if (temp == 0) { i++; diff--; tempCount = 0; } //50%概率多连1
                            else { i++; j++; tempCount = 0; } //50%概率1连1
                        }
                        else
                        {
                            int temp = UnityEngine.Random.Range(0, 3);
                            if (temp == 0) { j++; diff++; tempCount++; } //33%概率1连多
                            else if (temp == 1) { i++; diff--; tempCount = 0; } //33%概率多连1
                            else { i++; j++; tempCount = 0; } //33%概率1连1
                        }
                    }
                    else
                    {
                        i++; j++; tempCount = 0;//只能1连1
                    }
                }
            }
            //处理未连接的节点
            if (i == currentCount) 
            {
                i--;
                while(j < nextCount)
                {
                    currentLayer[i].NextNodes.Add(nextLayer[j]);
                    j++;
                }
            }
            if(j == nextCount)
            {
                j--;
                while(i < currentCount)
                {
                    currentLayer[i].NextNodes.Add(nextLayer[j]);
                    i++;
                }
            }
        }

        for (int i = 0; i < allLayerNodes.Count - 1; i++)
        {
            for(int j = 0; j < allLayerNodes[i].Count; j++)
            {
                for (int k = 0; k < allLayerNodes[i][j].NextNodes.Count; k++)
                {
                    Debug.Log($"[{allLayerNodes[i][j].LayerIndex}-{allLayerNodes[i][j].YIndex}]连接了[{allLayerNodes[i][j].NextNodes[k].LayerIndex}-{allLayerNodes[i][j].NextNodes[k].YIndex}]");
                }
                   
            }
        }

    }
   
    /// <summary>
    /// 绘制所有节点之间的连线
    /// </summary>
    private void DrawAllConnections()
    {
        RectTransform linesRect = Lines.GetComponent<RectTransform>();
        Color lineColor = new Color(73f / 255f, 51f / 255f, 51f / 255f); // #493333
        RectTransform mapMainRect = MapMain.GetComponent<RectTransform>();

        foreach (var layerNodes in allLayerNodes)
        {
            foreach (var currentNode in layerNodes)
            {
                // 校验当前节点endPoint
                RectTransform currentEndRect = currentNode.endPoint.GetComponent<RectTransform>();
                if (currentEndRect == null)
                {
                    currentEndRect = currentNode.endPoint.AddComponent<RectTransform>();
                    RectTransform nodeRect = currentNode.GetComponent<RectTransform>();
                    currentEndRect.anchorMin = nodeRect.anchorMin;
                    currentEndRect.anchorMax = nodeRect.anchorMax;
                    currentEndRect.pivot = new Vector2(0.5f, 0.5f);
                }

                foreach (var nextNode in currentNode.NextNodes)
                {
                    // 校验下一层节点startPoint
                    if (nextNode.startPoint == null)
                    {
                        Debug.LogWarning($"节点[{nextNode.text.text}] 未设置startPoint");
                        continue;
                    }
                    RectTransform nextStartRect = nextNode.startPoint.GetComponent<RectTransform>();
                    if (nextStartRect == null)
                    {
                        nextStartRect = nextNode.startPoint.AddComponent<RectTransform>();
                        RectTransform nodeRect = nextNode.GetComponent<RectTransform>();
                        nextStartRect.anchorMin = nodeRect.anchorMin;
                        nextStartRect.anchorMax = nodeRect.anchorMax;
                        nextStartRect.pivot = new Vector2(0.5f, 0.5f);
                    }

                    // 5. 核心：坐标转换（解决偏移问题）
                    // 步骤1：空物体局部坐标 → 世界坐标
                    //Vector3 endWorldPos = currentEndRect.TransformPoint(currentEndRect.anchoredPosition);
                    //Vector3 startWorldPos = nextStartRect.TransformPoint(nextStartRect.anchoredPosition);
                    Vector3 endWorldPos = currentNode.endPoint.transform.position;
                    Vector3 startWorldPos = nextNode.startPoint.transform.position;

                    // 步骤2：世界坐标 → Lines父物体的局部坐标（关键！）
                    Vector2 endPosInLines = linesRect.InverseTransformPoint(endWorldPos);
                    Vector2 startPosInLines = linesRect.InverseTransformPoint(startWorldPos);

                    // 6. 创建连线对象（父物体设为Lines）
                    GameObject lineObj = new GameObject($"Line_{currentNode.LayerIndex}_{nextNode.LayerIndex}");
                    lineObj.transform.SetParent(Lines.transform, false); // 归到Lines下
                    Image lineImage = lineObj.AddComponent<Image>();
                    RectTransform lineRect = lineObj.GetComponent<RectTransform>();

                    // 7. 连线样式
                    if (lineSprite != null)
                    {
                        lineImage.sprite = lineSprite;
                    }
                    lineImage.color = lineColor;
                    lineImage.raycastTarget = false;
                    lineImage.type = Image.Type.Sliced;

                    // 8. 计算连线尺寸和角度
                    Vector2 dir = startPosInLines - endPosInLines;
                    float lineLength = dir.magnitude;
                    float lineAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                    // 9. 设置连线最终属性（基于Lines的局部坐标）
                    lineRect.anchorMin = new Vector2(0.5f, 0.5f);
                    lineRect.anchorMax = new Vector2(0.5f, 0.5f);
                    lineRect.pivot = new Vector2(0.5f, 0.5f);
                    lineRect.anchoredPosition = endPosInLines + dir / 2f;
                    lineRect.sizeDelta = new Vector2(lineLength, 2f); // 宽度可调整
                    lineRect.localEulerAngles = new Vector3(0, 0, lineAngle);
                    lineRect.localScale = Vector3.one;
                }
            }
        }
    }

    /// <summary>
    /// 清空所有节点和连线
    /// </summary>
    private void ClearAllNodesAndLines()
    {
        allLayerNodes.Clear();

        // 清空节点
        if (MapMain != null)
        {
            foreach (Transform child in MapMain.transform)
            {
                if(child.name == "Lines" != Lines)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        // 新增：清空连线
        if (Lines != null)
        {
            foreach (Transform child in Lines.transform)
            {
                Destroy(child.gameObject);
            }
        }

        foreach (Transform child in _persistentMapMain.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in _persistentLines.transform)
        {
            Destroy(child.gameObject);
        }
    }

    /// <summary>
    /// 将A物体的所有子物体转移到B物体下，保持世界坐标不变
    /// </summary>
    /// <param name="sourceObj">源物体A</param>
    /// <param name="targetObj">目标物体B</param>
    public static void TransferAllChildrenToTarget(GameObject sourceObj, GameObject targetObj)
    {
        // 先把所有子物体存入临时列表（避免遍历中修改层级导致的异常）
        Transform[] children = new Transform[sourceObj.transform.childCount];
        for (int i = 0; i < sourceObj.transform.childCount; i++)
        {
            children[i] = sourceObj.transform.GetChild(i);
        }

        foreach (Transform child in children)
        {
            if (child.name == "Lines") continue;
            //设置父物体时保持世界坐标不变（第二个参数false）
            child.SetParent(targetObj.transform, false);
        }
    }

    /// <summary>
    /// 函数2：将A物体的所有子物体克隆到B物体下，保持世界坐标不变
    /// </summary>
    /// <param name="sourceObj">源物体A</param>
    /// <param name="targetObj">目标物体B</param>
    public static void CloneAllChildrenToTarget(GameObject sourceObj, GameObject targetObj)
    {
        foreach (Transform child in sourceObj.transform)
        {
            if (child.name == "Lines") continue;

            //克隆子物体（实例化）
            GameObject clonedChild = Object.Instantiate(child.gameObject);

            //设置父物体并保持世界坐标不变（第二个参数false）
            clonedChild.transform.SetParent(targetObj.transform, false);

            //给克隆体加标识，方便区分
            clonedChild.name = $"{child.name}_Clone";

            MapNode clonedNode = clonedChild.GetComponent<MapNode>();
            if (clonedNode != null)
            {
                clonedNode.Init(clonedNode.LayerIndex, clonedNode.nodeType, clonedNode.text.text);
            }
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
