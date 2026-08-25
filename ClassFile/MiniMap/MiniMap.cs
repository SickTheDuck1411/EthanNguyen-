using System;
using SplashKitSDK;

namespace BulletHell
{
    public class Minimap
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Scale { get; set; }

        public Minimap(int x, int y, int scale)
        {
            X = x;
            Y = y;
            Scale = scale;
        }

        public void Draw(DungeonRoom map, Player player)
        {
            // Render basic structural framework background
            SplashKit.FillRectangle(SplashKit.RGBColor(16, 12, 28), X - 4, Y - 4, (map.Columns * Scale) + 8, (map.Rows * Scale) + 8);
            SplashKit.DrawRectangle(SplashKit.RGBColor(48, 38, 76), X - 4, Y - 4, (map.Columns * Scale) + 8, (map.Rows * Scale) + 8);

            for (int r = 0; r < map.Rows; r++)
            {
                for (int c = 0; c < map.Columns; c++)
                {
                    Tile currentTile = map.GetTile(r, c);
                    if (currentTile != null && currentTile.RenderStyle != TileRenderType.Void)
                    {
                        // Stencils layout walls and paths into distinct color groupings on the radar layer
                        Color miniColor = currentTile.IsWalkable ? SplashKit.RGBColor(60, 45, 95) : SplashKit.RGBColor(24, 18, 48);
                        SplashKit.FillRectangle(miniColor, X + (c * Scale), Y + (r * Scale), Scale, Scale);
                    }
                }
            }

            // Target player positional coordinates
            int pGridX = (int)(player.X / DungeonRoom.TILE_SIZE);
            int pGridY = (int)(player.Y / DungeonRoom.TILE_SIZE);

            // Draws a highly visible marker on the display layout
            SplashKit.FillRectangle(SplashKit.RGBColor(255, 235, 40), X + (pGridX * Scale) - 1, Y + (pGridY * Scale) - 1, Scale + 2, Scale + 2);
        }
    }
}