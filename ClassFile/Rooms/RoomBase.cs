using System;
using System.Collections.Generic;

namespace BulletHell
{
    public abstract class RoomBase
    {
        public int Width { get; }
        public int Height { get; }
        public int StartRow { get; private set; }
        public int StartCol { get; private set; }
        
        public bool IsPlayerInside { get; private set; } = false;
        public bool IsCleared { get; set; } = false; 
        public bool IsLockedDown { get; private set; } = false;

        protected readonly List<(int Row, int Col)> DoorPositions = new List<(int Row, int Col)>();

        protected RoomBase(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public void StampIntoWorld(DungeonRoom map, int startRow, int startCol)
        {
            StartRow = startRow;
            StartCol = startCol;
            Random rand = new Random();
            
            Tile wall = GetWallFaceTile();
            Tile floor = GetFloorBaseTile();
            Tile shadow = GetFloorShadowTile();
            Tile cracked = GetFloorCrackedTile();

            for (int r = 0; r < Height; r++)
            {
                for (int c = 0; c < Width; c++)
                {
                    int targetRow = startRow + r;
                    int targetCol = startCol + c;

                    if (r == 0 || r == Height - 1 || c == 0 || c == Width - 1)
                    {
                        map.SetGridTile(targetRow, targetCol, wall);
                    }
                    else if (r == 1 || c == 1 || c == Width - 2)
                    {
                        map.SetGridTile(targetRow, targetCol, shadow);
                    }
                    else
                    {
                        map.SetGridTile(targetRow, targetCol, (rand.Next(100) < 8) ? cracked : floor);
                    }
                }
            }

            PopulateInterior(map, startRow, startCol);
        }

        public void RegisterDoor(int row, int col)
        {
            DoorPositions.Add((row, col));
        }

        public virtual void UpdateRoomState(DungeonRoom map, double playerX, double playerY)
        {
            int pGridX = (int)(playerX / DungeonRoom.TILE_SIZE);
            int pGridY = (int)(playerY / DungeonRoom.TILE_SIZE);

            // Bounding space detection map
            bool currentlyInside = (pGridY > StartRow && pGridY < StartRow + Height - 1 &&
                                    pGridX > StartCol && pGridX < StartCol + Width - 1);

            if (currentlyInside && !IsPlayerInside && !IsCleared && !IsLockedDown)
            {
                // Default behavior: lock the room doors when the player first enters
                // (used by Combat/Boss style rooms).
                LockRoom(map);
                Console.WriteLine($"{this.GetType().Name} entered lockdown state!");
            }

            IsPlayerInside = currentlyInside;
        }

        public void LockRoom(DungeonRoom map)
        {
            IsLockedDown = true;
            foreach (var pos in DoorPositions)
            {
                Tile doorTile = map.GetTile(pos.Row, pos.Col);
                if (doorTile != null) 
                {
                    doorTile.IsWalkable = false;
                }
            }
        }

        public void UnlockRoom(DungeonRoom map)
        {
            IsLockedDown = false;
            foreach (var pos in DoorPositions)
            {
                Tile doorTile = map.GetTile(pos.Row, pos.Col);
                if (doorTile != null) 
                {
                    doorTile.IsWalkable = true;
                }
            }
        }

        protected abstract Tile GetWallFaceTile();
        protected abstract Tile GetFloorBaseTile();
        protected abstract Tile GetFloorShadowTile();
        protected abstract Tile GetFloorCrackedTile();
        protected abstract void PopulateInterior(DungeonRoom map, int startRow, int startCol);
    }
}