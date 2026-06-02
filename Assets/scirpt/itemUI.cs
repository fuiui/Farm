using System;
using UnityEngine;
using UnityEngine.UI;

public class itemUI : MonoBehaviour
{
    public GameObject item;
    public bool isPackUI;
    public Player player;
    public mainUI mainUI;
    public toolUI toolUI;


    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        mainUI = GameObject.Find("mainUI").GetComponent<mainUI>();
        toolUI = mainUI.transform.Find("toolUI").GetComponent<toolUI>();
    }

    public void Click_this()
    {
        if(isPackUI == false)
        {
            player.selectTool = transform.GetSiblingIndex() + 1;
            mainUI.ShowSelectUi(transform.GetSiblingIndex());
            PlaySelectSound(); // 播放选中音效
        }
    }


    public void BeginDrag()
    {
        mainUI.itemimage.gameObject.SetActive(true);
        mainUI.itemimage.GetComponent<Image>().sprite = item.GetComponent<ItemBase>().icon;
        mainUI.dragItem = item;
    }

    public void OnDrag()
    {

    }

    public void OverDrag()
    {
        mainUI.itemimage.gameObject.SetActive(false);

        // 处理无效拖放区域（拖到背包和工具栏之外）
        if (mainUI.targeItemUI == null || mainUI.targeItemUI == this || !IsValidDropTarget())
        {
            HandleInvalidDrop();
            return;
        }


        // 有效的拖放处理
        if (mainUI.targeItemUI.GetComponent<itemUI>().isPackUI) // 目标格子是背包里的
        {
            if (isPackUI) // 拖拽的物体是背包里的
            {
                // 背包内拖拽，暂时不处理
            }
            else // 拖拽的物体是快捷栏里的
            {
                int index = transform.GetSiblingIndex();

                // 先获取物品引用，再清空工具引用
                GameObject itemToMove = item; // 保存引用

                // 清空快捷栏引用
                switch (index)
                {
                    case 0:
                        player.tool1 = null;
                        Debug.Log($"清空 tool1 引用");
                        break;
                    case 1:
                        player.tool2 = null;
                        Debug.Log($"清空 tool2 引用");
                        break;
                    case 2:
                        player.tool3 = null;
                        Debug.Log($"清空 tool3 引用");
                        break;
                    case 3:
                        player.tool4 = null;
                        Debug.Log($"清空 tool4 引用");
                        break;
                    case 4:
                        player.tool5 = null;
                        Debug.Log($"清空 tool5 引用");
                        break;
                }

                if (itemToMove != null)
                {
                    mainUI.GetItemToPack(itemToMove);
                }
                item = null;
            }
        }
        else // 目标格子是快捷栏里的
        {
            if (isPackUI) // 拖拽的物体是背包里的
            {
                item.transform.SetParent(player.tool_transform);
                int index = mainUI.targeItemUI.transform.GetSiblingIndex();
                mainUI.GetItemToTool(item, index, false, 0);
            }
            else // 拖拽的物体是快捷栏里的
            {
                int index = mainUI.targeItemUI.transform.GetSiblingIndex();
                int index2 = transform.GetSiblingIndex();
                mainUI.GetItemToTool(item, index, true, index2);
            }
        }

        // 确保UI正确刷新
        mainUI.RefreshPack();
        toolUI.Refresh();

        // 在刷新后重新设置item引用
        if (!isPackUI && item == null)
        {
            // 如果是快捷栏UI且物品被移走，重新获取当前工具引用
            int toolIndex = transform.GetSiblingIndex();
            GameObject currentTool = GetToolByIndex(toolIndex);
            if (currentTool != null)
            {
                item = currentTool;
            }
        }
    }

    private void HandleInvalidDrop()
    {
        Debug.Log($"无效拖放区域，重置物品: {item?.name}");

        if (item == null)
        {
            Debug.LogError("物品引用为null，无法处理无效拖放");
            return;
        }

        // 如果是背包物品拖到无效区域，不做处理（保持原位）
        if (isPackUI)
        {
            Debug.Log("背包物品拖到无效区域，保持原位");
            return;
        }

        // 工具栏物品拖到无效区域
        int toolIndex = transform.GetSiblingIndex();

        // 检查物品是否还在场景中
        if (item == null)
        {
            Debug.LogError($"物品已被销毁，无法恢复！工具索引: {toolIndex}");

            // 强制清空引用，避免后续错误
            switch (toolIndex)
            {
                case 0: player.tool1 = null; break;
                case 1: player.tool2 = null; break;
                case 2: player.tool3 = null; break;
                case 3: player.tool4 = null; break;
                case 4: player.tool5 = null; break;
            }

            toolUI.Refresh();
            return;
        }

        // 恢复工具栏引用
        switch (toolIndex)
        {
            case 0:
                player.tool1 = item;
                Debug.Log($"恢复 tool1 引用: {item.name}");
                break;
            case 1:
                player.tool2 = item;
                Debug.Log($"恢复 tool2 引用: {item.name}");
                break;
            case 2:
                player.tool3 = item;
                Debug.Log($"恢复 tool3 引用: {item.name}");
                break;
            case 3:
                player.tool4 = item;
                Debug.Log($"恢复 tool4 引用: {item.name}");
                break;
            case 4:
                player.tool5 = item;
                Debug.Log($"恢复 tool5 引用: {item.name}");
                break;
        }

        // 确保物品在正确的父级下
        if (item.transform.parent != player.tool_transform)
        {
            item.transform.SetParent(player.tool_transform);
            Debug.Log($"重置物品父级: {item.name} -> tool_transform");
        }

        // 刷新UI显示
        toolUI.Refresh();
        mainUI.RefreshPack();

        Debug.Log($"无效拖放处理完成: {item.name} 已恢复");
    }


    private bool IsValidDropTarget()
    {
        // 如果目标UI是自己，无效
        if (mainUI.targeItemUI == this)
            return false;

        // 如果拖拽源和目标相同（快捷栏拖到同一个快捷栏），无效
        if (!isPackUI && mainUI.targeItemUI != null)
        {
            itemUI targetUI = mainUI.targeItemUI.GetComponent<itemUI>();
            if (targetUI != null && !targetUI.isPackUI)
            {
                // 检查是否是同一个快捷栏格子
                if (transform.GetSiblingIndex() == mainUI.targeItemUI.transform.GetSiblingIndex())
                {
                    Debug.Log("拖拽到同一个快捷栏格子，无效操作");
                    return false;
                }
            }
        }

        return true;
    }
    //根据索引获取当前工具
    private GameObject GetToolByIndex(int index)
    {
        switch (index)
        {
            case 0: return player.tool1;
            case 1: return player.tool2;
            case 2: return player.tool3;
            case 3: return player.tool4;
            case 4: return player.tool5;
            default: return null;
        }
    }


    public void PointEnter()
    {
        mainUI.targeItemUI = gameObject;
    }

    public void PointExit()
    {
        mainUI.targeItemUI = null;
    }

    // 播放选中音效的方法
    private void PlaySelectSound()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySelectSound();
        }
    }
}
