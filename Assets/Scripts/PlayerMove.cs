using UnityEngine;
using UnityEngine.InputSystem; // Unity 6 new Input System

public class GridMover2D : MonoBehaviour
{
    public float gridSize = 1f;           // Size of each grid step
    public float sprintMultiplier = 3f;   // How many steps to move when sprinting
    public int gridLimit = 4;             // Grid boundary (-4 to +4 in X and Y)

    public GameObject deathPrefab;        // Prefab for death object
    public int numberOfDeaths = 3;        // How many death objects to spawn

    private InputAction moveAction;   // WASD / Arrow keys
    private InputAction sprintAction; // Shift key for sprinting
    private bool isSprinting = false; // True while Shift is held

    private void Start()
    {
        // Spawn random death objects inside the grid
        for (int i = 0; i < numberOfDeaths; i++)
        {
            SpawnDeathObject();
        }
    }

    private void OnEnable()
    {
        // Movement action (WASD / Arrow keys)
        moveAction = new InputAction(type: InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.performed += ctx => Move(ctx.ReadValue<Vector2>());
        moveAction.Enable();

        // Sprint action (Shift key)
        sprintAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/shift");
        sprintAction.performed += ctx => isSprinting = true;  // Sprint ON
        sprintAction.canceled += ctx => isSprinting = false; // Sprint OFF
        sprintAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        sprintAction.Disable();
    }

    private void Move(Vector2 input)
    {
        // Step size (1 for normal, sprintMultiplier for sprint)
        float steps = isSprinting ? sprintMultiplier : 1f;

        // Movement in XY plane for 2D
        Vector3 move = new Vector3(input.x, input.y, 0) * gridSize * steps;

        // Proposed new position
        Vector3 newPosition = transform.position + move;

        // Clamp inside grid (-gridLimit to +gridLimit)
        newPosition.x = Mathf.Clamp(newPosition.x, -gridLimit, gridLimit);
        newPosition.y = Mathf.Clamp(newPosition.y, -gridLimit, gridLimit);

        // Apply movement
        transform.position = newPosition;

        Debug.Log("Moved to: " + transform.position + " | Sprinting: " + isSprinting);
    }

    private void SpawnDeathObject()
    {
        // Pick a random grid position
        int randomX = Random.Range(-gridLimit, gridLimit + 1);
        int randomY = Random.Range(-gridLimit, gridLimit + 1);

        // Create position aligned to grid
        Vector3 spawnPos = new Vector3(randomX * gridSize, randomY * gridSize, 0);

        // Don’t spawn on player start position
        if (spawnPos == Vector3.zero)
        {
            spawnPos += new Vector3(gridSize, 0, 0);
        }

        // Instantiate prefab
        Instantiate(deathPrefab, spawnPos, Quaternion.identity);
    }

    private void OnDrawGizmos()
    {
        // Draw grid boundary in Scene view
        Gizmos.color = Color.yellow;
        float size = gridLimit * 2;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(size, size, 0.1f));
    }
}
