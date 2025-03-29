
using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Config;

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
        }

        public void setItem(int x, int y, Entity entity)
        {
            grid[x, y].setItem(entity);
        }

        public Entity getItem(int x, int y)
        {
            return grid[x, y].getItem();
        }

        public void GenerateTerrain()
        {
            Random random = new Random();
            for (int i = 0; i < WIDTH; i++)
            {
                for (int j = 0; j < HEIGHT; j++)
                {
                    if (random.Next(0, 100) < 10)
                    {
                        grid[i, j] = new Cell(i, j, WIDTH, HEIGHT);
                    }
                }
            }
        }


        // Place Item with x and y as top left corner 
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
        public float x { get; private set; }
        public float y { get; private set; }

        public bool isOccupied { get; private set; }

        public Entity entity { get; private set; }


        public Cell(float x, float y, float WIDTH, float HEIGHT)
        {
            this.x = x;
            this.y = y;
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