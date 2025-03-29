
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

            return new Vector3(x * WIDTH / ROWS, 0, y * HEIGHT / COLS);
        }

        public Vector3[] GenerateTerrain()
        {
            TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;
            return terrainGenerator.GenerateTerrain(grid, GameConfig.Area.TerrainFillFactor);
        }


        public void setItem(int x, int y, Entity entity)
        {
            grid[x, y].setItem(entity);
        }

        public Entity getItem(int x, int y)
        {
            return grid[x, y].getItem();
        }



        public bool canPlaceEntity(Entity entity, int x, int y, float width, float height)
        {
            for (int i = x; i < x + width; i++)
            {
                for (int j = y; j < y + height; j++)
                {
                    if (i >= ROWS || j >= COLS || grid[i, j].isOccupied)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public bool placeEntity(Entity entity, int x, int y, float width, float height)
        {
            var oldGridCopy = grid;
            for (int i = x; i < WIDTH; i++)
            {
                for (int j = y; j < HEIGHT; j++)
                {
                    bool added = grid[i, j].setItem(entity);
                    if (!added)
                    {
                        // If the item cannot be placed, revert the grid back to the old state
                        grid = oldGridCopy;
                        return false;
                    }

                }
            }
            return true;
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
            x_pos = row * cell_width - GameConfig.Area.TeamAreaWidth / 2 + cell_width / 2;
            y_pos = col * cell_height - GameConfig.Area.TeamAreaLength / 2 + cell_height / 2;
            isOccupied = false;
            entity = null;
        }


        public bool setItem(Entity entity)
        {
            if (isOccupied)
            {
                return false;
            }

            this.entity = entity;
            isOccupied = true;

            return true;
        }

        public Entity getItem()
        {
            Entity toBeReturned = entity;
            entity = null;
            isOccupied = false;

            return toBeReturned;
        }

    }

}