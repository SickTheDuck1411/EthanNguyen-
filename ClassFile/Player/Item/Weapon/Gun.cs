using System;
using SplashKitSDK;

namespace BulletHell
{
    public class Gun : Weapon
    {
        private readonly string[] _gunSprite = new string[20]
        {
            ".....XXXX...............",
            "....XllmmXXXXXXXXXXXX...",
            "XXXXXmllmmmmmmmmmmmmXlX.",
            "XllmXXmmmmmmmmmmmmmmmXXX",
            "XmmmXmXXXXXXXXXXXXXXXmX.",
            ".XXXXmmmmmmmmmmmmmmmmmXX",
            "...XXddmllllmmmmmmmmmmdX",
            "...XddddXXXXXXXXXXXXXXXX",
            "...XdddX..XddX..........",
            "...XddmX.XXdX...........",
            "...XdddX.XdX............",
            "...XdmdXXXX.............",
            "...XdddddX..............",
            "..XXdmddX...............",
            ".XdXddddX...............",
            ".XdddmdX................",
            "..XXdddX................",
            "...XdmdX................",
            "....XXXX................",
            "........................"
        };

        // Low shooting rate: 600ms cooldown
        public Gun() 
            : base(new string[] { "gun", "pistol" }, "Standard Pistol", "A semi-automatic sidearm.", 600)
        {
            Width = 24;
            Height = 20;
        }

        public override void Draw(double cameraX, double cameraY)
        {
            int screenX = (int)(X - cameraX);
            int screenY = (int)(Y - cameraY);
            RenderPixels(screenX, screenY, 2); 
        }

        public override void RenderPixels(int x, int y, int pixelSize)
        {
            Color outline = SplashKit.RGBColor(28, 26, 44);
            Color darkGray = SplashKit.RGBColor(55, 55, 58);
            Color midGray = SplashKit.RGBColor(82, 82, 85);
            Color lightGray = SplashKit.RGBColor(120, 120, 125);

            for (int r = 0; r < _gunSprite.Length; r++)
            {
                string row = _gunSprite[r];
                for (int c = 0; c < row.Length; c++)
                {
                    char pixelKey = row[c];
                    if (pixelKey == '.') continue;

                    Color pixelColor = outline;
                    if (pixelKey == 'd') pixelColor = darkGray;
                    if (pixelKey == 'm') pixelColor = midGray;
                    if (pixelKey == 'l') pixelColor = lightGray;

                    SplashKit.FillRectangle(pixelColor, x + (c * pixelSize), y + (r * pixelSize), pixelSize, pixelSize);
                }
            }
        }
    }
}