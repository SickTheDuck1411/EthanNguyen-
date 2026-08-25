using System;
using SplashKitSDK;

namespace BulletHell
{
    public enum TileRenderType
    {
        StandardFloor,
        TexturedFloor,
        GradientWall,
        Door,
        Void
    }

    public class Tile
    {
        public string Name { get; }
        public Color FillColor { get; }
        public Color BorderColor { get; }
        public bool IsWalkable { get; set; } 
        public TileRenderType RenderStyle { get; }

        public Tile(string name, Color fillColor, Color borderColor, bool isWalkable, TileRenderType renderStyle)
        {
            Name = name;
            FillColor = fillColor;
            BorderColor = borderColor;
            IsWalkable = isWalkable;
            RenderStyle = renderStyle;
        }

        public void Draw(int x, int y, int tileSize)
        {
            switch (RenderStyle)
            {
                case TileRenderType.GradientWall:
                    DrawPixelArtWall(x, y, tileSize);
                    break;

                case TileRenderType.TexturedFloor:
                    DrawPixelArtFloor(x, y, tileSize);
                    break;

                case TileRenderType.Door:
                    DrawPixelArtDoor(x, y, tileSize);
                    break;

                case TileRenderType.Void:
                    SplashKit.FillRectangle(FillColor, x, y, tileSize, tileSize);
                    if ((x / tileSize + y / tileSize) % 2 == 0)
                    {
                        SplashKit.FillRectangle(SplashKit.RGBColor(20, 16, 36), x + 4, y + 4, tileSize - 8, tileSize - 8);
                    }
                    break;

                case TileRenderType.StandardFloor:
                default:
                    SplashKit.FillRectangle(FillColor, x, y, tileSize, tileSize);
                    break;
            }
        }

        private void DrawPixelArtWall(int x, int y, int tileSize)
        {
            Color baseColor = FillColor;

            byte rHigh = (byte)Math.Min(255, baseColor.R + 40);
            byte gHigh = (byte)Math.Min(255, baseColor.G + 90); 
            byte bHigh = (byte)Math.Min(255, baseColor.B + 95);
            Color pixelHighlight = SplashKit.RGBColor(rHigh, gHigh, bHigh);

            Color pixelShadow = SplashKit.RGBColor((byte)(baseColor.R * 0.3), (byte)(baseColor.G * 0.4), (byte)(baseColor.B * 0.6));
            Color outlineInk = SplashKit.RGBColor(24, 18, 48); 

            int pSize = 4; 

            SplashKit.FillRectangle(baseColor, x, y, tileSize, tileSize);
            SplashKit.FillRectangle(pixelHighlight, x + pSize, y + pSize, tileSize - (pSize * 2), pSize * 2);

            SplashKit.FillRectangle(outlineInk, x, y + (tileSize / 2), tileSize, pSize); 
            SplashKit.FillRectangle(outlineInk, x + (tileSize / 2), y, pSize, tileSize / 2); 
            SplashKit.FillRectangle(outlineInk, x + (tileSize / 4), y + (tileSize / 2), pSize, tileSize / 2);
            SplashKit.FillRectangle(outlineInk, x + (3 * tileSize / 4), y + (tileSize / 2), pSize, tileSize / 2);

            SplashKit.FillRectangle(pixelShadow, x + pSize, y + (tileSize / 2) - pSize, (tileSize / 2) - pSize, pSize);
            SplashKit.FillRectangle(pixelShadow, x + (tileSize / 2) + pSize, y + (tileSize / 2) - pSize, (tileSize / 2) - pSize, pSize);
            SplashKit.FillRectangle(pixelShadow, x + pSize, y + tileSize - pSize, tileSize - (pSize * 2), pSize);

            DrawingOptions lineOptions = SplashKit.OptionDefaults();
            for (int i = 0; i < pSize; i++)
            {
                SplashKit.DrawRectangle(outlineInk, x + i, y + i, tileSize - (i * 2), tileSize - (i * 2), lineOptions);
            }
        }

        private void DrawPixelArtFloor(int x, int y, int tileSize)
        {
            Color baseColor = FillColor;
            Color lightSpeck = SplashKit.RGBColor((byte)Math.Min(255, baseColor.R + 35), (byte)Math.Min(255, baseColor.G + 30), (byte)Math.Min(255, baseColor.B + 40));
            Color darkSpeck = SplashKit.RGBColor((byte)(baseColor.R * 0.75), (byte)(baseColor.G * 0.65), (byte)(baseColor.B * 0.75));
            Color jointColor = SplashKit.RGBColor((byte)(baseColor.R * 0.82), (byte)(baseColor.G * 0.7), (byte)(baseColor.B * 0.85));

            int pSize = 4;

            SplashKit.FillRectangle(baseColor, x, y, tileSize, tileSize);
            SplashKit.FillRectangle(jointColor, x, y + tileSize - pSize, tileSize, pSize); 
            SplashKit.FillRectangle(jointColor, x + tileSize - pSize, y, pSize, tileSize); 

            SplashKit.FillRectangle(lightSpeck, x + pSize, y + pSize, pSize, pSize);
            SplashKit.FillRectangle(lightSpeck, x + (pSize * 2), y + pSize, pSize, pSize);
            SplashKit.FillRectangle(lightSpeck, x + pSize, y + (pSize * 2), pSize, pSize);

            if (Name != null && Name.Contains("Var"))
            {
                SplashKit.FillRectangle(darkSpeck, x + 12, y + 8, pSize * 2, pSize);
                SplashKit.FillRectangle(darkSpeck, x + 16, y + 12, pSize, pSize * 3);
                SplashKit.FillRectangle(darkSpeck, x + 20, y + 20, pSize * 2, pSize);
                SplashKit.FillRectangle(lightSpeck, x + 20, y + 24, pSize, pSize); 
            }
            else
            {
                SplashKit.FillRectangle(darkSpeck, x + 24, y + 16, pSize, pSize);
                SplashKit.FillRectangle(darkSpeck, x + 12, y + 28, pSize, pSize);
            }
        }

        private void DrawPixelArtDoor(int x, int y, int tileSize)
        {
            Color neonEnergy = FillColor;   
            Color frameStone = BorderColor; 
            Color deepBg = SplashKit.RGBColor(15, 12, 32);
            int pSize = 4;

            DrawingOptions lineOptions = SplashKit.OptionDefaults();
            SplashKit.FillRectangle(frameStone, x, y, tileSize, tileSize);
            
            for (int i = 0; i < pSize; i++)
            {
                SplashKit.DrawRectangle(deepBg, x + i, y + i, tileSize - (i * 2), tileSize - (i * 2), lineOptions);
            }

            int inset = pSize * 2;
            SplashKit.FillRectangle(deepBg, x + inset, y + inset, tileSize - (inset * 2), tileSize - (inset * 2));

            if (!IsWalkable)
            {
                Color alertColor = SplashKit.RGBColor(255, 40, 80); 
                SplashKit.FillRectangle(alertColor, x + inset + pSize, y + inset, pSize, tileSize - (inset * 2));
                SplashKit.FillRectangle(alertColor, x + tileSize - inset - (pSize * 2), y + inset, pSize, tileSize - (inset * 2));
                SplashKit.FillRectangle(alertColor, x + inset, y + (tileSize / 2) - 2, tileSize - (inset * 2), pSize);
            }
            else
            {
                SplashKit.FillRectangle(neonEnergy, x + inset, y + inset, pSize, pSize * 2);
                SplashKit.FillRectangle(neonEnergy, x + tileSize - inset - pSize, y + inset, pSize, pSize * 2);
            }
        }
    }
}