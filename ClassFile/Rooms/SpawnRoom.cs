using System;

namespace BulletHell
{
    public class SpawnRoom : RoomBase
    {
        // Hub defaults to cleared state for initial movement sandbox testing
        public SpawnRoom() : base(30, 30) { IsCleared = true; }

        protected override Tile GetWallFaceTile() => TileRegistry.SpawnWallFace;
        protected override Tile GetFloorBaseTile() => TileRegistry.SpawnFloor;
        protected override Tile GetFloorShadowTile() => TileRegistry.SpawnFloorShadow;
        protected override Tile GetFloorCrackedTile() => TileRegistry.SpawnFloorCracked;

        protected override void PopulateInterior(DungeonRoom map, int startRow, int startCol)
        {
            // Places 4 distinct corner structural pillars symmetrically inside the room
            map.SetGridTile(startRow + 6, startCol + 6, TileRegistry.Pillar);
            map.SetGridTile(startRow + 6, startCol + Width - 7, TileRegistry.Pillar);
            map.SetGridTile(startRow + Height - 7, startCol + 6, TileRegistry.Pillar);
            map.SetGridTile(startRow + Height - 7, startCol + Width - 7, TileRegistry.Pillar);
        }
    }
}