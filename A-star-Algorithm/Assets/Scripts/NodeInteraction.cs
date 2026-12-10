using UnityEngine;
using UnityEngine.InputSystem;

public class NodeInteraction : MonoBehaviour
{
    private Node node;
    private Camera mainCamera;
    private Pathfinding pathfinding;

    private bool holdingDown = false;
    private bool hasBeenPainted = false;

    private void Awake()
    {
        node = GetComponent<Node>();
        mainCamera = Camera.main;
        pathfinding = FindFirstObjectByType<Pathfinding>();
    }

    private void Update()
    {
        // Check if left mouse button is held
        if (Mouse.current.leftButton.isPressed)
        {
            holdingDown = true;
        }
        else
        {
            holdingDown = false;
            hasBeenPainted = false;
        }

        // Check if Shift is held
        bool shiftHeld = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;

        // Get mouse position and check which node was clicked
        if (holdingDown || Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                // Set start position
                if (shiftHeld && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    pathfinding.SetStartPosition(node);
                    return;
                }

                // Set target position
                if (shiftHeld && Mouse.current.rightButton.wasPressedThisFrame)
                {
                    pathfinding.SetTargetPosition(node);
                    return;
                }

                // Paint obstacles
                if (!shiftHeld && holdingDown && !hasBeenPainted)
                {
                    node.SetWalkable(!node.isWalkable);
                    hasBeenPainted = true;
                }
            }
        }
    }
}
