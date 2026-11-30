
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitPlacement : MonoBehaviour
{
    public UnitSpawner unitSpawner;
    public Camera mainCamera;

    [Header("Player Placement Bounds")]
    public float minX = -5.5f;
    public float maxX = 5.5f;
    public float minY = -8.5f;
    public float maxY = -0.5f;

    [Header("Arena Placement Bounds")]
    public float arenaMinX = -5.5f;
    public float arenaMaxX = 5.5f;
    public float arenaMinY = -8.5f;
    public float arenaMaxY = 8.5f;

    private void Update()
    {
        if (Mouse.current == null || mainCamera == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
                new Vector3(mousePosition.x, mousePosition.y, 0f)
            );

            worldPosition.z = 0f;

            if (unitSpawner == null || !unitSpawner.HasSelectedUnit())
                return;

            // Закляття дозволено використовувати на всій арені.
            if (unitSpawner.IsSelectedSpell())
            {
                if (IsInsideArena(worldPosition))
                {
                    unitSpawner.PlaceSelectedUnit(worldPosition);
                }
                else
                {
                    Debug.Log("Закляття поза межами арени!");
                }

                return;
            }

            // Звичайні юніти — лише на половині гравця.
            if (IsInsidePlayerArea(worldPosition))
            {
                unitSpawner.PlaceSelectedUnit(worldPosition);
            }
            else
            {
                Debug.Log("Не можна викликати військо в цій зоні!");
            }
        }
    }

    private bool IsInsidePlayerArea(Vector3 position)
    {
        return position.x >= minX &&
               position.x <= maxX &&
               position.y >= minY &&
               position.y <= maxY;
    }

    private bool IsInsideArena(Vector3 position)
    {
        return position.x >= arenaMinX &&
               position.x <= arenaMaxX &&
               position.y >= arenaMinY &&
               position.y <= arenaMaxY;
    }
}
