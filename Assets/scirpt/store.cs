using TMPro;
using UnityEngine;

public class store : MonoBehaviour
{
    public Player player;
    public TextMeshProUGUI player_money_text;//玩家金币的脚本
    public GameObject 小麦种子;
    public GameObject 茄子种子;
    public GameObject 小麦果实; // 需要在Unity中拖拽赋值
    public GameObject 茄子果实; // 需要在Unity中拖拽赋值


    // Update is called once per frame
    void Update()
    {
        player_money_text.text = player.Money.ToString();
    }

    public void Click_close_store()//点击关闭商店
    {
        gameObject.SetActive(false);
        PlayCloseSound(); // 播放关闭音效
    }

    public void Click_buy_小麦种子()
    {
        bool purchaseSuccess = buy(20, 小麦种子);
        if (purchaseSuccess)
        {
            PlayBuySound(); // 只在购买成功时播放购买音效
        }
    }
    public void Click_buy_茄子种子()
    {
        bool purchaseSuccess = buy(30, 茄子种子);
        if (purchaseSuccess)
        {
            PlayBuySound(); // 只在购买成功时播放购买音效
        }
    }

    public bool buy(int 价格, GameObject 对应商品)//购买事件
    {
        if(价格 <= player.Money)
        {
            player.Money -= 价格;
            bool player_have_seed = false;//玩家背包判断种子
            GameObject player_self_seed = null;//玩家拥有的对应种子物体

            foreach (Transform item in player.itemList_transform)
            {
                if (item.GetComponent<ItemBase>().itemName == 对应商品.GetComponent<ItemBase>().itemName)
                {
                    player_have_seed = true;
                    player_self_seed = item.gameObject;
                    break; 
                }
            }
            if (player_have_seed)//当玩家拥有对应果实的时候
            {
                ItemBase itemBase = player_self_seed.GetComponent<ItemBase>();
                // 同时更新 number 和 RuntimeNumber
                itemBase.number += 5;
                itemBase.RuntimeNumber += 5; // 更新运行时数量
                Debug.Log($"增加已有种子: {itemBase.itemName}, 新数量: {itemBase.RuntimeNumber}");
            }
            else//当玩家没拥有对应果实的时候
            {
                GameObject newFruit = Instantiate(对应商品, player.itemList_transform);
                ItemBase newItemBase = newFruit.GetComponent<ItemBase>();
                if (newItemBase != null)
                {
                    // 设置正确的数量
                    newItemBase.number = 5;
                    newItemBase.ResetRuntimeState(); // 重置运行时状态
                    Debug.Log($"创建新种子: {newItemBase.itemName}, 数量: {newItemBase.RuntimeNumber}");
                }
            }
            mainUI mainUI = GameObject.Find("mainUI").GetComponent<mainUI>();
            if (mainUI != null)
            {
                mainUI.RefreshPack();
            }

            return true; // 购买成功，返回true
        }

   
        else
        {
            Debug.Log("金币不足，无法购买");
            return false; // 购买失败，返回false
        }
    }

    // 出售茄子果实功能
    public void Click_sell_茄子()
    {
        SellItem("茄子果实", 15); // 茄子售价15金币
    }

    //出售小麦果实功能  
    public void Click_sell_小麦()
    {
        SellItem("小麦果实", 10); // 小麦售价10金币
    }

    //通用出售方法
    private void SellItem(string itemName, int sellPrice)
    {
        bool soldSuccessfully = false;

        // 遍历玩家背包寻找对应的果实
        foreach (Transform item in player.itemList_transform)
        {
            ItemBase itemBase = item.GetComponent<ItemBase>();
            if (itemBase != null && itemBase.itemName == itemName && itemBase.RuntimeNumber > 0) // 🟢 修复：使用 RuntimeNumber
            {
                //同时减少 number 和 RuntimeNumber
                itemBase.number -= 1;
                itemBase.RuntimeNumber -= 1;

                // 增加玩家金币
                player.Money += sellPrice;

                // 如果数量为0，销毁该物品
                if (itemBase.RuntimeNumber <= 0)
                {
                    Destroy(item.gameObject);
                }

                // 刷新背包显示
                mainUI mainUI = GameObject.Find("mainUI").GetComponent<mainUI>();
                if (mainUI != null)
                {
                    mainUI.RefreshPack();
                }

                Debug.Log($"成功出售1个{itemName}，获得{sellPrice}金币，剩余数量: {itemBase.RuntimeNumber}");
                soldSuccessfully = true;
                break;
            }
        }

        if (soldSuccessfully)
        {
            PlaySellSound();
        }
        else
        {
            Debug.Log($"背包中没有{itemName}果实可以出售");
        }
    

}

    private void PlayBuySound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayBuySound();
        }
    }

    private void PlaySellSound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySellSound();
        }
    }

    private void PlayCloseSound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayCloseSound();
        }
    }
}
