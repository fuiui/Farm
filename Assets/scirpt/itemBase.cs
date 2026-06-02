using UnityEngine;

public class ItemBase : MonoBehaviour
{
    public string itemName;
    public int number = 1; // 预制体默认数量
    public Sprite icon;
    [System.NonSerialized] public Player player; //防止保存到预制体

    //所有物品都使用运行时数量
    private int runtimeNumber = -1; // -1 表示未初始化
    public int RuntimeNumber
    {
        get
        {
            if (runtimeNumber == -1)
                runtimeNumber = number;
            return runtimeNumber;
        }
        set { runtimeNumber = value; }
    }

    public void ResetRuntimeState()
    {
        runtimeNumber = number;
    }

    public virtual int GetDisplayNumber()
    {
        return RuntimeNumber;
    }

    public virtual bool TryUseItem()
    {
        if (RuntimeNumber > 0)
        {
            RuntimeNumber--;
            Debug.Log($"使用物品: {itemName}, 剩余数量: {RuntimeNumber}");
            return true;
        }
        return false;
    }

    public virtual void UseItem()
    {
        // 基类实现为空，由子类重写
    }

    public void MergeWith(ItemBase otherItem)
    {
        if (otherItem != null && otherItem.itemName == this.itemName)
        {
            this.RuntimeNumber += otherItem.RuntimeNumber;
            Debug.Log($"合并物品: {itemName}, 合并后数量: {RuntimeNumber}");
        }
    }

    public bool IsUsable()
    {
        return RuntimeNumber > 0;
    }

    public void AddQuantity(int amount)
    {
        this.number += amount;
        this.RuntimeNumber += amount;
        Debug.Log($"增加物品数量: {itemName}, 增加: {amount}, 新数量: {RuntimeNumber}");
    }

    //安全减少数量的方法
    public bool RemoveQuantity(int amount)
    {
        if (RuntimeNumber >= amount)
        {
            this.number -= amount;
            this.RuntimeNumber -= amount;
            Debug.Log($"减少物品数量: {itemName}, 减少: {amount}, 新数量: {RuntimeNumber}");
            return true;
        }
        return false;
    }


    void Start()
    {
        // 确保运行时数量正确初始化
        if (runtimeNumber == -1)
        {
            runtimeNumber = number;
        }
        Debug.Log($"物品: {itemName}, 预制体数量: {number}, 运行时数量: {RuntimeNumber}, 实例ID: {GetInstanceID()}");
    }
}