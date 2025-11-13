using UnityEngine;

public class UpgradeCanvas : MonoBehaviour
{
    public Canvas upgradeCanvas;

    public void ShowCanvas()
    {
        upgradeCanvas.gameObject.SetActive(true);
    }
    
    public void HideCanvas()
    {
        upgradeCanvas.gameObject.SetActive(false);
    }
}