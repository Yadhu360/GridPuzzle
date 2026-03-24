using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public class Module : MonoBehaviour
{
    public List<Direction> connections = new List<Direction>();

    public bool isStraight = false;
    public bool isStart = false;
    public bool isEnd = false;

    public bool isPlaced = false;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        Initialize();
    }

    public void Initialize()
    {
        connections.Clear();

        if (isStart)
        {
            connections.Add(Direction.Right);
            isPlaced = true;
        }
        else if (isEnd)
        {
            connections.Add(Direction.Left);
            isPlaced = true;
        }
        else
        {
            UpdateConnections(isStraight);
        }
    }

    public void UpdateConnections(bool isStraightWire)
    {
        connections.Clear();

        int rot = Mathf.RoundToInt(transform.eulerAngles.z / 90f) % 4;

        //  STRAIGHT
        if (isStraightWire)
        {
            if (rot % 2 == 0)
            {
                connections.Add(Direction.Up);
                connections.Add(Direction.Down);
            }
            else
            {
                connections.Add(Direction.Left);
                connections.Add(Direction.Right);
            }
        }
        //  L WIRE
        else
        {
            if (rot == 0)
            {
                connections.Add(Direction.Up);
                connections.Add(Direction.Right);
            }
            else if (rot == 1)
            {
                connections.Add(Direction.Left);
                connections.Add(Direction.Up);
            }
            else if (rot == 2)
            {
                connections.Add(Direction.Down);
                connections.Add(Direction.Left);
            }
            else if (rot == 3)
            {
                connections.Add(Direction.Right);
                connections.Add(Direction.Down);
            }
        }
    }

    public void SetGlow(bool state)
    {
        if (sr == null) return;

        if (isStart || isEnd)
            return;

        if (state)
            sr.color = new Color(1f, 0.9f, 0.3f);
        else
            sr.color = Color.white;
    }
}