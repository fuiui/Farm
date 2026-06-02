using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class toolUI : MonoBehaviour
{
    public Player player;
    public Transform pack;
    public Transform Container;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (player.tool1 != null)
        {
            SetToolUI(0, player.tool1);
        }
        else
        {
            ClearToolUI(0);
        }

        if (player.tool2 != null)
        {
            SetToolUI(1, player.tool2);
        }
        else
        {
            ClearToolUI(1);
        }

        if (player.tool3 != null)
        {
            SetToolUI(2, player.tool3);
        }
        else
        {
            ClearToolUI(2);
        }

        if (player.tool4 != null)
        {
            SetToolUI(3, player.tool4);
        }
        else
        {
            ClearToolUI(3);
        }

        if (player.tool5 != null)
        {
            SetToolUI(4, player.tool5);
        }
        else
        {
            ClearToolUI(4);
        }
    }

    public void SetToolUI(int index, GameObject tool)
    {
        ItemBase t = tool.GetComponent<ItemBase>();

        if (t == null || !t.IsUsable())
        {
            ClearToolUI(index);
            return;
        }

        Transform tUI = Container.GetChild(index);
        tUI.GetChild(0).gameObject.SetActive(true);
        tUI.GetChild(1).gameObject.SetActive(true);
        tUI.GetChild(2).gameObject.SetActive(true);
        tUI.GetChild(0).GetComponent<Image>().sprite = t.icon;
        tUI.GetChild(1).GetComponent<TextMeshProUGUI>().text = t.itemName;
 
        tUI.GetChild(2).GetComponent<TextMeshProUGUI>().text = t.GetDisplayNumber().ToString();

        tUI.GetComponent<itemUI>().item = tool;

    }

    public void ClearToolUI(int index)
    {
        Transform tUI = Container.GetChild(index);
        tUI.GetChild(0).gameObject.SetActive(false);
        tUI.GetChild(1).gameObject.SetActive(false);
        tUI.GetChild(2).gameObject.SetActive(false);
    }
}
