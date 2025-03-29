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
        int branchCount = 1; // Number of branches to create
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        List<Vector3> terrainPositions = new List<Vector3>();

        // Estimate number of wall cells to generate
        int totalCells = rows * cols;
        int wallTarget = (int)(totalCells * fillFactor);

        List<Point> rootPoints = new List<Point>();

        // Get multiple root points for "trees"
        for (int i = 0; i < branchCount; i++)
        {
            Point root = GetRandomFreeCell(grid);
            if (root == Point.Zero) continue;
            rootPoints.Add(root);
        }

        bool[,] visited = new bool[rows, cols];
        int wallsCreated = 0;

        foreach (Point root in rootPoints)
        {
            wallsCreated += BranchFrom(root, grid, visited, wallTarget - wallsCreated, terrainPositions);
            if (wallsCreated >= wallTarget)
                break;
        }

        return terrainPositions.ToArray();
    }

    private int BranchFrom(Point start, Cell[,] grid, bool[,] visited, int wallLimit, List<Vector3> terrain)
    {
        Stack<Point> stack = new Stack<Point>();
        stack.Push(start);

        int width = grid.GetLength(0);
        int height = grid.GetLength(1);
        int wallsPlaced = 0;

        while (stack.Count > 0 && wallsPlaced < wallLimit)
        {
            Point current = stack.Pop();

            if (!InBounds(current, width, height) || visited[current.X, current.Y] || grid[current.X, current.Y].isOccupied)
                continue;

            Cell cell = grid[current.X, current.Y];
            visited[current.X, current.Y] = true;
            grid[current.X, current.Y].isOccupied = true;
            terrain.Add(new Vector3(cell.x_pos, 0, cell.y_pos));
            wallsPlaced++;

            foreach (Point dir in ShuffleDirections())
            {
                Point next = new Point(current.X + dir.X, current.Y + dir.Y);
                if (InBounds(next, width, height) && !visited[next.X, next.Y] && !grid[next.X, next.Y].isOccupied)
                {
                    if (random.NextDouble() < 0.9) // High chance to go deeper before branching
                        stack.Push(next);
                }
            }
        }

        return wallsPlaced;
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
