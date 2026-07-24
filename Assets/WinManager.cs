using UnityEngine;


public class WinManager : MonoBehaviour
{
    public static WinManager Instance;


    public GameObject winPanel;



    private void Awake()
    {
        Instance = this;


        if (winPanel != null)
            winPanel.SetActive(false);
    }



    public void Victory()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
    }
}