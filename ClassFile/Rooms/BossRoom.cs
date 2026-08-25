using System;

namespace BulletHell
{
    public class BossRoom : RoomBase
    {
        public BossRoom() : base(35, 35) 
        { 
            IsCleared = false; 
        }

        public override void UpdateRoomState(DungeonRoom map, double playerX, double playerY)
        {
            // When the player walks into the boss arena, automatically close all boss doors
            // by locking them (door tiles become non-walkable).
            int pGridX = (int)(playerX / DungeonRoom.TILE_SIZE);
            int pGridY = (int)(playerY / DungeonRoom.TILE_SIZE);

            bool currentlyInside = (pGridY > StartRow && pGridY < StartRow + Height - 1 &&
                                    pGridX > StartCol && pGridX < StartCol + Width - 1);

            // Close boss doors only after the player has moved at least 1 tile past the
            // boundary-strip door columns/rows.
            // Door strip for BossZone is at column c == StartCol + 9 (since BossZone starts at col 82/??),
            // but to keep it robust, we use an inset-from-boundary that ensures the player's
            // grid point is not intersecting the boundary door strip.
            bool fullyInside = (pGridY > StartRow + 2 && pGridY < StartRow + Height - 3 &&
                                 pGridX > StartCol + 2 && pGridX < StartCol + Width - 3);

            if (fullyInside && !IsLockedDown && !IsCleared)
            {
                LockRoom(map);
                Console.WriteLine($"{this.GetType().Name} entered lockdown state (doors closed)!" );
            }

            // We intentionally do not call RoomBase.UpdateRoomState() because it would
            // lock doors as soon as the player intersects the room boundary.
            // Boss door locking is handled above using the fullyInside condition.
            //
            // Note: IsPlayerInside won't be updated for BossRoom, but this is fine because
            // the door auto-close condition uses IsLockedDown / IsCleared instead.
        }

        protected override Tile GetWallFaceTile() => TileRegistry.BossWallFace;
        protected override Tile GetFloorBaseTile() => TileRegistry.BossFloor;
        protected override Tile GetFloorShadowTile() => TileRegistry.BossFloorShadow;
        protected override Tile GetFloorCrackedTile() => TileRegistry.BossFloorCracked;

        protected override void PopulateInterior(DungeonRoom map, int startRow, int startCol)
        {
            // Make the boss arena fully moveable (pixel-art look kept):
            // Convert any remaining interior boundary/shadow artifacts into walkable boss floor tiles.
            // Only the room boundary walls (stamped by RoomBase) remain non-walkable.

            for (int r = 2; r <= Height - 3; r++)
            {
                for (int c = 2; c <= Width - 3; c++)
                {
                    // Keep the 2 decorative pillars walk-blocking.
                    bool isPillar = (r == 6 && c == 12) || (r == Height - 7 && c == 12);

                    if (isPillar)
                    {
                        map.SetGridTile(startRow + r, startCol + c, TileRegistry.Pillar);
                    }
                    else
                    {
                        // ensure arena is always walkable
                        map.SetGridTile(startRow + r, startCol + c, TileRegistry.BossFloor);
                    }
                }
            }

            // Ensure pillars are present (same positions as loop).
            map.SetGridTile(startRow + 6, startCol + 12, TileRegistry.Pillar);
            map.SetGridTile(startRow + Height - 7, startCol + 12, TileRegistry.Pillar);
        }
    }
}