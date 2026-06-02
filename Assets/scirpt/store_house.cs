using UnityEngine;

public class store_house : MonoBehaviour
{
    public GameObject storeUI;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            storeUI.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            storeUI.SetActive(false);
        }
    }
}


