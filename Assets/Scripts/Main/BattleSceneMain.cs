using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleSceneMain : MonoBehaviour
{
    List<Monster> PlayersMonsterList = new();
    List<Monster> EnemyMonsterList = new();
    public GameObject simpleInfoPrefab;
    public Canvas mainCanvas;

    public List<Vector3> place;

    void Start()
    {
        Monster m = new Monster();
        m.Initialize();
        PlayersMonsterList.Add(m);
        PlayersMonsterList.Add(m);
        EnemyMonsterList.Add(m);
        EnemyMonsterList.Add(m);
        EnemyMonsterList.Add(m);

        int i = 0;
        foreach (Monster monster in EnemyMonsterList)
        {
            GameObject simpleInfo = Instantiate(
                simpleInfoPrefab,
                mainCanvas.transform
            );
            simpleInfo.transform.localPosition = place[i++];
            SimpleInfoCotrol simpleInfoCotrol = simpleInfo.GetComponent<SimpleInfoCotrol>();
            simpleInfoCotrol.SetMonster(monster);
            if (i == 3) break;
        }
        i = 3;
        foreach (Monster monster in PlayersMonsterList)
        {
            GameObject simpleInfo = Instantiate(
                simpleInfoPrefab,
                mainCanvas.transform
            );
            simpleInfo.transform.localPosition = place[i++];
            SimpleInfoCotrol simpleInfoCotrol = simpleInfo.GetComponent<SimpleInfoCotrol>();
            simpleInfoCotrol.SetMonster(monster);
            if (i == 6) break;
        }
    }

    void Update()
    {
        
    }
}
