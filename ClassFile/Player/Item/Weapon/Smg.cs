using System;
using SplashKitSDK;

namespace BulletHell
{
    public class Smg : Weapon
    {
        // ✅ CUSTOM GRID: 12 rows, each exactly 34 characters long. 
        // Highly clean silhouette with an extended front barrel and drop magazine!
        // . = Transparent Space
        // X = Hard Charcoal Outline
        // m = Gunmetal Grey (Main Body / Receiver)
        // l = Steel Blue Highlight (Barrel & Upper Sight Line)
        // w = Tactical Stock / Grip Guard Accent
        private readonly string[] _smgSprite = new string[12]
        {
            "...................XXXXXXXXXXXX...", // Row 0: Rear Top Sight
            "....XXXXXXXXXXXXXXXllllllllllllX..", // Row 1: Upper Sight Line / Gas Tube
            "..XXwwwwwwwwwwwwmmmXllllllllllllXX", // Row 2: Barrel Run & Charging Handle
            "XXwwwwwwwwwwwwwwmmmmXXXXXXXXXXXXXXXX", // Row 3: Main Frame Receiver & Stock Core
            "XwwwwXXXXXXXXXXXmmmmmmmmmmmmmmmmmmX.", // Row 4: Barrel Handguard & Frame Split
            "XXXXX..........XmmmmmmmmmmmmmmmmmmX.", // Row 5: Ejection Port Line
            "...............XmmmmXXXXXXXXXXXXXX.", // Row 6: Trigger Guard Anchor
            "...............XmmmX...XmmmmX......", // Row 7: Pistol Grip & Magazine Tops
            "...............XwX....XmmmmX.......", // Row 8: Magazine Extension Curve
            "......................XmmmmX.......", // Row 9: Magazine Core
            ".....................XmmmmX........", // Row 10: Curved Mag Base Tip
            ".....................XXXXX........."  // Row 11: Magazine Basecap
        };

        // Automatic firing pace: 120ms cooldown between continuous streams
        public Smg() 
            : base(new string[] { "smg", "rifle", "automatic" }, "Tactical SMG", "A custom high-cadence automatic submachine gun.", 120)
        {
            Width = 34;
            Height = 12;
        }

        public override void Draw(double cameraX, double cameraY)
        {
            int screenX = (int)(X - cameraX);
            int screenY = (int)(Y - cameraY);
            RenderPixels(screenX, screenY, 2);
        }

        public override void RenderPixels(int x, int y, int pixelSize)
        {
            // Clean, punchy tactical palette that looks great on purple/dark tilemaps
            Color outline = SplashKit.RGBColor(18, 16, 24);         // Deep Shadow Ink
            Color gunmetal = SplashKit.RGBColor(72, 79, 89);        // Flat Metallic Grey
            Color steelBlue = SplashKit.RGBColor(135, 154, 171);    // Bright Metallic Highlights
            Color tacticalTan = SplashKit.RGBColor(189, 137, 91);   // Grip/Stock Frame Trim

            for (int r = 0; r < _smgSprite.Length; r++)
            {
                string row = _smgSprite[r];
                for (int c = 0; c < row.Length; c++)
                {
                    char key = row[c];
                    if (key == '.') continue; // Drop out instantly on empty canvas pixels

                    Color pixelColor = outline;
                    if (key == 'm') pixelColor = gunmetal;
                    if (key == 'l') pixelColor = steelBlue;
                    if (key == 'w') pixelColor = tacticalTan;

                    SplashKit.FillRectangle(
                        pixelColor, 
                        x + (c * pixelSize), 
                        y + (r * pixelSize), 
                        pixelSize, 
                        pixelSize
                    );
                }
            }
        }
    }
}