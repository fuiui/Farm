using UnityEngine;

public class PlantBase : MonoBehaviour
{
    public GameObject fruit;
    public int stage;//生长阶段
    public Sprite stage2;
    public Sprite stage3;
    public Sprite stage4;
    public int FruitNumber;
    public Player player;
    public float timer = 1;
    public float timekey = 0;
    //public int grow_timekey = 0;//当前生长的秒数
    //public int grow_timer = 10;//需要生长的总秒数

    private void Update()
    {
        timekey += Time.deltaTime;
        if (timekey >= timer)
        {
            timekey = 0;
            ChangeStage();
        }
    }

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }
    public void GetFruit() 
    { 
    
        // 使用现有的 GetItemToPack 方法来确保正确合并和数量更新
        mainUI mainUI = GameObject.Find("mainUI").GetComponent<mainUI>();
        if (mainUI != null)
        {
            // 创建临时果实实例
            GameObject tempFruit = Instantiate(fruit);
            ItemBase tempItemBase = tempFruit.GetComponent<ItemBase>();

            if (tempItemBase != null)
            {
                // 设置正确的数量并重置运行时状态
                tempItemBase.number = FruitNumber;
                tempItemBase.ResetRuntimeState();

                // 使用现有的合并逻辑
                mainUI.GetItemToPack(tempFruit);

                Debug.Log($"收获果实: {tempItemBase.itemName}, 数量: {FruitNumber}");
            }
            else
            {
                Destroy(tempFruit);
            }
        }
        else
        {
            Debug.LogError("找不到 mainUI 组件");
        }

        // 销毁植物
        GameObject.Destroy(gameObject);
    }

    public void ChangeStage()
    {
        switch (stage)
        {
            case 1:
                stage = 2;
                GetComponent<SpriteRenderer>().sprite = stage2;

                break;
            case 2:
                stage = 3;
                GetComponent<SpriteRenderer>().sprite = stage3;

                break;
            case 3:
                stage = 4;
                GetComponent<SpriteRenderer>().sprite = stage4;

                break;
            case 4:


                break;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && stage == 4)
        {
            player.Get_UI.SetActive(true);
            player.Get_UI.transform.position = transform.position + new Vector3(0, -0.1f, 0);
            player.Get_UI.GetComponent<GetUI>().plant = gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && stage == 4)
        {
            player.Get_UI.SetActive(false);
        }
    }
}
