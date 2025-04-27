
using System;
using System.Collections.Generic;
using DefaultEcs;
using Microsoft.VisualBasic.Logging;
using Rift.Components;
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

        public float CELLWIDTH { get; private set; }
        public float CELLHEIGHT { get; private set; }
        public Cell[,] grid { get; private set; }
        public Enums.Areas areType { get; private set; }

        private Dictionary<(int, int), List<(int, int)>> multiCellMap = new(); // A map of (row, col) to a list of (row, col) that are part of the same entity to make handling multicell entities easier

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

            CELLWIDTH = WIDTH / COLS;
            CELLHEIGHT = HEIGHT / ROWS;

            areType = area;

            grid = new Cell[(int)ROWS, (int)COLS];
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    grid[i, j] = new Cell(i, j, CELLWIDTH, CELLHEIGHT, WIDTH, HEIGHT);
                }
            }
        }


        // Only calculations, no mutations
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

        public (int, int) GetNearestCell(Vector3 position)
        {
            Vector3 positionOffset;
            if (areType == Enums.Areas.Fire)
            {
                positionOffset = AreaComponent.FireAreaInstance._position_offest;
            }
            else if (areType == Enums.Areas.Water)
            {
                positionOffset = AreaComponent.WaterAreaInstance._position_offest;
            }
            else if (areType == Enums.Areas.Middle)
            {
                positionOffset = AreaComponent.MiddleAreaInstance._position_offest;
            }
            else
            {
                throw new ArgumentException("Invalid area type.");
            }

            var x = position.X - positionOffset.X;
            var z = position.Z - positionOffset.Z;

            int row = (int)((2 * x + HEIGHT - CELLHEIGHT) / (2 * CELLHEIGHT));
            int col = (int)((-2 * z + WIDTH - CELLWIDTH) / (2 * CELLWIDTH));

            if (row < 0 || row >= ROWS || col < 0 || col >= COLS)
            {
                return (-1, -1);
            }

            return (row, col);
        }

        public Vector3 GetCoordinates(int row, int col)
        {
            return new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos);
        }


        // Creates things
        public Vector3[] GenerateTerrain()
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            return terrainGenerator.GenerateTerrain(grid, areType, GameConfig.Area.TerrainFillFactor);
        }

        public (bool, Vector3) PlaceEntity(Entity entity, int row, int col, float width = 1, float height = 1)
        {
            var oldGridCopy = grid;
            var occupiedCells = new List<(int, int)>();

            // because the origin is in the middle of the grid, we need to offset the row and col by half the width and height of the entity

            int startRow = row - (int)(height / 2);
            int startCol = col - (int)(width / 2);

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    int r = startRow + i;
                    int c = startCol + j;

                    if (r < 0 || r >= ROWS || c < 0 || c >= COLS)
                    {
                        grid = oldGridCopy;
                        Logger.Aimen("Grid").Error($"Entity {entity} is out of bounds at {r}, {c}.");
                        throw new ArgumentOutOfRangeException($"Entity {entity} is out of bounds at {r}, {c}.");
                        return (false, new Vector3(0, 0, 0));
                    }

                    bool added = grid[r, c].PlaceItem(entity);
                    occupiedCells.Add((r, c));

                    if (!added)
                    {
                        grid = oldGridCopy;
                        return (false, new Vector3(0, 0, 0));
                    }

                }
            }

            multiCellMap[(row, col)] = occupiedCells;
            numItems++;

            return (true, new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos)); // TODO, for now we assume the item is placed at the first cell, but this should be changed to the center of the entity
        }

        public (bool, Vector3) PlaceEntity(Entity entity, Vector3 position, float width = 1, float height = 1)
        {
            var (row, col) = GetNearestCell(position);
            return PlaceEntity(entity, row, col, width, height);
        }

        public Vector3 PlaceEntityAtRandom(Entity entity, float width = 1, float height = 1)
        {
            Vector3 returnPosition;
            bool worked;
            do
            {
                var randomPosition = GetRandomFreePosition();
                var (x, y) = GetNearestCell(randomPosition);
                var newEntity = PlaceEntity(entity, x, y, width, height);
                worked = newEntity.Item1;
                returnPosition = newEntity.Item2;
            } while (!worked);

            return returnPosition;
        }


        public (bool, Vector3) PlaceSecondaryEntity(Entity entity, int row, int col)
        {
            if (grid[row, col].PlaceSecondaryItem(entity))
            {
                return (true, new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos));
            }
            else
            {
                Logger.Aimen("Grid").Error($"Could not place secondary entity at {row}, {col}.");
                return (false, new Vector3(0, 0, 0));
            }
        }


        public bool RemoveEntity(int row, int col)
        {
            if (multiCellMap.TryGetValue((row, col), out var occupiedCells))
            {
                foreach (var (r, c) in occupiedCells)
                {
                    grid[r, c].RemoveItem();
                }
                multiCellMap.Remove((row, col));
                return true;
            }
            else
            {
                Logger.Aimen("Grid").Error($"Could not find entity at {row}, {col}.");
                return false;
            }
        }


        public bool RemoveSecondaryEntity(int row, int col)
        {
            if (grid[row, col].hasSecondaryItem)
            {
                grid[row, col].hasSecondaryItem = false;
                return true;
            }
            else
            {
                Logger.Aimen("Grid").Error($"Could not find secondary entity at {row}, {col}.");
                return false;
            }
        }

        public bool RemoveEntity(Vector3 position)
        {
            var (row, col) = GetNearestCell(position);

            if (grid[row, col].hasSecondaryItem)
            {
                return RemoveSecondaryEntity(row, col);
            }

            return RemoveEntity(row, col);
        }
    }


    public class Cell
    {
        public float x_pos;
        public float y_pos;
        public float row;
        public float col;

        public bool isOccupied;

        public bool hasSecondaryItem;

        public Entity? entity { get; private set; } // is this needed ?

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
            if (isOccupied)
            {
                return false;
            }

            this.entity = entity;
            isOccupied = true;

            return true;
        }

        public bool PlaceSecondaryItem(Entity entity)
        {
            if (isOccupied && !hasSecondaryItem)
            {
                hasSecondaryItem = true;
                return true;
            }
            return false;
        }

        public void RemoveItem()
        {
            entity = null;
            isOccupied = false;
        }
    }

}