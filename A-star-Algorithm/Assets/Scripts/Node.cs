using TMPro;
using UnityEngine;

public class Node : MonoBehaviour
{
    [Header("Node Settings")]
    public bool isWalkable = true;
    public bool startEndNode = false;

    public int gridX;
    public int gridY;

    [Header("Pathfinding Costs")]
    public int gCost;
    public int hCost;

    public int fCost => gCost + hCost;

    public Node parent;

    [Header("Visual Settings")]
    public SpriteRenderer spriteRenderer;
    public Color normalColor = Color.white;
    public Color openColor = Color.blue;
    public Color closedColor = Color.red;
    public Color pathColor = Color.green;
    public Color obstacleColor = Color.black;
    public Color startColor = Color.yellow;
    public Color targetColor = Color.magenta;

    [Header("Text objects")]
    public TextMeshPro gCostText;
    public TextMeshPro hCostText;
    public TextMeshPro fCostText;

    public void SetColor(Color color)
    {
        spriteRenderer.color = color;
    }

    public void UpdateCosts()
    {
        gCostText.text = gCost.ToString("D2");
        hCostText.text = hCost.ToString("D2");
        fCostText.text = fCost.ToString("D2");
    }

    public void SetWalkable(bool _walkable)
    {
        isWalkable = _walkable;

        if (!isWalkable)
        {
            SetColor(obstacleColor);
        }
        else
        {
            SetColor(normalColor);
        }
    }

    public void SetNodeStartEnd()
    {
        startEndNode = true;
    }

    public void DeleteStartEndNode()
    {
        startEndNode = false;
    }
}
