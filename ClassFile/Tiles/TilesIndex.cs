using System;
using SplashKitSDK;

namespace BulletHell
{
    public static class TileRegistry
    {
        // Global Systems
        public static Tile Void { get; } = new Tile("Void Outer Space", Color.RGBColor(12, 10, 24), Color.Transparent, false, TileRenderType.Void);
        public static Tile Pillar { get; } = new Tile("Structural Pillar", Color.RGBColor(0, 160, 185), Color.RGBColor(24, 18, 48), false, TileRenderType.GradientWall);

        // --- Theme A: Neon Pink (Spawn Hub) ---
        public static Tile SpawnFloor { get; } = new Tile("Spawn Floor", Color.RGBColor(215, 155, 225), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile SpawnFloorCracked { get; } = new Tile("Spawn Floor Var", Color.RGBColor(190, 125, 205), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile SpawnFloorShadow { get; } = new Tile("Spawn Shadow", Color.RGBColor(140, 80, 170), Color.Transparent, true, TileRenderType.StandardFloor);
        public static Tile SpawnWallFace { get; } = new Tile("Spawn Wall Face", Color.RGBColor(0, 115, 140), Color.Transparent, false, TileRenderType.GradientWall);

        // --- Theme B: Acid Green (Combat Arena) ---
        public static Tile CombatFloor { get; } = new Tile("Combat Floor", Color.RGBColor(160, 225, 155), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile CombatFloorCracked { get; } = new Tile("Combat Floor Var", Color.RGBColor(120, 195, 115), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile CombatFloorShadow { get; } = new Tile("Combat Shadow", Color.RGBColor(80, 160, 90), Color.Transparent, true, TileRenderType.StandardFloor);
        public static Tile CombatWallFace { get; } = new Tile("Combat Wall Face", Color.RGBColor(30, 100, 80), Color.Transparent, false, TileRenderType.GradientWall);

        // --- Theme C: Neon Amber (Treasure Vault) ---
        public static Tile TreasureFloor { get; } = new Tile("Treasure Floor", Color.RGBColor(245, 200, 120), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile TreasureFloorCracked { get; } = new Tile("Treasure Floor Var", Color.RGBColor(215, 160, 80), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile TreasureFloorShadow { get; } = new Tile("Treasure Shadow", Color.RGBColor(175, 120, 50), Color.Transparent, true, TileRenderType.StandardFloor);
        public static Tile TreasureWallFace { get; } = new Tile("Treasure Wall Face", Color.RGBColor(130, 75, 30), Color.Transparent, false, TileRenderType.GradientWall);

        // --- Theme D: Crimson Obsidian (Boss Chamber) ---
        public static Tile BossFloor { get; } = new Tile("Boss Floor", Color.RGBColor(90, 45, 60), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile BossFloorCracked { get; } = new Tile("Boss Floor Var", Color.RGBColor(70, 30, 45), Color.Transparent, true, TileRenderType.TexturedFloor);
        public static Tile BossFloorShadow { get; } = new Tile("Boss Shadow", Color.RGBColor(45, 15, 30), Color.Transparent, true, TileRenderType.StandardFloor);
        public static Tile BossWallFace { get; } = new Tile("Boss Wall Face", Color.RGBColor(180, 35, 60), Color.Transparent, false, TileRenderType.GradientWall);
    }
}