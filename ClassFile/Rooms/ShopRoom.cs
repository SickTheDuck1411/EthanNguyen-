// using System;

// namespace BulletHell
// {
//     public class ShopRoom : RoomBase
//     {
//         public ShopRoom() : base(20, 20) { IsCleared = true; } // Shops are safe zones

//         protected override Tile GetWallFaceTile() => TileRegistry.ShopWallFace;
//         protected override Tile GetFloorBaseTile() => TileRegistry.ShopFloor;
//         protected override Tile GetFloorShadowTile() => TileRegistry.ShopFloorShadow;
//         protected override Tile GetFloorCrackedTile() => TileRegistry.ShopFloorCracked;

//         protected override void PopulateInterior(DungeonRoom map, int startRow, int startCol)
//         {
//             for (int c = startCol + 5; c < startCol + Width - 5; c++)
//                 map.SetGridTile(startRow + 6, c, TileRegistry.Pillar);
//         }
//     }
// }