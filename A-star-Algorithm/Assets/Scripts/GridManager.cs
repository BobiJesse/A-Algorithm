
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 25;
    public int gridHeight = 25;
    public float nodeSize = 1f;

    [Header("References")]
    public GameObject nodePrefab;

    private Node[,] grid;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        grid = new Node[gridWidth, gridHeight];

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                //Calculate node position
                Vector3 worldPosition = new Vector3(x * nodeSize, y * nodeSize, 0);

                //Create node
                GameObject nodeObject = Instantiate(nodePrefab, worldPosition, Quaternion.identity, transform);

                //Get Node component
                Node node = nodeObject.GetComponent<Node>();

                //assign the position to the Node
                node.gridX = x;
                node.gridY = y;

                //Store node in grid
                grid[x, y] = node;
            }
        }
    }

    public Node GetNode(int x, int y)
    {
        if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight)
        {
            return null;
        }

        return grid[x, y];
    }


    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        // Check four directions
        int[,] directions = new int[,]
        {
        { 0, 1 },  // Up
        { 0, -1 }, // Down
        { 1, 0 },  // Right
        { -1, 0 },  // Left

        { 1, 1 },  //Up Right
        { -1, 1 }, //Up Left
        { -1, -1 },//Down Left
        { 1, -1 }, //Down Right
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int checkX = node.gridX + directions[i, 0];
            int checkY = node.gridY + directions[i, 1];

            // Check if position is inside the grid
            if (checkX >= 0 && checkX < gridWidth &&
                checkY >= 0 && checkY < gridHeight)
            {
                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    public void ResetGrid()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Node node = grid[x, y];

                //Reset Walkability
                node.SetWalkable(true);

                //Reset Pathfinding costs
                node.gCost = 00;
                node.hCost = 00;
                node.parent = null;

                node.UpdateCosts();

                node.SetColor(node.normalColor);
            }
        }
    }

    public void ClearPathFinding()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Node node = grid[x, y];

                //Reset Pathfinding costs
                node.gCost = 00;
                node.hCost = 00;
                node.parent = null;

                node.UpdateCosts();

                if (node.isWalkable)
                {
                    node.SetColor(node.normalColor);
                }
                else
                {
                    node.SetColor(node.obstacleColor);
                }
            }
        }
    }

    public void RandomizeGrid()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Node node = grid[x, y];

                int rand = Random.Range(0, 3);

                if (rand == 0)
                {
                    if (!node.startEndNode)
                    {
                        node.SetColor(node.obstacleColor);
                        node.SetWalkable(false);
                    }
                }
            }
        }
    }
}
