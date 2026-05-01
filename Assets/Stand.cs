using UnityEngine;
using UnityEngine.UI;

public class Stand : MonoBehaviour
{
    public string standName;
    public Path taxiPath;
    public bool isOccupied = false;

    public Button standButton;

    public Path pushbackPath;
    public Path taxiOutPath;

    
    public void OnStandSelected()
    {
        GameManager.Instance.SelectStand(this);
    }

    void Update()
    {
        if (standButton != null)
        {
            standButton.interactable = !isOccupied;
        }
    }
}