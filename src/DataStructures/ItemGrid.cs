
using System;
using DefaultEcs;
using Microsoft.VisualBasic.Logging;
using Rift.Config;
using Vector3 = System.Numerics.Vector3;

namespace Rift.DataStructures
{
    public class ItemGrid
    {
        public float WIDTH { get; private set; }
        public float HEIGHT { get; private set; }
        public float ROWS { get; private set; }
        public float COLS { get; private set; }
        public Cell[,] grid { get; private set; }
        public Enums.Areas areType { get; private set; }


        public int numItems = 0;

        public ItemGrid(Enums.Areas area)
        {

            if (area == Enums.Areas.Fire || area == Enums.Areas.Water)
            {
                WIDTH = GameConfig.Area.TeamAreaWidth;
                HEIGHT = GameConfig.Area.TeamAreaDepth;
                ROWS = GameConfig.Area.TeamGridRows;
                COLS = GameConfig.Area.TeamGridCols;
            }
            else if (area == Enums.Areas.Middle)
            {
                WIDTH = GameConfig.Area.MiddleAreaWidth;
                HEIGHT = GameConfig.Area.MiddleAreaDepth;
                ROWS = GameConfig.Area.MiddleAreaGridRows;
                COLS = GameConfig.Area.MiddleAreaGridCols;
            }

            areType = area;

            grid = new Cell[(int)ROWS, (int)COLS];
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    grid[i, j] = new Cell(i, j, WIDTH / COLS, HEIGHT / ROWS, WIDTH, HEIGHT);
                    //Logger.Aimen("Grid").Information($"Creating cell at {i}, {j} with position {grid[i, j].x_pos}, {grid[i, j].y_pos}.");
                }
            }
        }

        public Vector3[] GenerateTerrain()
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            return terrainGenerator.GenerateTerrain(grid, areType, GameConfig.Area.TerrainFillFactor);
        }

        public Vector3 GetRandomFreePosition()
        {
            Random random = new Random();
            int x = random.Next(0, (int)ROWS);
            int y = random.Next(0, (int)COLS);

            while (grid[x, y].isOccupied)
            {
                x = random.Next(0, (int)ROWS);
                y = random.Next(0, (int)COLS);
            }

            //Logger.Aimen("Grid").Information($"Found free position at {x}, {y}.");
            //Logger.Aimen("Grid").Information($"Found free position at {grid[x, y].x_pos}, {grid[x, y].y_pos}.");
            Cell cell = grid[x, y];
            return new Vector3(cell.x_pos, 0, cell.y_pos);
        }

        public Entity PickUpEntity(int x, int y)
        {
            numItems--;
            return grid[x, y].PickUpItem();
        }

        public (bool, Vector3) PlaceEntity(Entity entity, int row, int col, float width = 1, float height = 1)
        {
            //Logger.Aimen("Grid").Information($"Calling PlaceEntity with row {row} and col {col}.");
            var oldGridCopy = grid;
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    //Logger.Aimen("Grid").Information($"Placing entity at {row + i}, {col + j}.");
                    bool added = grid[row + i, col + j].PlaceItem(entity);

                    //Logger.Aimen("Grid").Information($"Added: {added}.");
                    if (!added)
                    {
                        grid = oldGridCopy;
                        return (false, new Vector3(0, 0, 0));
                    }

                }
            }

            //Logger.Aimen("Grid").Information($"Placed entity at {row}, {col}. Returning {grid[row, col].x_pos}, {grid[row, col].y_pos}.");
            numItems++;
            return (true, new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos)); // TODO, for now we assume the item is placed at the first cell, but this should be changed to the center of the entity
        }

        public Vector3 GetCoordinates(int row, int col)
        {
            return new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos);
        }

        public Vector3 PlaceEntityAtRandom(Entity entity, float width = 1, float height = 1)
        {
            Random random = new Random();
            bool found = false;
            int x = random.Next(0, (int)ROWS);
            int y = random.Next(0, (int)COLS);

            while (!found)
            {
                x = random.Next(0, (int)ROWS);
                y = random.Next(0, (int)COLS);
                found = true;

                for (int i = x; i < width; i++)
                {
                    for (int j = y; j < height; j++)
                    {
                        if (grid[i, j].isOccupied)
                        {
                            found = false;
                            break;
                        }
                    }
                }
            }


            var newEntity = PlaceEntity(entity, x, y, width, height);
            return newEntity.Item2;
        }

        public (int, int) GetNearestCell(Vector3 position)
        {
            //Logger.Aimen("Grid").Information($"Getting nearest cell to {position}.");
            int row = (int)((position.X + GameConfig.Area.TeamAreaDepth / 2) / (GameConfig.Area.TeamAreaDepth / GameConfig.Area.TeamGridRows));
            int col = (int)((-position.Z + GameConfig.Area.TeamAreaWidth / 2) / (GameConfig.Area.TeamAreaWidth / GameConfig.Area.TeamGridCols));

            if (row < 0 || row >= ROWS || col < 0 || col >= COLS)
            {
                return (-1, -1);
            }

            return (row, col);
        }
        // TODO: this should be changed to remove the entity from all cells it occupies, not just the first one. This only works for 1x1 entities
        public void RemoveEntity(int row, int col)
        {
            grid[row, col].RemoveItem();
        }
    }


    public class Cell
    {
        public float x_pos;
        public float y_pos;
        public float row;
        public float col;

        public bool isOccupied;

        public Entity? entity { get; private set; }

        public Cell(float row, float col, float cell_width, float cell_height, float AreaWidth, float areaHeight)
        {
            this.row = row;
            this.col = col;

            // Note its confusing but the x and y are inverted here, because the grid is rotated 90 degrees
            x_pos = row * cell_height - areaHeight / 2 + cell_height / 2;
            y_pos = -col * cell_width + AreaWidth / 2 - cell_width / 2;
            entity = null;
        }


        public bool PlaceItem(Entity entity)
        {
            //Logger.Aimen("Grid").Information($"Grid row {row}, Grid col {col} cooresponds to {x_pos}, {y_pos}.");

            if (isOccupied)
            {
                return false;
            }

            this.entity = entity;
            isOccupied = true;

            return true;
        }

        public Entity PickUpItem()
        {

            if (!entity.HasValue)
            {
                //Logger.Bruce("Grid").Error("This should not happen");
            }
            Entity toBeReturned = entity.Value;
            entity = null;
            isOccupied = false;

            return toBeReturned;
        }

        public void RemoveItem()
        {
            entity = null;
            isOccupied = false;
        }
    }

}