using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ShopSceneMain : MonoBehaviour
{
    /// <summary>
    /// <para>0：商店左 | 1：商店右</para>
    /// <para>2：背包</para>
    /// <para>3：属性 | 4：技能 | 5：遗物</para>
    /// </summary>
    public List<GameObject> Views;
    public List<Button> buttons;

    public TMP_Text coinText;
    public List<relicItem> relicItems = new();
    public List<skillItem> skillItems = new();
    public TMP_Text descriptionText;
    public TMP_Text priceText;
    public TMP_Text refreshText;
    public TMP_Text relicNameText;
    public TMP_Text relicRarityText;

    public TMP_Text skillDescriptionText;
    public TMP_Text skillNameText;
    public TMP_Text skillRarityText;
    public GameObject coinObjects;
    public GameObject SkillLevelUpButton;

    public Queue<Relics> relicTypes;
    public List<Relics> usedRelicType = new();
    public relicItem currentRelicItem;
    public skillItem currentSkillItem;
    public PackageViewCotrol packageViewCotrol;
    public int refreshPrice = 2;//刷新价格
    public int skillRefreshPrice = 5;//技能刷新价格
    bool isSkillLevelUp = false;//是否为技能升级商店
    bool first = true;//是否为第一次进入技能升级商店

    List<Skill> AllSkillList = new();

    public GameObject mainBook;
    public GameObject SkillLevelUpBook;

    private void Start()
    {

        SkillLevelUpBook.SetActive(false);
        mainBook.SetActive(true);
        SkillLevelUpButton.SetActive(GameData.NextShopCanLevelUpSkill);

        List<Relics> temp = GameData.AllRelics;
        relicTypes = new Queue<Relics>(temp.OrderBy(t => UnityEngine.Random.value));
        GameData.playerTeam.ExecuteForAllMonsters(m =>
        {
            foreach (var skill in m.SkillList)
            {
                //Debug.Log($"<color=green>技能：{skill.skillName} 等级：{skill.skillLevel}</color>");
                if (skill.skillLevel < 3 && skill.skillTypeName != Skills.NormalAttack)//只加入未满级的技能且非普通攻击
                    AllSkillList.Add(skill);
            }
        }, false);

        //先隐藏所有遗物项，再根据GameData.ShopRelicCount显示对应数量的遗物项
        foreach (var item in relicItems) item.gameObject.SetActive(false);
        for (int i = 0; i < GameData.ShopRelicCount; i++) 
        {
            if (i >= relicItems.Count) break;
            relicItems[i].gameObject.SetActive(true); 
        }

        updateRelicItems();
        coinText.text = $"金币:{GameData.coin}";
        priceText.text = $"价格:[未选择]";
        descriptionText.text = "";
        refreshPrice = GameData.RefreshRelicFirstPrice;
        skillRefreshPrice = GameData.RefreshSkillPrice;
        refreshText.text = $"刷新-{refreshPrice}金币";

        packageViewCotrol.Init();
        packageViewCotrol.TransferButton.gameObject.SetActive(false);

        ShopButtonOnClick();//默认打开商店面板
    }

    private void Update()
    {
        //快捷键：B=背包 | Ctrl=背包/怪物切换 | Q=属性 W=技能 E=遗物
        if (Input.GetKeyDown(KeyCode.B))
        {
            BackageButtonOnClick();
        }

        if (Views[2].activeSelf && (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)))
        {
            packageViewCotrol.ButtonOnclick();
        }


        if (Views[2].activeSelf && Input.GetKeyDown(KeyCode.Q))
        {
            InfoButtonOnClick();
        }
        else if (Views[2].activeSelf && Input.GetKeyDown(KeyCode.W))
        {
            SkillButtonOnClick();
        }
        else if (Views[2].activeSelf && Input.GetKeyDown(KeyCode.E))
        {
            RelicButtonOnClick();
        }
    }

    void updateRelicItems()                                                           
    {
        currentRelicItem = null;
        priceText.text = $"价格:[未选择]";
        descriptionText.text = "";
        relicNameText.text = "";
        relicRarityText.text = "";
        List<Relics> usingRelics = new();
        foreach (relicItem item in relicItems)
        {
            item.alreadyText.gameObject.SetActive(item.alreadyBuy);
            if (item.alreadyBuy || !item.gameObject.activeSelf) continue;
            if (relicTypes.Count == 0)//没有元素了就用已经使用过的队列洗牌
            {
                relicTypes = new Queue<Relics>(usedRelicType.OrderBy(t => UnityEngine.Random.value));
                usedRelicType.Clear();
            }
            Relic tempRelic = RelicFactory.CreateRelic(relicTypes.Peek());
            usingRelics.Add(relicTypes.Dequeue());//取出relicTypes第一个元素放到正在使用的队列里。
            item.relic = tempRelic;
            item.nameText.text = tempRelic.relicName;

            item.button.onClick.RemoveAllListeners();
            item.button.onClick.AddListener(() => {
                currentRelicItem = item;
                descriptionText.text = tempRelic.description;
                priceText.text = $"价格:{tempRelic.price}";
                relicNameText.text = tempRelic.relicName;
                relicRarityText.text = GameData.RarityToString(tempRelic.rarity);
            });
        }
        //将usingRelics的内容放入usedRelicType
        /* 为什么需要usingRelics？
           A：relicTypes B：usedRelicType C：usingRelics
           A：143625 B：空 C：空
           A：25 B：1436 C：1436
           A：5 B：14362 C：2
           A：空 B：143625 C：25
           如果每次直接将usedRelicType刷新给relicTypes，则会出现重复的遗物类型（如当前的25）
         */
        foreach (var relic in usingRelics)
        {
            usedRelicType.Add(relic);
        }
        /*
        //debug.log：relicTypes和usedRelicType的内容
        string relicTypesStr = "relicTypes: ";
        foreach (var relic in relicTypes)
        {
            relicTypesStr += "[" + relic.ToString() + "]";
        }
        Debug.Log($"<color=yellow>{relicTypesStr}</color>");
        string usedRelicTypeStr = "usedRelicType: ";
        foreach (var relic in usedRelicType)
        {
            usedRelicTypeStr += "[" + relic.ToString() + "]";
        }
        Debug.Log($"<color=yellow>{usedRelicTypeStr}</color>");*/
    }

    public void BuyButtonOnClick()
    {
        Relic currentRelic = currentRelicItem.relic;
        if (currentRelicItem == null)
        {
            TipsManager.Instance.ShowTips("请先选择一个遗物");
            return;
        }
        else if(GameData.coin < currentRelic.price)
        {
            TipsManager.Instance.ShowTips("金币不足！"); 
            return;
        }
        else if (currentRelicItem.alreadyBuy)
        {
            TipsManager.Instance.ShowTips("该遗物已购买！");
            return;
        }
        GameData.coin -= currentRelic.price;
        coinText.text = $"金币:{GameData.coin}";
        currentRelicItem.alreadyBuy = true;
        currentRelicItem.alreadyText.gameObject.SetActive(true);
        GameData.BackpackRelics.Add(currentRelic);
        GameData.AllRelics.Remove(currentRelic.relicTypeNmae);
        usedRelicType.RemoveAll(r => r == currentRelic.relicTypeNmae);
        
        //由于Queue不支持删除中间元素，这里先转成List，删除后再转回Queue
        List<Relics> tempList2 = relicTypes.ToList();
        tempList2.RemoveAll(r => r == currentRelic.relicTypeNmae);
        relicTypes = new Queue<Relics>(tempList2);
        
        TipsManager.Instance.ShowTips($"遗物{currentRelic.relicName}购买成功！",tipsColor: new Color(220,220,139));
        currentRelicItem = null;
        priceText.text = $"价格:[未选择]";
        descriptionText.text = "";
    }

    public void ContinueButtonOnClick()
    {
        SceneManager.LoadScene("LevelMapScene");
    }

    public void refreshButtonOnClick()
    {
        if (GameData.coin < refreshPrice)
        {
            TipsManager.Instance.ShowTips("金币不足!");
            return;
        }
        GameData.coin -= refreshPrice;
        coinText.text = $"金币:{GameData.coin}";
        if (refreshPrice < 10)
        {
            refreshPrice += 2;
            refreshText.text = $"刷新-{refreshPrice}金币";
        }
        updateRelicItems();
    }

    public void ShopButtonOnClick()
    {
        if (isSkillLevelUp) return;
        coinObjects.gameObject.SetActive(true);
        Views[0].SetActive(true);
        Views[1].SetActive(true);
        Views[2].SetActive(false);
        Views[3].SetActive(false);
        Views[4].SetActive(false);
        Views[5].SetActive(false);
        foreach (var btn in buttons)
        {
            btn.interactable = false;
        }
        relicNameText.text = "";
        relicRarityText.text = "";
    }

    public void BackageButtonOnClick()
    {
        if (isSkillLevelUp) return;
        coinObjects.gameObject.SetActive(false);
        Views[0].SetActive(false);
        Views[1].SetActive(false);
        Views[2].SetActive(true);
        Views[3].SetActive(false);
        Views[4].SetActive(false);
        Views[5].SetActive(false);
        foreach (var btn in buttons)
        {
            btn.interactable = true;
        }

        packageViewCotrol.CreatMonsterNames(GameData.playerTeam.monsterList);
        packageViewCotrol.currentMonster = null;
        packageViewCotrol.ButtonOnclick(NeedChange: false);
    }

    public void InfoButtonOnClick()
    {
        if (isSkillLevelUp) return;
        Views[4].SetActive(false);
        Views[5].SetActive(false);

        Views[3].SetActive(true);
        packageViewCotrol.rightView = RightViewState.InfoView;

        packageViewCotrol.MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
        packageViewCotrol.TransferButton.gameObject.SetActive(false);
    }

    /// <summary>
    /// 技能按钮点击事件-W
    /// </summary>
    public void SkillButtonOnClick()
    {
        if (isSkillLevelUp) return;
        Views[3].SetActive(false);
        Views[5].SetActive(false);

        Views[4].SetActive(true);
        packageViewCotrol.rightView = RightViewState.SkillView;

        if (packageViewCotrol.isBackageSkillorRelic)
        {
            packageViewCotrol.TransferButtonText.text = "装备";
            packageViewCotrol.MonsterName.text = "背包:";
            packageViewCotrol.TransferButton.gameObject.SetActive(true);
        }
        else
        {
            packageViewCotrol.TransferButtonText.text = "卸下";
            packageViewCotrol.MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
            packageViewCotrol.TransferButton.gameObject.SetActive(false);
        }

    }

    /// <summary>
    /// 遗物按钮点击事件-E
    /// </summary>
    public void RelicButtonOnClick()
    {
        if (isSkillLevelUp) return;
        Views[3].SetActive(false);
        Views[4].SetActive(false);

        Views[5].SetActive(true);
        packageViewCotrol.rightView = RightViewState.RelicView;


        if (packageViewCotrol.isBackageSkillorRelic)
        {
            packageViewCotrol.TransferButtonText.text = "装备";
            packageViewCotrol.MonsterName.text = "背包:";
        }
        else
        {
            packageViewCotrol.TransferButtonText.text = "卸下";
            packageViewCotrol.MonsterName.text = packageViewCotrol.currentMonster != null ? packageViewCotrol.currentMonster.mName + ":" : "";
        }
        packageViewCotrol.TransferButton.gameObject.SetActive(true);
    }

    public void SkillLevelUpButtonOnClick()//打开技能升级商店
    {
        if (AllSkillList.Count == 0)
        {
            TipsManager.Instance.ShowTips("没有可升级的技能了！");
            return;
        }
        isSkillLevelUp = true;
        mainBook.SetActive(false);
        SkillLevelUpBook.SetActive(true);
        if(first)
        {
            updateSkillItem();
            first = false;
        }
    }

    public void CloseButtonOnClick()//关闭技能升级商店
    {
        isSkillLevelUp = false;
        SkillLevelUpBook.SetActive(false);
        mainBook.SetActive(true);
    }

    public void SkillRefreshiButtonOnClick()
    {
        if (GameData.coin < skillRefreshPrice)
        {
            TipsManager.Instance.ShowTips("金币不足!");
            return;
        }
        GameData.coin -= skillRefreshPrice;
        coinText.text = $"金币:{GameData.coin}";
        updateSkillItem();
    }

    public void LevelUpButtonOnClick()
    {
        if (currentSkillItem == null)
        {
            TipsManager.Instance.ShowTips("请先选择一个技能");
            return;
        }
        if(currentSkillItem.alreadyBuy)
        {
            TipsManager.Instance.ShowTips("该技能已过升级！");
            return;
        }
        if (GameData.coin < currentSkillItem.levelUpPrice)
        {
            TipsManager.Instance.ShowTips("金币不足！");
            return;
        }
        Skill currentSkill = currentSkillItem.skill;
        GameData.coin -= currentSkillItem.levelUpPrice;
        coinText.text = $"金币:{GameData.coin}";
        currentSkill.skillLevel += 1;
        AllSkillList.Remove(currentSkill);//只要升级一次就移除，想升满需要下次进入商店再升
        TipsManager.Instance.ShowTips($"技能{currentSkill.skillName}升级成功！\n当前等级：{currentSkill.skillLevel}", tipsColor: new Color(220, 220, 139));
        currentSkillItem.alreadyBuy = true;
        currentSkillItem.alreadyText.gameObject.SetActive(true);
        skillDescriptionText.text = currentSkill.description;
        currentSkillItem.levelUpPrice = currentSkill.skillLevel switch
        {
            1 => (int)(currentSkill.price * 1.5),
            2 => currentSkill.price * 2,
            _ => currentSkillItem.levelUpPrice
        };
        priceText.text = $"价格:{currentSkillItem.levelUpPrice}";
        currentSkillItem = null;
    }

    void updateSkillItem()
    {
        currentSkillItem = null;
        priceText.text = $"价格:[未选择]";
        skillDescriptionText.text = "";
        skillNameText.text = "";
        skillRarityText.text = "";
        foreach (var item in skillItems)
        {
            item.gameObject.SetActive(false);
        }
        List<Skill> randSkills = AllSkillList.OrderBy(t => UnityEngine.Random.value).Take(Mathf.Min(3, AllSkillList.Count)).ToList();
        for (int i = 0; i < randSkills.Count; i++) 
        {
            skillItems[i].alreadyText.gameObject.SetActive(skillItems[i].alreadyBuy);
            skillItems[i].gameObject.SetActive(true);
            if ( skillItems[i].alreadyBuy) continue;
            Skill tempSkill = randSkills[i];
            skillItem tempSkillItem = skillItems[i];
            tempSkillItem.levelUpPrice = tempSkill.skillLevel switch
            {
                1 => (int)(tempSkill.price * 1.5),
                2 => tempSkill.price * 2,
                _ => tempSkillItem.levelUpPrice
            };
            skillItems[i].skill = tempSkill;
            skillItems[i].nameText.text = tempSkill.skillName;
            skillItems[i].button.onClick.RemoveAllListeners();
            skillItems[i].button.onClick.AddListener(() => {
                currentSkillItem = tempSkillItem;
                skillDescriptionText.text = tempSkill.description;
                priceText.text = $"价格:{tempSkillItem.levelUpPrice}";
                skillNameText.text = tempSkill.skillName;
                skillRarityText.text = GameData.RarityToString(tempSkill.rarity);
            });
        }
    }
}
