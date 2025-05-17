using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Rift.DataStructures;
using Vector3 = System.Numerics.Vector3;
using Rift.Config;
using System.Reflection.Metadata;

public class TerrainGenerator
{

    private static TerrainGenerator _instance;

    public static TerrainGenerator Singleton
    {
        get
        {
            if (_instance == null)
            {
                TerrainGenerator.Initialize();
            }
            return _instance;
        }
    }

    public static void Initialize()
    {
        if (_instance != null)
        {
            throw new InvalidOperationException("TerrainGenerator Is already Initialized");
        }
        _instance = new TerrainGenerator();
    }

    private Random random = new Random();

    public bool[,] ReserveCells(int rows, int cols, Rift.Enums.Areas area)
    {
        bool[,] used = new bool[rows, cols];

        if (area == Rift.Enums.Areas.Fire || area == Rift.Enums.Areas.Water)
        {
            // Reserve the first two rows for the spawn area
            for (int x = 0; x < rows; x++)
                for (int y = 0; y < cols; y++)

                    if (x < 3 || (x > 13 && x < 17 && y > 10 && y < 15))
                    {
                        used[x, y] = true;
                    }
        }
        else if (area == Rift.Enums.Areas.Middle)
        {
            // Reserve the first two rows for the spawn area
            for (int x = 13; x < 17 && x < rows; x++)
                for (int y = 2; y < 6 && y < cols; y++)
                    used[x, y] = true;
        }

        return used;
    }

    public Vector3[] GenerateTerrain(Cell[,] grid, Dictionary<(int, int), List<(int, int)>> multiCellMap, Rift.Enums.Areas area, float fillFactor = GameConfig.Area.TerrainFillFactor, int maxtreeCount = 20, int maxBranchLength = 15)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        List<Vector3> terrain = new List<Vector3>();

        // Reserve the first two rows for the spawn area
        bool[,] used = ReserveCells(rows, cols, area);

        if (area == Rift.Enums.Areas.Middle)
        {
            fillFactor = fillFactor / 4; // Middle area has less fill factor
        }

        int totalCells = rows * cols;
        int maxTerrainCells = (int)(totalCells * fillFactor);
        int terrainPlaced = 0;

        for (int t = 0; t < maxtreeCount && terrainPlaced < maxTerrainCells; t++)
        {
            Logger.Aimen("Terrain").Information($"Generating tree {t + 1} of {maxtreeCount}");
            Point root = GetRandomFreeCell(grid, used);
            if (root == Point.Zero) continue;

            int branchLength = random.Next(5, maxBranchLength);
            Point current = root;
            Point? previous = null;

            for (int i = 0; i < branchLength && terrainPlaced < maxTerrainCells; i++)
            {

                if (!InBounds(current, rows, cols) || used[current.X, current.Y] || grid[current.X, current.Y].isOccupied)
                    break;

                // Place terrain
                used[current.X, current.Y] = true;
                grid[current.X, current.Y].isOccupied = true;
                multiCellMap[(current.X, current.Y)] = new List<(int, int)> { (current.X, current.Y) };

                Cell newCell = grid[current.X, current.Y];
                terrain.Add(new Vector3(newCell.x_pos, 0, newCell.y_pos));
                terrainPlaced++;

                // Occasionally create a small side blob (2 wide max)
                if (i > 1 && random.NextDouble() < 0.2)
                {
                    Point side = GetPerpendicular(current, previous);
                    if (side != Point.Zero && InBounds(side, rows, cols) && !used[side.X, side.Y] && !grid[side.X, side.Y].isOccupied)
                    {
                        used[side.X, side.Y] = true;
                        grid[side.X, side.Y].isOccupied = true;
                        multiCellMap[(current.X, current.Y)] = new List<(int, int)> { (current.X, current.Y) };
                        newCell = grid[current.X, current.Y];
                        terrain.Add(new Vector3(newCell.x_pos, 0, newCell.y_pos));
                        terrainPlaced++;
                    }
                }

                // Continue to a random direction (prefer forward-ish)
                List<Point> dirs = ShuffleDirections();
                foreach (Point dir in dirs)
                {
                    Point next = new Point(current.X + dir.X, current.Y + dir.Y);
                    if (InBounds(next, rows, cols) && !used[next.X, next.Y] && !grid[next.X, next.Y].isOccupied)
                    {
                        previous = current;
                        current = next;
                        break;
                    }
                }
            }
        }


        return terrain.ToArray();
    }

    public Vector3[] GenerateRandomTerrain(Cell[,] grid, Dictionary<(int, int), List<(int, int)>> multiCellMap, Rift.Enums.Areas area, int numberOfCells = 10)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        List<Vector3> terrain = new List<Vector3>();

        // Reserve the first two rows for the spawn area
        bool[,] used = ReserveCells(rows, cols, area);

        for (int t = 0; t < numberOfCells; t++)
        {
            Point root = GetRandomFreeCell(grid, used, false);
            if (root == Point.Zero) continue;

            // Place terrain
            used[root.X, root.Y] = true;
            grid[root.X, root.Y].isOccupied = true;
            multiCellMap[(root.X, root.Y)] = new List<(int, int)> { (root.X, root.Y) };

            Cell newCell = grid[root.X, root.Y];
            terrain.Add(new Vector3(newCell.x_pos, 0, newCell.y_pos));
        }

        return terrain.ToArray();
    }

    private Point GetRandomFreeCell(Cell[,] grid, bool[,] used, bool withSpace = true)
    {
        List<Point> free = new List<Point>();
        for (int x = 0; x < grid.GetLength(0); x++)
            for (int y = 0; y < grid.GetLength(1); y++)
                if (!grid[x, y].isOccupied && !used[x, y])
                {

                    if (withSpace)
                    {
                        // Check if the cell has space around it
                        if (x > 0 && grid[x - 1, y].isOccupied) continue;
                        if (x < grid.GetLength(0) - 1 && grid[x + 1, y].isOccupied) continue;
                        if (y > 0 && grid[x, y - 1].isOccupied) continue;
                        if (y < grid.GetLength(1) - 1 && grid[x, y + 1].isOccupied) continue;
                    }

                    free.Add(new Point(x, y));
                }

        if (free.Count == 0) return Point.Zero;
        return free[random.Next(free.Count)];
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
        for (int i = directions.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (directions[i], directions[j]) = (directions[j], directions[i]);
        }
        return directions;
    }

    private bool InBounds(Point p, int width, int height)
    {
        return p.X >= 0 && p.X < width && p.Y >= 0 && p.Y < height;
    }

    private Point GetPerpendicular(Point current, Point? previous)
    {
        if (previous == null) return Point.Zero;

        int dx = current.X - previous.Value.X;
        int dy = current.Y - previous.Value.Y;

        if (dx == 0 && dy == 0) return Point.Zero;

        // Return one of the perpendicular directions
        if (dx != 0)
            return new Point(0, random.Next(2) == 0 ? 1 : -1);
        else
            return new Point(random.Next(2) == 0 ? 1 : -1, 0);
    }
}
