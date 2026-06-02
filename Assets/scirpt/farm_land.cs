using System.Collections;
using UnityEngine;

public class farm_land : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(NoTrigger());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("land"))
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator NoTrigger()
    {
        yield return new WaitForSeconds(0.3f);
        GetComponent<BoxCollider2D>().isTrigger = false;
        gameObject.tag = "land";

        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        renderer.color = new Color(1, 1, 1, 1);

    }
}
