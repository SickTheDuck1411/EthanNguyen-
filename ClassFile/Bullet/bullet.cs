using System;
using SplashKitSDK;

namespace BulletHell
{
    public class Bullet
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        public int Size { get; } = 8; // Crisp 8x8 pixel projectile block
        public bool IsActive { get; set; } = true;

        private double _velocityX;
        private double _velocityY;
        private Color _color;

        public Bullet(double startX, double startY, double targetX, double targetY, double speed, Color bulletColor)
        {
            X = startX - (Size / 2.0);
            Y = startY - (Size / 2.0);
            _color = bulletColor;

            // 1. Calculate direction vector from player center to mouse click point
            double deltaX = targetX - startX;
            double deltaY = targetY - startY;
            double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

            // 2. Normalize and apply speed velocity components (prevent division by zero)
            if (distance > 0)
            {
                _velocityX = (deltaX / distance) * speed;
                _velocityY = (deltaY / distance) * speed;
            }
            else
            {
                _velocityX = 0;
                _velocityY = -speed; // Default straight up if clicked exactly on player center
            }
        }

        public void Update(DungeonRoom map)
        {
            if (!IsActive) return;

            // Advance position vectors linearly
            X += _velocityX;
            Y += _velocityY;

            // AABB structural collision check pass against the tile map array
            if (map.IsColliding(X, Y, Size, Size))
            {
                IsActive = false;
            }
        }
        public Rectangle Hitbox 
        {
            get 
            {
                // Returns a 6x6 area centered on the bullet's current position
                return SplashKit.RectangleFrom(X - 3, Y - 3, 6, 6);
            }
        }
        public void Draw(double cameraX, double cameraY)
        {
            if (!IsActive) return;

            // Map global physics variables directly into screenspace view coordinates
            int screenX = (int)(X - cameraX);
            int screenY = (int)(Y - cameraY);

            // =================================================================
            // 🌟 UPGRADED: TRIPLE-LAYER ARCADE NEON GLOW PASS
            // =================================================================
            
            // LAYER 1: Translucent Outer Neon Aura (Gives a blooming effect)
            // Creates an expanded 12x12 container using a 30% alpha opacity tint
            Color glowAura = SplashKit.RGBAColor(_color.R, _color.G, _color.B, 80);
            SplashKit.FillRectangle(glowAura, screenX - 2, screenY - 2, Size + 4, Size + 4);

            // LAYER 2: Primary Solid Energy Core
            // The standard 8x8 hot-pink plasma body layer
            SplashKit.FillRectangle(_color, screenX, screenY, Size, Size);
            
            // LAYER 3: Pure Intense White Center
            // Blown out 4x4 inner core to create a high-contrast emissive look
            SplashKit.FillRectangle(Color.White, screenX + 2, screenY + 2, Size - 4, Size - 4);
        }
    }
}