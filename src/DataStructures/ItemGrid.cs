
using System;
using MonoGame.Extended.ECS;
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

        public int numItems = 0;


        public ItemGrid(Enums.Areas area)
        {

            if (area == Enums.Areas.Fire || area == Enums.Areas.Water)
            {
                WIDTH = GameConfig.Area.TeamAreaWidth;
                HEIGHT = GameConfig.Area.TeamAreaLength;
                ROWS = GameConfig.Area.TeamItemGridRows;
                COLS = GameConfig.Area.TeamItemGridCols;
            }
            else if (area == Enums.Areas.Middle)
            {
                WIDTH = GameConfig.Area.MixedAreaWidth;
                HEIGHT = GameConfig.Area.MixedAreaLegnth;
                ROWS = GameConfig.Area.MixedAreaItemGridRows;
                COLS = GameConfig.Area.MixedAreaItemGridCols;
            }


            grid = new Cell[(int)ROWS, (int)COLS];
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    grid[i, j] = new Cell(i, j, WIDTH / ROWS, HEIGHT / COLS);
                }
            }
        }

        public Vector3[] GenerateTerrain()
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            return terrainGenerator.GenerateTerrain(grid, GameConfig.Area.TerrainFillFactor);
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

            Cell cell = grid[x, y];
            return new Vector3(cell.x_pos, 0, cell.y_pos);
        }

        public Entity PickUpEntity(int x, int y)
        {
            return grid[x, y].PickUpItem();
        }

        public (bool, Vector3) PlaceEntity(Entity entity, int row, int col, float width = 1, float height = 1)
        {
            var oldGridCopy = grid;
            for (int i = row; i < width; i++)
            {
                for (int j = col; j < height; j++)
                {
                    bool added = grid[i, j].PlaceItem(entity);
                    if (!added)
                    {
                        grid = oldGridCopy;
                        return (false, new Vector3(0, 0, 0));
                    }

                }
            }
            return (true, new Vector3(grid[row, col].x_pos, 0, grid[row, col].y_pos)); // TODO, for now we assume the item is placed at the first cell, but this should be changed to the center of the entity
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

        public Entity entity { get; private set; }

        public Cell(float row, float col, float cell_width, float cell_height)
        {
            this.row = row;
            this.col = col;
            x_pos = row * cell_width - GameConfig.Area.TeamAreaWidth + cell_width;
            y_pos = col * cell_height - GameConfig.Area.TeamAreaLength + cell_height;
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

        public Entity PickUpItem()
        {
            Entity toBeReturned = entity;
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