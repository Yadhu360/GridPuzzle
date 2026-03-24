using UnityEngine;

public class ConnectionChecker : MonoBehaviour
{
    public bool IsConnected(Module a, Module b, Direction dir)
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