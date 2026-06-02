using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class mainUI : MonoBehaviour
{
    public GameObject pack;//背包
    public GameObject pack_item;//背包项目预制体
    public Transform pack_content;//背包项目容器
    public Player player;//玩家
    public Transform itemimage;
    public GameObject dragItem;//正在拖拽的物体
    public GameObject targeItemUI;//鼠标位置的UI
    public toolUI toolUI;//工具栏变量
    public List<GameObject> selectUIlist;//选中UI列表

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pack.SetActive(false);
    }

    public void Click_OpenPack()//打开背包
    {
        pack.SetActive(true);
        RefreshPack();
        PlaySelectSound(); //播放选中/打开音效
    }

    public void Click_ClosePack()//关闭背包
    {
        pack.SetActive(false);
        PlayCloseSound();
    }

    public void RefreshPack()//刷新背包
    {
        if(pack_content.childCount > 0)
        {
            foreach (Transform item in pack_content)
            {
                Destroy(item.gameObject);
            }
        }

        if(player.itemList_transform.childCount > 0)
        {
            foreach (Transform itemObject in player.itemList_transform)
            {
                GameObject newItem = Instantiate(pack_item, pack_content);
                itemUI iUi = newItem.GetComponent<itemUI>();
                iUi.item = itemObject.gameObject;
                ItemBase ibase = itemObject.GetComponent<ItemBase>();
                newItem.transform.GetChild(0).GetComponent<Image>().sprite = ibase.icon;
                newItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = ibase.itemName;
                newItem.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = ibase.GetDisplayNumber().ToString();
            }
        }

       
    }
    // Update is called once per frame
    void Update()
    {
        if (itemimage.gameObject.activeSelf)
        {
            itemimage.position = Input.mousePosition;
        }
    }

    public void GetItemToPack(GameObject item)//物品放进背包
    {

        if (item == null)
        {
            Debug.LogError("尝试添加空物品到背包！");
            return;
        }

        // 检查物品是否已经在背包中
        if (item.transform.parent == player.itemList_transform)
        {
            Debug.LogWarning($"物品 {item.name} 已经在背包中，跳过添加");
            return;
        }

        ItemBase sourceItem = item.GetComponent<ItemBase>();
        if (sourceItem == null)
        {
            Debug.LogError("物品没有ItemBase组件！");
            return;
        }

        Debug.Log($"处理物品进背包: {sourceItem.itemName}, 数量: {sourceItem.RuntimeNumber}, 实例ID: {item.GetInstanceID()}");

        bool player_have_item = false;//玩家背包判断物体
        GameObject player_self_item = null;//玩家拥有的对应物体

        foreach (Transform i in player.itemList_transform)
        {
            ItemBase targetItem = i.GetComponent<ItemBase>();
            if (targetItem == null) continue;

            // 更严格的比较，避免与自身比较
            if (targetItem.itemName == sourceItem.itemName && i.gameObject != item)
            {
                player_have_item = true;
                player_self_item = i.gameObject;
                Debug.Log($"找到相同物品进行合并: {targetItem.itemName}");
                break;
            }
        }

        if (player_have_item)//当玩家拥有对应物体的时候
        {
            ItemBase targetIB = player_self_item.GetComponent<ItemBase>();

            Debug.Log($"合并前 - 目标: {targetIB.RuntimeNumber}, 源: {sourceItem.RuntimeNumber}");

            targetIB.MergeWith(sourceItem);

            Debug.Log($"合并后 - 目标: {targetIB.RuntimeNumber}");

            // 安全的销毁逻辑，先清空工具引用
            if (item != null && item != targetIB.gameObject && IsSceneInstance(item))
            {
                // 清空可能的工具引用
                ClearToolReferenceIfExists(item);
                Debug.Log($"销毁合并的源物品: {item.name} (实例ID: {item.GetInstanceID()})");
                Destroy(item);
            }
        }
        else//当玩家没拥有对应果实的时候
        {
            if (item.activeSelf && IsSceneInstance(item))
            {
                Debug.Log($"移动场景实例到背包: {sourceItem.itemName}");

                ClearToolReferenceIfExists(item);
                item.transform.SetParent(player.itemList_transform);
                sourceItem.ResetRuntimeState();
            }
            else
            {
                // 实例化时重置运行时状态
                GameObject newFruit = Instantiate(item, player.itemList_transform);
                ItemBase newItemBase = newFruit.GetComponent<ItemBase>();
                if (newItemBase != null)
                {
                    newItemBase.ResetRuntimeState();
                    Debug.Log($"实例化新物品: {newItemBase.itemName}, 预制体数量: {newItemBase.number}, 重置后: {newItemBase.RuntimeNumber}");
                }
            }
        }
    }

    public void GetItemToTool(GameObject item,int index,bool alsoTool,int oldIndex)//物品放进快捷栏
    {
        //1.快捷栏是否是空的
        //2.判断是否快捷栏物体
        //3.对应物体是快捷栏，交换UI
        //4.否则创建新的物体，指定快捷栏

        bool toolUIisNull = true;//对应快捷栏是否等于空
        GameObject player_self_tool = null;//不为空，对应快捷栏原物品

        switch(index)
        {
            case 0:
                if (player.tool1 != null)
                {
                    toolUIisNull = false;
                    player_self_tool = player.tool1;
                }
                break;
            case 1:
                if (player.tool2 != null)
                {
                    toolUIisNull = false;
                    player_self_tool = player.tool2;
                }

                break;
            case 2:
                if (player.tool3 != null)
                {
                    toolUIisNull = false;
                    player_self_tool = player.tool3;
                }
                break;
            case 3:
                if (player.tool4 != null)
                {
                    toolUIisNull = false;
                    player_self_tool = player.tool4;
                }
                break;
            case 4:
                if (player.tool5 != null)
                {
                    toolUIisNull = false;
                    player_self_tool = player.tool5;
                }
                break;

        }

        if (toolUIisNull)//快捷栏空的
        {
            if (alsoTool)//放置物品是另一个快捷栏的
            {
                switch (index)//设置物品到新的快捷栏
                {
                    case 0:
                        player.tool1 = item;
                        break;
                    case 1:
                        player.tool2 = item;
                        break;
                    case 2:
                        player.tool3 = item;
                        break;
                    case 3:
                        player.tool4 = item;
                        break;
                    case 4:
                        player.tool5 = item;
                        break;

                }

                switch (oldIndex)//清空原本快捷栏
                {
                    case 0:
                        player.tool1 = null;
                        break;
                    case 1:
                        player.tool2 = null;
                        break;
                    case 2:
                        player.tool3 = null;
                        break;
                    case 3:
                        player.tool4 = null;
                        break;
                    case 4:
                        player.tool5 = null;
                        break;

                }
            }
            else//如果放置物品不是来自快捷栏的
            {

                item.transform.SetParent(player.tool_transform);
                switch (index)//设置物品到新的快捷栏
                {
                    case 0:
                        player.tool1 = item;
                        break;
                    case 1:
                        player.tool2 = item;
                        break;
                    case 2:
                        player.tool3 = item;
                        break;
                    case 3:
                        player.tool4 = item;
                        break;
                    case 4:
                        player.tool5 = item;
                        break;

                }
            }
        }
        else//快捷栏不是空的
        {
            if(player_self_tool.GetComponent<ItemBase>().itemName == item.GetComponent<ItemBase>().itemName)//判断两个物体是否名称一致
            {
                
                ItemBase targetIB = player_self_tool.GetComponent<ItemBase>();
                ItemBase sourceIB = item.GetComponent<ItemBase>();
                targetIB.MergeWith(sourceIB);

                if (alsoTool) // 只有当拖拽源也是快捷栏时才需要清空
                {
                    switch (oldIndex)
                    {
                        case 0:
                            player.tool1 = null;
                            break;
                        case 1:
                            player.tool2 = null;
                            break;
                        case 2:
                            player.tool3 = null;
                            break;
                        case 3:
                            player.tool4 = null;
                            break;
                        case 4:
                            player.tool5 = null;
                            break;
                    }

                    // 销毁被拖拽的物品，因为它已经合并到目标位置
                    Destroy(item);
                }
                else
                {
                    // 如果来自背包，只需要销毁背包中的物品
                    Destroy(item);
                }
            }
            else
            {
                if (alsoTool)//放置物品是另一个快捷栏的
                {
                    GameObject mobject = null;//中介物体
                    switch (index)//获取原本快捷栏A对应物体
                    {
                        case 0:
                            mobject = player.tool1;
                            break;
                        case 1:
                            mobject = player.tool2;
                            break;
                        case 2:
                            mobject = player.tool3;
                            break;
                        case 3:
                            mobject = player.tool4;
                            break;
                        case 4:
                            mobject = player.tool5;
                            break;

                    }

                    switch (index)//设置快捷栏B的物体到快捷栏A
                    {
                        case 0:
                            player.tool1 = item;
                            break;
                        case 1:
                            player.tool2 = item;
                            break;
                        case 2:
                            player.tool3 = item;
                            break;
                        case 3:
                            player.tool4 = item;
                            break;
                        case 4:
                            player.tool5 = item;
                            break;

                    }

                    switch (oldIndex)//设置快捷栏A的物品到被拖拽的快捷栏B
                    {
                        case 0:
                            player.tool1 = mobject;
                            break;
                        case 1:
                            player.tool2 = mobject;
                            break;
                        case 2:
                            player.tool3 = mobject;
                            break;
                        case 3:
                            player.tool4 = mobject;
                            break;
                        case 4:
                            player.tool5 = mobject;
                            break;

                    }
                }
                else//如果放置物品不是来自快捷栏的，来自背包
                {
                    GameObject mobject = null;//中介物体
                    item.transform.SetParent(player.tool_transform);
                    switch (index)//获取原本快捷栏A对应物体
                    {
                        case 0:
                            mobject = player.tool1;
                            break;
                        case 1:
                            mobject = player.tool2;
                            break;
                        case 2:
                            mobject = player.tool3;
                            break;
                        case 3:
                            mobject = player.tool4;
                            break;
                        case 4:
                            mobject = player.tool5;
                            break;

                    }

                    mobject.transform.SetParent(player.itemList_transform);
                    switch (index)//设置快捷栏B的物体到快捷栏A
                    {
                        case 0:
                            player.tool1 = item;
                            break;
                        case 1:
                            player.tool2 = item;
                            break;
                        case 2:
                            player.tool3 = item;
                            break;
                        case 3:
                            player.tool4 = item;
                            break;
                        case 4:
                            player.tool5 = item;
                            break;

                    }


                    GetItemToPack(mobject);
                }
            }
        }




        
    }

    public void ShowSelectUi(int index)//显示选中的工具栏UI
    {
        foreach (GameObject s in selectUIlist)//遍历选中UI列表，全部隐藏
        {
            s.SetActive(false);
        }
        selectUIlist[index].SetActive(true);//激活选中的UI
    }

    private void PlayCloseSound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayCloseSound();
        }
    }

    private void PlaySelectSound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySelectSound();
        }
    }

    private bool IsSceneInstance(GameObject obj)
    {
        return obj != null && obj.scene.IsValid() && obj.scene.isLoaded;
    }

    private void ClearToolReferenceIfExists(GameObject item)
    {
        if (player.tool1 == item)
        {
            player.tool1 = null;
            Debug.Log($"清空 tool1 引用: {item.name}");
        }
        if (player.tool2 == item)
        {
            player.tool2 = null;
            Debug.Log($"清空 tool2 引用: {item.name}");
        }
        if (player.tool3 == item)
        {
            player.tool3 = null;
            Debug.Log($"清空 tool3 引用: {item.name}");
        }
        if (player.tool4 == item)
        {
            player.tool4 = null;
            Debug.Log($"清空 tool4 引用: {item.name}");
        }
        if (player.tool5 == item)
        {
            player.tool5 = null;
            Debug.Log($"清空 tool5 引用: {item.name}");
        }
    }
}
