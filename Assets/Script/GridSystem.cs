using UnityEngine;

[System.Serializable]
public struct GridPosition
{
    public int x;
    public int y;
}

[System.Serializable]
public class LevelData
{
    public GridPosition[] blockedCells;
}

public class GridSystem : MonoBehaviour
{
    public int width = 5;
    public int height = 5;
    public float cellSize = 1.5f;

    public GameObject cellPrefab;

    public LevelData[] levels; //  multiple levels
    public int currentLevel = 0;

    private GridPosition[] blockedCells;

    public Cell[,] grid;

    void Start()
    {
        LoadLevel(currentLevel);
    }

 
    public void LoadLevel(int levelIndex)
    {
        // clear old grid visuals
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        CreateGrid();

        // assign level data
        if (levelIndex < levels.Length)
        {
            blockedCells = levels[levelIndex].blockedCells;
        }

        ApplyManualBlocks();
        SpawnVisuals();
    }

    void CreateGrid()
    {
        grid = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 pos = new Vector2(
                    (x - width / 2f) * cellSize,
                    (y - height / 2f) * cellSize
                );

                grid[x, y] = new Cell(pos);
            }
        }
    }

  
    void ApplyManualBlocks()
    {
        if (blockedCells == null) return;

        foreach (var pos in blockedCells)
        {
            if (pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height)
            {
                grid[pos.x, pos.y].isBlocked = true;
            }
        }
    }

    void SpawnVisuals()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject obj = Instantiate(cellPrefab, grid[x, y].position, Quaternion.identity);
                obj.transform.parent = this.transform;

                if (grid[x, y].isBlocked)
                {
                    obj.GetComponent<SpriteRenderer>().color = Color.red;
                }
            }
        }
    }

   
    public bool CanPlace(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        if (grid[x, y].isBlocked)
            return false;

        if (grid[x, y].isOccupied)
            return false;

        //  block Start/End tiles
        Vector2 pos = grid[x, y].position;
        Collider2D hit = Physics2D.OverlapPoint(pos);

        if (hit != null)
        {
            Module m = hit.GetComponent<Module>();

            if (m != null && (m.isStart || m.isEnd))
                return false;
        }

        return true;
    }

    public void PlaceObject(int x, int y)
    {
        grid[x, y].isOccupied = true;
    }

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel >= levels.Length)
            currentLevel = 0;

        LoadLevel(currentLevel);
    }
}

[System.Serializable]
public class Cell
{
    public Vector2 position;
    public bool isBlocked = false;
    public bool isOccupied = false;

    public Cell(Vector2 pos)
    {
        position = pos;
    }
}