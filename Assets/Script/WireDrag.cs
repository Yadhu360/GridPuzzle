using UnityEngine;

public class WireDrag : MonoBehaviour
{
    private Vector3 offset;
    private Vector3 startPos;

    private int currentX = -1;
    private int currentY = -1;

    private bool isDragging = false;

    public GridSystem grid;
    public WireSpawner spawner;

    public bool isStraight = false;
    public bool isFromSpawner = true;

    private bool hasSpawned = false;

    private Module module;

    void Start()
    {
        startPos = transform.position;

        module = GetComponent<Module>();
        module.UpdateConnections(isStraight);
        module.isPlaced = false; //  initially not placed
    }

    void OnMouseDown()
    {
        isDragging = true;

        offset = transform.position - GetMouseWorldPos();

        if (isFromSpawner && !hasSpawned)
        {
            if (isStraight)
                spawner.SpawnStraight();
            else
                spawner.SpawnL();

            hasSpawned = true;
        }

        // free old cell
        if (currentX != -1 && currentY != -1)
        {
            grid.grid[currentX, currentY].isOccupied = false;
        }

        module.isPlaced = false; 
    }

    void OnMouseDrag()
    {
        transform.position = GetMouseWorldPos() + offset;
    }

    void OnMouseUp()
    {
        isDragging = false;

        Vector2 pos = transform.position;

        int x = Mathf.RoundToInt(pos.x / grid.cellSize + grid.width / 2f);
        int y = Mathf.RoundToInt(pos.y / grid.cellSize + grid.height / 2f);

        if (grid.CanPlace(x, y))
        {
            Vector2 snapPos = new Vector2(
                (x - grid.width / 2f) * grid.cellSize,
                (y - grid.height / 2f) * grid.cellSize
            );

            transform.position = snapPos;

            grid.PlaceObject(x, y);

            currentX = x;
            currentY = y;

            module.isPlaced = true; //  placed
        }
        else
        {
            transform.position = startPos;
            module.isPlaced = false; // not placed
        }

        //  check connection
        PathFinder pathFinder = FindObjectOfType<PathFinder>();
        if (pathFinder != null)
        {
            pathFinder.CheckConnection();
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mouse = Input.mousePosition;
        mouse.z = 10f;
        return Camera.main.ScreenToWorldPoint(mouse);
    }

    void Update()
    {
        if (isDragging && Input.GetKeyDown(KeyCode.R))
        {
            transform.Rotate(0, 0, 90f);
            module.UpdateConnections(isStraight);
        }
    }
}