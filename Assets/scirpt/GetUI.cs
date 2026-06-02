using UnityEngine;

public class GetUI : MonoBehaviour
{
    public GameObject plant;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            get_plant();   
        }
    }

    public void click_this()
    {
        get_plant();
    }
    public void get_plant()
    {
        if (SoundManager.instance != null)        // 播放收获音效

        {
            SoundManager.instance.PlayHarvestSound();
        }

        plant.GetComponent<PlantBase>().GetFruit();
        gameObject.SetActive(false);
    }
}
