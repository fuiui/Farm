using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    private Animator ani;
    public playerState state = playerState.idle;
    public angle playerangle = angle.front;

    public GameObject tool1;
    public GameObject tool2;
    public GameObject tool3;
    public GameObject tool4;
    public GameObject tool5;
    public int selectTool;//当前选中的物品序号
    public Transform itemList_transform;//仓库
    public Transform tool_transform;//工具
    public toolUI toolui;
    public GameObject selectObject;//当前选中的物体
    public GameObject Get_UI;//收获提示框
    public int Money = 100;//玩家的金币

    
    public enum playerState
    {
        idle,
        walk,
        farm,
    }

    public enum angle
    {
        front,
        back,
        side,
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ani = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //1.获取玩家输入
        float hmove = Input.GetAxis("Horizontal");//水平输入
        float vmove = Input.GetAxis("Vertical");//垂直输入

        //2.输入转化成向量
        Vector2 move = new Vector2(hmove, vmove).normalized * speed;


        //3.向量转化成力
        transform.Translate(move * Time.fixedDeltaTime);


        //4.判断朝向
        if (hmove != 0)//玩家侧边
        {
            if (playerangle != angle.side)
            {
                playerangle = angle.side;
                ani.SetTrigger("side");
            }
            if (hmove > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }

            if (hmove < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        else//玩家垂直
        {
            if (vmove > 0)
            {
                if (playerangle != angle.back)
                {
                    playerangle = angle.back;
                    ani.SetTrigger("back");
                }
            }
            if (vmove < 0)
            {
                if (playerangle != angle.front)
                {
                    playerangle = angle.front;
                    ani.SetTrigger("front");
                }
            }
        }

        //5.判断闲置还是移动
        if (move == new Vector2(0, 0))
        {
            if (state != playerState.idle)
            {
                ani.SetBool("iswalk", false);
                state = playerState.idle;
            }
        }
        else
        {
            if (state == playerState.idle)
            {
                ani.SetBool("iswalk", true);
                state = playerState.walk;
            }
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            selectObject = null;
            switch (selectTool)
            {
                case 1:
                    if (tool1 != null)
                    {
                        selectObject = tool1;
                    }
                    break;
                case 2:
                    if (tool2 != null)
                    {
                        selectObject = tool2;
                    }
                    break;
                case 3:
                    if (tool3 != null)
                    {
                        selectObject = tool3;
                    }
                    break;
                case 4:
                    if (tool4 != null)
                    {
                        selectObject = tool4;
                    }
                    break;
                case 5:
                    if (tool5 != null)
                    {
                        selectObject = tool5
                            ;
                    }
                    break;

            }
            if (selectObject != null)
            {
                ItemBase item = selectObject.GetComponent<ItemBase>();
                if (item != null)
                {
                    // 只在运行时设置 player 引用，不保存到预制体
                    item.player = this;

                    item.UseItem();
                }
            }
        }

    }

    

    private void CleanSceneToolInstances()
    {
        Debug.Log("=== 清理场景工具实例 ===");

        if (tool_transform == null) return;

        // 收集当前有效的工具引用
        HashSet<GameObject> validTools = new HashSet<GameObject>();
        if (tool1 != null) validTools.Add(tool1);
        if (tool2 != null) validTools.Add(tool2);
        if (tool3 != null) validTools.Add(tool3);
        if (tool4 != null) validTools.Add(tool4);
        if (tool5 != null) validTools.Add(tool5);

        // 清理 tool_transform 下所有不在有效引用中的实例
        List<GameObject> childrenToDestroy = new List<GameObject>();
        foreach (Transform child in tool_transform)
        {
            if (!validTools.Contains(child.gameObject))
            {
                childrenToDestroy.Add(child.gameObject);
                Debug.LogWarning($"清理残留工具实例: {child.name} (实例ID: {child.GetInstanceID()})");
            }
        }

        // 在循环外销毁，避免修改集合时的错误
        foreach (GameObject child in childrenToDestroy)
        {
            if (child != null)
            {
                DestroyImmediate(child);
            }
        }
    }

    // 重置工具运行时状态
    private void ResetToolsRuntimeState()
    {
        Debug.Log("=== 重置工具运行时状态 ===");

        GameObject[] tools = { tool1, tool2, tool3, tool4, tool5 };
        for (int i = 0; i < tools.Length; i++)
        {
            if (tools[i] != null)
            {
                ItemBase itemBase = tools[i].GetComponent<ItemBase>();
                if (itemBase != null)
                {
                    // 强制重置为预制体数量
                    itemBase.ResetRuntimeState();
                    Debug.Log($"重置工具{i + 1}: {itemBase.itemName}, 预制体数量: {itemBase.number}, 重置后: {itemBase.RuntimeNumber}");
                }
            }
        }
    }


 

}
