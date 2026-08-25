using System;
using SplashKitSDK;

namespace BulletHell
{
    public class Sakuya : BossBase
    {
        private uint _lastFireTime = 0;
        private readonly uint _fireCooldown = 500;
        private readonly Random _rng = new Random();

        // Pass the initial parameters up to BossBase
        public Sakuya(double spawnX, double spawnY) 
            : base(spawnX, spawnY, 5000, 1.2, "SakuyaBoss")
        {
            // Set dimensions for hitbox logic
            Width = 128;
            Height = 128;
            
            // Load the sprite using the method from BossBase
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "images", "sakuya.png");
            LoadSprite("SakuyaBoss", path);
        }

        public override void Update(Player targetPlayer, BulletManager bulletManager)
        {
            if (!IsAlive) return;

            // Simple movement logic
            X += _rng.Next(-1, 2);
            Y += _rng.Next(-1, 2);

            // Shooting logic
            uint currentTime = SplashKit.TimerTicks("GameTimer");
            if (currentTime - _lastFireTime >= _fireCooldown)
            {
                // Use Width/Height from BossBase
                double bossCenterX = X + (Width / 2.0);
                double bossCenterY = Y + (Height / 2.0);

                double playerCenterX = targetPlayer.X + (targetPlayer.Width / 2.0);
                double playerCenterY = targetPlayer.Y + (targetPlayer.Height / 2.0);

                bulletManager.FireBullet(bossCenterX, bossCenterY, playerCenterX, playerCenterY, 5.0, Color.Cyan);
                _lastFireTime = currentTime;
            }
        }
    }
}