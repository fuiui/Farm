using UnityEngine;

public class SeedBase : ItemBase
{
    public GameObject plant;

    void Start()
    {
        // 使用基类的初始化
        ResetRuntimeState();
        Debug.Log($"种子物品启动: {gameObject.name}, 预制体数量: {number}, 运行时数量: {RuntimeNumber}");
    }

    public override void UseItem()
    {
        if (player == null)
        {
            Debug.LogWarning("Player 引用为空！尝试自动查找...");
            Player foundPlayer = GameObject.FindAnyObjectByType<Player>();
            if (foundPlayer != null)
            {
                player = foundPlayer;
                Debug.Log("成功找到 Player 对象");
            }
            else
            {
                Debug.LogError("无法找到 Player 对象，种植操作取消");
                return;
            }
        }

        if (plant == null)
        {
            Debug.LogError("Plant 预制体未设置！");
            return;
        }

        // 先检查是否可用
        if (!IsUsable())
        {
            Debug.LogWarning($"种子数量为0，无法种植: {itemName}");
            return;
        }

        //1.获取种植的位置
        Vector3 pos = player.transform.position;
        //2.判断位置可否种
        Collider2D land = Physics2D.OverlapCircle(pos, 0.04f, LayerMask.GetMask("land"));
        bool plantedSuccessfully = false;

        if (land != null)
        {
            if (land.GetComponent<farm_land>())
            {
                if (land.transform.childCount == 0)
                {
                    //3.创建植物
                    GameObject p = Instantiate(plant, land.transform);
                    p.transform.localPosition = new Vector3(0, 0, 0);
                    plantedSuccessfully = true;
                }
            }
        }

        //4.处理种植成功的情况
        if (plantedSuccessfully)
        {
            // 使用基类的方法减少数量
            if (TryUseItem())
            {
                Debug.Log($"种植成功: {itemName}, 剩余数量: {RuntimeNumber}");

                //播放播种音效
                if (SoundManager.instance != null)
                {
                    SoundManager.instance.PlayFarmingSound();
                }
                else
                {
                    Debug.LogError("SoundManager.instance 为 null！");
                }

                if (RuntimeNumber <= 0)
                {
                    // 清空工具栏引用
                    if (player != null)
                    {
                        switch (player.selectTool)
                        {
                            case 1: player.tool1 = null; break;
                            case 2: player.tool2 = null; break;
                            case 3: player.tool3 = null; break;
                            case 4: player.tool4 = null; break;
                            case 5: player.tool5 = null; break;
                        }
                    }

                    // 安全销毁
                    if (gameObject != null && IsSceneInstance(gameObject))
                    {
                        Destroy(gameObject);
                        Debug.Log("物品已安全销毁");
                    }
                    else
                    {
                        Debug.LogWarning("物品是资源文件，跳过销毁操作");
                    }
                }

                // 刷新UI
                if (player != null && player.toolui != null)
                {
                    player.toolui.Refresh();
                }
            }
        }
        else
        {
            Debug.LogWarning("种植失败：没有找到合适的土地");
        }
    }

    private bool IsSceneInstance(GameObject obj)
    {
        return obj != null && obj.scene.IsValid() && obj.scene.isLoaded;
    }
}