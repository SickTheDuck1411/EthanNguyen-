using System;

namespace BulletHell
{
    public class CombatRoom : RoomBase
    {
        public CombatRoom() : base(30, 30) 
        { 
            IsCleared = false; 
        }

        protected override Tile GetWallFaceTile() => TileRegistry.CombatWallFace;
        protected override Tile GetFloorBaseTile() => TileRegistry.CombatFloor;
        protected override Tile GetFloorShadowTile() => TileRegistry.CombatFloorShadow;
        protected override Tile GetFloorCrackedTile() => TileRegistry.CombatFloorCracked;

        protected override void PopulateInterior(DungeonRoom map, int startRow, int startCol)
        {
            // ✅ PILLARS SHIFTED: Pushed high up into the corners and safe rows 
            // This leaves the bottom entry row completely wide open for all 3 hallway tiles!
            map.SetGridTile(startRow + 5, startCol + 5, TileRegistry.Pillar);
            map.SetGridTile(startRow + 5, startCol + Width - 6, TileRegistry.Pillar);
            
            // Changed from Height - 5 to Height - 12 to pull them away from the southern doors
            map.SetGridTile(startRow + Height - 12, startCol + 5, TileRegistry.Pillar);
            map.SetGridTile(startRow + Height - 12, startCol + Width - 6, TileRegistry.Pillar);
        }
    }
}