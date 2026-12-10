using UnityEngine;
using UnityEngine.InputSystem;

public class NodeInteraction : MonoBehaviour
{
    private Node node;
    private Camera mainCamera;

    private bool holdingDown = false;
    private bool hasBeenPainted = false;

    private void Awake()
    {
        node = GetComponent<Node>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            holdingDown = true;
        }
        else
        {
            holdingDown = false;
            hasBeenPainted = false;
        }

        if (holdingDown && !hasBeenPainted)
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(
                Mouse.current.position.ReadValue()
            );

            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                node.SetWalkable(!node.isWalkable);
                hasBeenPainted = true;
            }
        }
    }
}