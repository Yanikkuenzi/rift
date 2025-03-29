using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Rift.DataStructures;
using Vector3 = System.Numerics.Vector3;

public class TerrainGenerator
{

    private static TerrainGenerator _instance;

    public static TerrainGenerator Singleton
    {
        get
        {
            if (_instance == null)
            {
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }

    public static void Initialize()
    {
        if (_instance != null)
        {
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new TerrainGenerator();
    }

    private Random random = new Random();

    public Vector3[] GenerateTerrain(Cell[,] grid, float fillFactor = 0.2f)
    {
        int width = grid.GetLength(0);
        int height = grid.GetLength(1);
        List<Vector3> terrainPositions = new List<Vector3>();

        // Estimate number of wall cells to generate
        int totalCells = width * height;
        int wallTarget = (int)(totalCells * fillFactor);

        // Simple growth-based wall generator
        Queue<Point> frontier = new Queue<Point>();
        bool[,] visited = new bool[width, height];

        // Find random starting free cell
        Point start = GetRandomFreeCell(grid);
        if (start == Point.Zero) return terrainPositions.ToArray();

        frontier.Enqueue(start);
        visited[start.X, start.Y] = true;

        int wallsCreated = 0;
        while (frontier.Count > 0 && wallsCreated < wallTarget)
        {
            Point current = frontier.Dequeue();

            // Place a wall
            grid[current.X, current.Y].isOccupied = true;
            terrainPositions.Add(new Vector3(current.X, 0, current.Y));
            wallsCreated++;

            // Try to expand in random directions
            foreach (Point dir in ShuffleDirections())
            {
                Point next = new Point(current.X + dir.X, current.Y + dir.Y);
                if (InBounds(next, width, height) && !grid[next.X, next.Y].isOccupied && !visited[next.X, next.Y])
                {
                    frontier.Enqueue(next);
                    visited[next.X, next.Y] = true;
                }
            }
        }

        return terrainPositions.ToArray();
    }

    private Point GetRandomFreeCell(Cell[,] grid)
    {
        List<Point> free = new List<Point>();
        for (int x = 0; x < grid.GetLength(0); x++)
            for (int y = 0; y < grid.GetLength(1); y++)
                if (!grid[x, y].isOccupied)
                    free.Add(new Point(x, y));

        if (free.Count == 0) return Point.Zero;
        return free[random.Next(free.Count)];
    }

    private bool InBounds(Point p, int width, int height)
    {
        return p.X >= 0 && p.X < width && p.Y >= 0 && p.Y < height;
    }

    private List<Point> ShuffleDirections()
    {
        List<Point> directions = new List<Point>
        {
            new Point(1, 0),
            new Point(-1, 0),
            new Point(0, 1),
            new Point(0, -1)
        };
        // Fisher–Yates shuffle
        for (int i = directions.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (directions[i], directions[j]) = (directions[j], directions[i]);
        }
        return directions;
    }
}
