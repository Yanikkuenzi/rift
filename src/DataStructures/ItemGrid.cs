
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
        public float Width { get; private set; }
        public float Height { get; private set; }
        public int Rows { get; private set; }
        public int Cols { get; private set; }

        public float CellWidth { get; private set; }
        public float CellHeight { get; private set; }
        public Cell[,] Grid { get; private set; }
        public Enums.Areas AreaType { get; private set; }

        private Dictionary<(int, int), List<(int, int)>> multiCellMap = new(); // A map of (row, col) to a list of (row, col) that are part of the same entity to make handling multicell entities easier

        public int numItems = 0;

        public ItemGrid(Enums.Areas area)
        {

            if (area == Enums.Areas.Fire || area == Enums.Areas.Water)
            {
                Width = GameConfig.Area.TeamAreaWidth;
                Height = GameConfig.Area.TeamAreaDepth;
                Rows = GameConfig.Area.TeamGridRows;
                Cols = GameConfig.Area.TeamGridCols;

            }
            else if (area == Enums.Areas.Middle)
            {
                Width = GameConfig.Area.MiddleAreaWidth;
                Height = GameConfig.Area.MiddleAreaDepth;
                Rows = GameConfig.Area.MiddleAreaGridRows;
                Cols = GameConfig.Area.MiddleAreaGridCols;
            }

            CellWidth = Width / Cols;
            CellHeight = Height / Rows;

            AreaType = area;

            Grid = new Cell[(int)Rows, (int)Cols];
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Grid[i, j] = new Cell(i, j, CellWidth, CellHeight, Width, Height);
                }
            }
        }


        // Only calculations, no mutations
        public Vector3 GetRandomFreePosition()
        {
            Random random = new Random();
            int x = random.Next(0, (int)Rows);
            int y = random.Next(0, (int)Cols);

            while (Grid[x, y].isOccupied)
            {
                x = random.Next(0, (int)Rows);
                y = random.Next(0, (int)Cols);
            }

            //Logger.Aimen("Grid").Information($"Found free position at {x}, {y}.");
            //Logger.Aimen("Grid").Information($"Found free position at {grid[x, y].x_pos}, {grid[x, y].y_pos}.");
            Cell cell = Grid[x, y];
            return new Vector3(cell.x_pos, 0, cell.y_pos);
        }

        public (int, int) GetNearestCell(Vector3 position)
        {
            Vector3 positionOffset;
            if (AreaType == Enums.Areas.Fire)
            {
                positionOffset = AreaComponent.FireAreaInstance._position_offset;
            }
            else if (AreaType == Enums.Areas.Water)
            {
                positionOffset = AreaComponent.WaterAreaInstance._position_offset;
            }
            else if (AreaType == Enums.Areas.Middle)
            {
                positionOffset = AreaComponent.MiddleAreaInstance._position_offset;
            }
            else
            {
                throw new ArgumentException("Invalid area type.");
            }

            var x = position.X - positionOffset.X;
            var z = position.Z - positionOffset.Z;

            int row = (int)((2 * x + Height - CellHeight) / (2 * CellHeight));
            int col = (int)((-2 * z + Width - CellWidth) / (2 * CellWidth));


            // clamp the row and col to be within the bounds of the grid
            if (row < 0)
            {
                row = 0;
            }
            else if (row >= Rows)
            {
                row = Rows - 1;
            }
            if (col < 0)
            {
                col = 0;
            }
            else if (col >= Cols)
            {
                col = Cols - 1;
            }

            return (row, col);
        }

        public Vector3 GetCoordinates(int row, int col)
        {
            return new Vector3(Grid[row, col].x_pos, 0, Grid[row, col].y_pos);
        }


        // Creates things
        public Vector3[] GenerateTerrain()
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            return terrainGenerator.GenerateTerrain(Grid, multiCellMap, AreaType, GameConfig.Area.TerrainFillFactor);
        }

        public Vector3[] GenerateNewTerrain(int minAmount, int maxAmount, int stage = 0)
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            Random random = new Random();

            if (stage == 0)
            {
                int rockAmount = random.Next(minAmount, maxAmount);
                return terrainGenerator.GenerateRandomTerrain(Grid, multiCellMap, AreaType, rockAmount);
            }
            return new Vector3[0];
        }

        public bool ClearTerrain()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Grid[i, j].RemoveItem();
                }
            }

            return true;
        }

        public (bool, Vector3) PlaceEntity(Entity entity, int row, int col, float width = 1, float height = 1)
        {
            var oldGridCopy = Grid;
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

                    if (r < 0 || r >= Rows || c < 0 || c >= Cols)
                    {
                        Grid = oldGridCopy;
                        //Logger.Aimen("Grid").Error($"Entity {entity} is out of bounds at {r}, {c}.");
                        throw new ArgumentOutOfRangeException($"Entity {entity} is out of bounds at {r}, {c}.");
                    }

                    bool added = Grid[r, c].PlaceItem(entity);
                    occupiedCells.Add((r, c));

                    if (!added)
                    {
                        Grid = oldGridCopy;
                        return (false, new Vector3(0, 0, 0));
                    }

                }
            }

            multiCellMap[(row, col)] = occupiedCells;
            numItems++;

            return (true, new Vector3(Grid[row, col].x_pos, 0, Grid[row, col].y_pos)); // TODO, for now we assume the item is placed at the first cell, but this should be changed to the center of the entity
        }

        public (bool, Vector3) PlaceEntity(Entity entity, Vector3 position, float width = 1, float height = 1)
        {
            var (row, col) = GetNearestCell(position);

            //Logger.Aimen("Grid").Information($"Placing entity at {row}, {col}.");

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
            if (Grid[row, col].PlaceSecondaryItem(entity))
            {
                return (true, new Vector3(Grid[row, col].x_pos, 0, Grid[row, col].y_pos));
            }
            else
            {
                //Logger.Aimen("Grid").Error($"Could not place secondary entity at {row}, {col}.");
                return (false, new Vector3(0, 0, 0));
            }
        }


        public bool RemoveEntity(int row, int col)
        {
            if (multiCellMap.TryGetValue((row, col), out var occupiedCells))
            {
                foreach (var (r, c) in occupiedCells)
                {
                    Grid[r, c].RemoveItem();
                }
                multiCellMap.Remove((row, col));
                return true;
            }
            else
            {
                //Logger.Aimen("Grid").Error($"Could not find entity at {row}, {col}.");
                return false;
            }
        }


        public bool RemoveSecondaryEntity(int row, int col)
        {
            if (Grid[row, col].hasSecondaryItem)
            {
                Grid[row, col].hasSecondaryItem = false;
                return true;
            }
            else
            {
                //Logger.Aimen("Grid").Error($"Could not find secondary entity at {row}, {col}.");
                return false;
            }
        }

        public bool RemoveEntity(Vector3 position)
        {
            var (row, col) = GetNearestCell(position);

            //Logger.Aimen("Grid").Information($"Removing entity at {row}, {col}.");

            if (Grid[row, col].hasSecondaryItem)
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
        public int row;
        public int col;

        public bool isOccupied;

        public bool hasSecondaryItem;

        public Entity? entity { get; private set; } // is this needed ?

        public Cell(int row, int col, float cellWidth, float cellHeight, float areaWidth, float areaHeight)
        {
            this.row = row;
            this.col = col;

            // Note its confusing but the x and y are inverted here, because the grid is rotated 90 degrees
            x_pos = row * cellHeight - areaHeight / 2 + cellHeight / 2;
            y_pos = -col * cellWidth + areaWidth / 2 - cellWidth / 2;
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
            if (!hasSecondaryItem)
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