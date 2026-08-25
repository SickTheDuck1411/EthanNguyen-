using System;
using SplashKitSDK;

namespace BulletHell
{
    public class KoopaEnemy
    {
        public double X { get; set; }
        public double Y { get; set; }
        public int Width { get; } = 28;  
        public int Height { get; } = 42; 
        public int Health { get; set; } = 45;
        public bool IsAlive { get; set; } = true;
        public double Speed { get; } = 1.8;

        public KoopaEnemy(double spawnX, double spawnY)
        {
            X = spawnX;
            Y = spawnY;
        }

        private void FillPixelBlock(int screenX, int screenY, int localX, int localY, int width, int height, Color blockColor, int pSize)
        {
            SplashKit.FillRectangle(
                blockColor,
                screenX + (localX * pSize),
                screenY + (localY * pSize),
                width * pSize,
                height * pSize
            );
        }

        public void Update(Player targetPlayer, DungeonRoom map)
        {
            if (!IsAlive) return;

            // Simple direct vector tracking calculation
            double targetCenterX = targetPlayer.X + (targetPlayer.Width / 2.0);
            double targetCenterY = targetPlayer.Y + (targetPlayer.Height / 2.0);
            double selfCenterX = X + (Width / 2.0);
            double selfCenterY = Y + (Height / 2.0);

            double deltaX = targetCenterX - selfCenterX;
            double deltaY = targetCenterY - selfCenterY;
            double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

            if (distance > 4)
            {
                double moveX = (deltaX / distance) * Speed;
                double moveY = (deltaY / distance) * Speed;

                // Axis-separated room wall safety checking
                if (!map.IsColliding(X + moveX, Y, Width, Height)) X += moveX;
                if (!map.IsColliding(X, Y + moveY, Width, Height)) Y += moveY;
            }
        }

        public void Draw(double cameraX, double cameraY)
        {
            if (!IsAlive) return;

            int screenX = (int)(X - cameraX);
            int screenY = (int)(Y - cameraY);
            int pSize = 2; 

            Color ink = SplashKit.RGBColor(16, 12, 8);         
            Color eyeWhite = SplashKit.RGBColor(255, 255, 255); 
            Color skinBase = SplashKit.RGBColor(254, 222, 73);  
            Color skinShadow = SplashKit.RGBColor(241, 181, 46);
            Color shellLight = SplashKit.RGBColor(51, 185, 51); 
            Color shellDark = SplashKit.RGBColor(31, 115, 31);  
            Color chestBase = SplashKit.RGBColor(170, 112, 70); 
            Color chestDark = SplashKit.RGBColor(114, 73, 44);  

            // --- LAYER 1: HEAD & FACE ---
            FillPixelBlock(screenX, screenY, 4, 0, 8, 4, skinBase, pSize);
            FillPixelBlock(screenX, screenY, 3, 2, 10, 5, skinBase, pSize);
            FillPixelBlock(screenX, screenY, 2, 5, 11, 3, skinShadow, pSize);
            FillPixelBlock(screenX, screenY, 1, 6, 4, 2, skinShadow, pSize);
            FillPixelBlock(screenX, screenY, 6, 1, 4, 3, eyeWhite, pSize);
            FillPixelBlock(screenX, screenY, 7, 1, 1, 3, ink, pSize); 
            FillPixelBlock(screenX, screenY, 9, 1, 1, 3, ink, pSize); 

            // --- LAYER 2: BODY CHEST PLATES ---
            FillPixelBlock(screenX, screenY, 4, 8, 6, 7, chestBase, pSize);
            FillPixelBlock(screenX, screenY, 3, 10, 7, 4, chestBase, pSize);
            FillPixelBlock(screenX, screenY, 3, 12, 6, 3, chestDark, pSize); 

            // --- LAYER 3: BACK SHELL ---
            FillPixelBlock(screenX, screenY, 10, 8, 3, 8, shellLight, pSize);
            FillPixelBlock(screenX, screenY, 9, 9, 5, 5, shellLight, pSize);
            FillPixelBlock(screenX, screenY, 10, 12, 4, 3, shellDark, pSize); 

            // --- LAYER 4: LIMBS (ARMS & HANDS) ---
            FillPixelBlock(screenX, screenY, 1, 11, 2, 2, skinBase, pSize);  
            FillPixelBlock(screenX, screenY, 2, 12, 2, 2, skinShadow, pSize);

            // --- LAYER 5: LEGS & FEET ---
            FillPixelBlock(screenX, screenY, 4, 15, 3, 3, shellLight, pSize);
            FillPixelBlock(screenX, screenY, 4, 17, 3, 1, shellDark, pSize);
            FillPixelBlock(screenX, screenY, 8, 15, 3, 3, shellLight, pSize);
            FillPixelBlock(screenX, screenY, 8, 17, 3, 1, shellDark, pSize);
            FillPixelBlock(screenX, screenY, 3, 18, 5, 2, shellLight, pSize);  
            FillPixelBlock(screenX, screenY, 3, 19, 5, 1, shellDark, pSize);
            FillPixelBlock(screenX, screenY, 7, 18, 5, 2, shellLight, pSize);  
            FillPixelBlock(screenX, screenY, 7, 19, 5, 1, shellDark, pSize);

            // --- LAYER 6: OUTLINE ACCENTS ---
            FillPixelBlock(screenX, screenY, 5, 0, 6, 1, ink, pSize);   
            FillPixelBlock(screenX, screenY, 1, 6, 1, 1, ink, pSize);   
            FillPixelBlock(screenX, screenY, 3, 14, 8, 1, ink, pSize);  
            FillPixelBlock(screenX, screenY, 3, 20, 9, 1, ink, pSize);  
        }
    }
}