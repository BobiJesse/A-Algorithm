using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class Pathfinding : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;

    [Header("Path Settings")]
    public Vector2Int startPosition;
    public Vector2Int targetPosition;
    public float pathfindingSpeed = 0.1f;

    private List<Node> openList;
    private HashSet<Node> closedList;
    private bool isSearching;


    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isSearching)
        {
            Node startNode = gridManager.GetNode(startPosition.x, startPosition.y);

            Node targetNode = gridManager.GetNode(targetPosition.x, targetPosition.y);

            StartCoroutine(FindPath(startNode, targetNode));
        }
    }

    public IEnumerator FindPath(Node startNode, Node targetNode)
    {
        isSearching = true;

        openList = new List<Node>();
        closedList = new HashSet<Node>();

        //Setting up starting node
        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        startNode.UpdateCosts();

        startNode.SetColor(Color.yellow);
        targetNode.SetColor(Color.magenta);

        openList.Add(startNode);

        //Continue while there are nodes to evaluate
        while (openList.Count > 0)
        {
            //Wait a while to have a visual pathfinding
            yield return new WaitForSeconds(pathfindingSpeed);

            // Find node with lowest F Cost
            Node currentNode = openList[0];

            foreach (Node node in openList)
            {
                if (node.fCost < currentNode.fCost || (node.fCost == currentNode.fCost && node.hCost < currentNode.hCost))
                {
                    currentNode = node;
                }
            }

            // Move current node to Closed List and change its color
            openList.Remove(currentNode);
            closedList.Add(currentNode);
            currentNode.SetColor(currentNode.closedColor);

            // Check if destination was reached
            if (currentNode == targetNode)
            {
                List<Node> path = RetracePath(startNode, targetNode);

                isSearching = false;
                yield break;
            }

            // Check neighbouring nodes
            foreach (Node neighbor in gridManager.GetNeighbours(currentNode))
            {
                // Skip blocked or already evaluated nodes
                if (!neighbor.isWalkable || closedList.Contains(neighbor))
                {
                    continue;
                }

                // Calculate new G Cost
                int newMovementCost = currentNode.gCost + GetDistance(currentNode, neighbor);

                // Check if this is a better route
                if (newMovementCost < neighbor.gCost || !openList.Contains(neighbor))
                {
                    neighbor.gCost = newMovementCost;
                    neighbor.hCost = GetDistance(neighbor, targetNode);

                    neighbor.parent = currentNode;

                    neighbor.UpdateCosts();

                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                        neighbor.SetColor(neighbor.openColor);
                    }
                }
            }
        }

        isSearching = false;
        Debug.Log("No path found!");
    }

    private int GetDistance(Node nodeA, Node nodeB)
    {
        int distanceX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distanceY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        int diagonal = Mathf.Min(distanceX, distanceY);
        int straight = Mathf.Max(distanceX, distanceY) - diagonal;

        return diagonal * 14 + straight * 10;
    }

    private List<Node> RetracePath(Node startNode, Node targetNode)
    {
        List<Node> path = new List<Node>();

        Node currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode.SetColor(currentNode.pathColor);
            currentNode = currentNode.parent;
        }

        path.Add(startNode);

        path.Reverse();

        return path;
    }
}
