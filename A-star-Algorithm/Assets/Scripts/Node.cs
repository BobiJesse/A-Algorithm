using TMPro;
using UnityEngine;

public class Node : MonoBehaviour
{
    public TextMeshProUGUI gCostText;
    public TextMeshProUGUI hCostText;
    public TextMeshProUGUI fCostText;

    public int gCost;
    public int hCost;

    public int gridX;
    public int gridY;

    public int fCost => gCost + hCost;

    public void UpdateCosts()
    {
        gCostText.text = gCost.ToString();
        hCostText.text = hCost.ToString();
        fCostText.text = fCost.ToString();
    }
}
