using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapNode : MonoBehaviour
{
    public int LayerIndex;//该结点位于第几层
    public int YIndex;//该结点位于该层的第几个位置
    public NodeType nodeType;//结点类型
    public GameObject node;//结点本体，里面挂载了text和button
    public TMP_Text text;//结点显示文本
    public Button button;//结点按钮,点击后进入该结点对应的关卡
    public GameObject startPoint;//该节点的起始连接点（只存坐标）
    public GameObject endPoint;//该节点的结束连接点（只存坐标）
    //存储当前节点连接的下一层节点
    public List<MapNode> NextNodes = new List<MapNode>();

    private void OnTransformParentChanged()
    {
        BindClickEvent();
    }

    public void Init(int index,NodeType type,string displayText)
    {
        LayerIndex = index;
        nodeType = type;
        text.text = displayText;
        BindClickEvent();

    }

    private void BindClickEvent()
    {
        // 先清空，避免重复绑定
        button.onClick.RemoveAllListeners();
        // 核心点击逻辑
        button.onClick.AddListener(() =>
        {
            LevelMapSceneMain.LevelIndex++;
            LevelMapSceneMain.NextNodesYIndex.Clear();
            foreach (MapNode node in NextNodes)
            {
                LevelMapSceneMain.NextNodesYIndex.Add(node.YIndex);
            }
            switch (nodeType)
            {
                case NodeType.Normal:
                    SceneManager.LoadScene("BattleScene1");
                    break;
                case NodeType.Shop:
                    SceneManager.LoadScene("ShopScene");
                    break;
                case NodeType.NewMonster:
                    SceneManager.LoadScene("ChooseMonsterScene");
                    break;
                case NodeType.Random:
                    float randomVal = UnityEngine.Random.value;
                    if (randomVal < 0.85f)
                    {
                        SceneManager.LoadScene("SpecialEventScene");
                    }
                    else
                    {
                        int temp = UnityEngine.Random.Range(0, 3);
                        if (temp == 0) SceneManager.LoadScene("BattleScene");
                        else if (temp == 1) SceneManager.LoadScene("ShopScene");
                        else SceneManager.LoadScene("ChooseMonsterScene");
                    }
                    break;
                case NodeType.Boss:
                    Debug.Log("别急，还没做好呢");
                    break;
                default:
                    Debug.LogWarning("未知节点类型");
                    break;
            }
        });
    }
}

public enum NodeType
{
    Normal,//普通
    //Elite,//精英
    Boss,//Boss
    Shop,//商店
    NewMonster,//新怪物
    Random//随机
}
