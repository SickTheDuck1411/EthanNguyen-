using System;

namespace BulletHell
{
    public class TreasureRoom : RoomBase
    {
        public TreasureRoom() : base(16, 16) { IsCleared = true; }

        protected override Tile GetWallFaceTile() => TileRegistry.TreasureWallFace;
        protected override Tile GetFloorBaseTile() => TileRegistry.TreasureFloor;
        protected override Tile GetFloorShadowTile() => TileRegistry.TreasureFloorShadow;
        protected override Tile GetFloorCrackedTile() => TileRegistry.TreasureFloorCracked;

        protected override void PopulateInterior(DungeonRoom map, int startRow, int startCol)
        {
            // Creates a 2x2 raised altar podium center array using solid structural blocks
            int midR = startRow + (Height / 2);
            int midC = startCol + (Width / 2);

            map.SetGridTile(midR - 1, midC - 1, TileRegistry.Pillar);
            map.SetGridTile(midR - 1, midC, TileRegistry.Pillar);
            map.SetGridTile(midR, midC - 1, TileRegistry.Pillar);
            map.SetGridTile(midR, midC, TileRegistry.Pillar);
        }
    }
}