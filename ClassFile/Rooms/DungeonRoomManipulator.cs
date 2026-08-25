using System;
using SplashKitSDK;

namespace BulletHell
{
    public class DungeonRoom
    {
        public const int TILE_SIZE = 40;
        private readonly Tile[,] _grid;

        public RoomBase SpawnZone { get; }
        public RoomBase CombatZone { get; }
        public RoomBase TreasureZone { get; }
        public RoomBase BossZone { get; }

        public int Columns => _grid.GetLength(1);
        public int Rows => _grid.GetLength(0);
        public int PixelWidth => Columns * TILE_SIZE;
        public int PixelHeight => Rows * TILE_SIZE;

        public DungeonRoom()
        {
            _grid = new Tile[120, 120];
            
            SpawnZone = new SpawnRoom();
            CombatZone = new CombatRoom();
            TreasureZone = new TreasureRoom();
            BossZone = new BossRoom();

            InitializeWorld();
        }

        public Tile GetTile(int r, int c)
        {
            if (r >= 0 && r < Rows && c >= 0 && c < Columns) return _grid[r, c];
            return TileRegistry.Void;
        }

        public void SetGridTile(int r, int c, Tile tile)
        {
            if (r >= 0 && r < Rows && c >= 0 && c < Columns)
                _grid[r, c] = tile;
        }

        private void InitializeWorld()
        {
            // 1. Clear Map Canvas completely to Void Space
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                    _grid[r, c] = TileRegistry.Void;

            // 2. Stamp Main Environmental Rooms
            SpawnZone.StampIntoWorld(this, 75, 45);
            CombatZone.StampIntoWorld(this, 35, 45);
            TreasureZone.StampIntoWorld(this, 42, 15);
            BossZone.StampIntoWorld(this, 25, 82);

            // 3. Carve Hallways with Automated Doors

            // Corridor A: Vertical Link from Spawn Room to Combat Room
            // Use the same automated-door carving style as other corridors:
            // - corridor edges become walls
            // - interior becomes floor/shadow
            // - only boundary-strip tiles become door blockers
            CarveVerticalHallway(65, 74, 58, 62,
                TileRegistry.SpawnFloor, TileRegistry.SpawnFloorShadow, TileRegistry.SpawnWallFace,
                northRoom: CombatZone, southRoom: null);

            // Corridor B: Horizontal Link from Combat Core to Treasure Vault
            // Treasure hallway look is defined by the automated carve + threshold passes.
            CarveHorizontalHallway(48, 52, 30, 45,
                TileRegistry.TreasureFloor, TileRegistry.TreasureFloorShadow, TileRegistry.TreasureWallFace,
                westRoom: null, eastRoom: CombatZone);

            // Corridor C: Horizontal Link from Combat Core to Boss Arena
            // This already creates the 3-door-strip feel at each boundary using the helper.
            CarveHorizontalHallway(40, 44, 74, 83,
                TileRegistry.BossFloor, TileRegistry.BossFloorShadow, TileRegistry.BossWallFace,
                westRoom: CombatZone, eastRoom: BossZone);

            // 4. FIX PASSTHROUGH THRESHOLDS: Cut wide arches directly through the room boundary walls
            ClearHallwayThreshold(49, 51, 30, 30, TileRegistry.TreasureFloor);

            // Spawn pass-through openings
            ClearHallwayThreshold(64, 66, 60, 60, TileRegistry.SpawnFloor);
            ClearHallwayThreshold(75, 75, 58, 62, TileRegistry.SpawnFloor);

            // Extra: add 1 more spawn door tile so there isn't a single floor tile gap between two doors.
            // Spawn<->Combat corridor boundary-strip doors are at column range c==59..61.
            // Ensure the middle slot (r==65) has a door tile.
            for (int c = 59; c <= 61; c++)
            {
                Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);
                SetGridTile(65, c, door);
                // Register on the Spawn room for door-locking.
                SpawnZone.RegisterDoor(65, c);
            }

            // Boss pass-through openings.

            // IMPORTANT: do NOT clear the boundary-strip doors carved by CarveHorizontalHallway.
            // Only clear the extra arch wall area outside the door blocker columns.

            // left-side of the corridor into Combat boundary
            ClearHallwayThreshold(39, 44, 74, 74, TileRegistry.CombatFloor);
            SetGridTile(39, 74, TileRegistry.CombatWallFace);

            // right-side of the corridor into Boss boundary
            // Door blockers for this corridor are at c==83; keep them by only clearing rows outside the door strip.
            ClearHallwayThreshold(39, 40, 83, 83, TileRegistry.BossFloor);
            ClearHallwayThreshold(44, 45, 83, 83, TileRegistry.BossFloor);

            // Ensure the door tile locations exist and are registered (CarveHorizontalHallway may have been overwritten by thresholding).
            // For CarveHorizontalHallway(40..44, 74..83), door rows are r=41..43 at the boundary columns 74 and 83.
            for (int r = 41; r <= 43; r++)
            {
                Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);

                // Combat -> hallway door tile at c==74
                SetGridTile(r, 74, door);
                CombatZone.RegisterDoor(r, 74);

                // Hallway -> Boss door tile at c==83
                SetGridTile(r, 83, door);
                BossZone.RegisterDoor(r, 83);
            }

            // Convert any cleared extra slot back to wall so only the door strip blocks.
            SetGridTile(40, 83, TileRegistry.BossWallFace);
            SetGridTile(44, 83, TileRegistry.BossWallFace);


        }


        private void CarveVerticalHallway(int startR, int endR, int startC, int endC, 
            Tile floor, Tile shadow, Tile wall, RoomBase northRoom, RoomBase southRoom)
        {
            for (int r = startR; r <= endR; r++)
            {
                for (int c = startC; c <= endC; c++)
                {
                    if (r == startR && northRoom != null)
                    {
                        if (c > startC && c < endC)
                        {
                            Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);
                            _grid[r, c] = door;
                            northRoom.RegisterDoor(r, c);
                        }
                        else
                        {
                            if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                        }
                    }
                    else if (r == endR && southRoom != null)
                    {
                        if (c > startC && c < endC)
                        {
                            Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);
                            _grid[r, c] = door;
                            southRoom.RegisterDoor(r, c);
                        }
                        else
                        {
                            if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                        }
                    }
                    else if (c == startC || c == endC)
                    {
                        if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                    }
                    else if (c == startC + 1 || c == endC - 1) 
                    { 
                        _grid[r, c] = shadow; 
                    }
                    else 
                    { 
                        _grid[r, c] = floor; 
                    }
                }
            }
        }

        private void CarveHorizontalHallway(int startR, int endR, int startC, int endC, 
            Tile floor, Tile shadow, Tile wall, RoomBase westRoom, RoomBase eastRoom)
        {
            for (int r = startR; r <= endR; r++)
            {
                for (int c = startC; c <= endC; c++)
                {
                    if (c == startC && westRoom != null)
                    {
                        if (r > startR && r < endR)
                        {
                            Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);
                            _grid[r, c] = door;
                            westRoom.RegisterDoor(r, c);
                        }
                        else
                        {
                            if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                        }
                    }
                    else if (c == endC && eastRoom != null)
                    {
                        if (r > startR && r < endR)
                        {
                            Tile door = new Tile("Laser Barrier", SplashKit.RGBColor(160, 225, 155), SplashKit.RGBColor(30, 100, 80), true, TileRenderType.Door);
                            _grid[r, c] = door;
                            eastRoom.RegisterDoor(r, c);
                        }
                        else
                        {
                            if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                        }
                    }
                    else if (r == startR || r == endR)
                    {
                        if (_grid[r, c].RenderStyle == TileRenderType.Void) _grid[r, c] = wall;
                    }
                    else if (r == startR + 1) 
                    { 
                        _grid[r, c] = shadow; 
                    }
                    else 
                    { 
                        _grid[r, c] = floor; 
                    }
                }
            }
        }

        private void ClearHallwayThreshold(int startR, int endR, int startC, int endC, Tile clearFloor)
        {
            for (int r = startR; r <= endR; r++)
                for (int c = startC; c <= endC; c++)
                    _grid[r, c] = clearFloor;
        }

        // Integrated wrapper helper to pass location states into all subrooms cleanly
        public void Update(Player player)
        {
            SpawnZone.UpdateRoomState(this, player.X, player.Y);
            CombatZone.UpdateRoomState(this, player.X, player.Y);
            TreasureZone.UpdateRoomState(this, player.X, player.Y);
            BossZone.UpdateRoomState(this, player.X, player.Y);
        }

        public bool IsColliding(double x, double y, int w, int h)
        {
            double[] checkXs = { x, x + w - 1 };
            double[] checkYs = { y, y + h - 1 };

            foreach (var cx in checkXs)
            {
                foreach (var cy in checkYs)
                {
                    int gX = (int)(cx / TILE_SIZE);
                    int gY = (int)(cy / TILE_SIZE);

                    if (gX < 0 || gX >= Columns || gY < 0 || gY >= Rows) return true;
                    if (!_grid[gY, gX].IsWalkable) return true;
                }
            }
            return false;
        }

        public void Draw(double cameraX, double cameraY)
        {
            int startC = Math.Max(0, (int)(cameraX / TILE_SIZE));
            int endC = Math.Min(Columns, startC + (1440 / TILE_SIZE) + 2);
            int startR = Math.Max(0, (int)(cameraY / TILE_SIZE));
            int endR = Math.Min(Rows, startR + (880 / TILE_SIZE) + 2);

            for (int r = startR; r < endR; r++)
                for (int c = startC; c < endC; c++)
                    _grid[r, c].Draw((int)(c * TILE_SIZE - cameraX), (int)(r * TILE_SIZE - cameraY), TILE_SIZE);
        }
    }
}