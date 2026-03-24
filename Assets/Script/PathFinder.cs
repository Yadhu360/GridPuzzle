using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    public float cellSize = 1.5f;

    public void CheckConnection()
    {
        Module start = FindStart();

        if (start == null)
        {
            Debug.Log("No Start found");
            return;
        }

        bool result = CheckPath(start);

        if (result)
        {
            Debug.Log("PATH COMPLETE!");
            LevelCompleteUI ui = FindObjectOfType<LevelCompleteUI>();
            if (ui != null)
            {
                ui.Show();
            }
        }
        else
        {
            Debug.Log("Not Connected");
        }
    }

    Module FindStart()
    {
        GameObject obj = GameObject.FindGameObjectWithTag("Start");

        if (obj != null)
            return obj.GetComponent<Module>();

        return null;
    }

    bool CheckPath(Module start)
    {
        Queue<Module> queue = new Queue<Module>();
        HashSet<Module> visited = new HashSet<Module>();

        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            Module current = queue.Dequeue();

            if (!visited.Contains(current))
                visited.Add(current);

            if (current.CompareTag("End"))
            {
                //  GLOW CONNECTED PATH
                foreach (Module m in visited)
                {
                    m.SetGlow(true);
                }

                return true;
            }

            foreach (Direction dir in current.connections)
            {
                Module neighbor = GetNeighbor(current, dir);

                if (neighbor != null && !visited.Contains(neighbor))
                {
                    if (IsConnected(current, neighbor, dir))
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        Module[] all = FindObjectsOfType<Module>();
        foreach (Module m in all)
        {
            m.SetGlow(false);
        }

        return false;
    }

    Module GetNeighbor(Module module, Direction dir)
    {
        Vector2 pos = module.transform.position;

        switch (dir)
        {
            case Direction.Up: pos += Vector2.up * cellSize; break;
            case Direction.Down: pos += Vector2.down * cellSize; break;
            case Direction.Left: pos += Vector2.left * cellSize; break;
            case Direction.Right: pos += Vector2.right * cellSize; break;
        }

        Collider2D hit = Physics2D.OverlapPoint(pos);

        if (hit != null)
        {
            return hit.GetComponent<Module>();
        }

        return null;
    }

    bool IsConnected(Module a, Module b, Direction dir)
    {
        Direction opposite = GetOpposite(dir);

        return a.connections.Contains(dir) &&
               b.connections.Contains(opposite);
    }

    Direction GetOpposite(Direction dir)
    {
        switch (dir)
        {
            case Direction.Up: return Direction.Down;
            case Direction.Down: return Direction.Up;
            case Direction.Left: return Direction.Right;
            case Direction.Right: return Direction.Left;
        }

        return Direction.Up;
    }
}