using System;
using SplashKitSDK;

namespace BulletHell
{
    public class MovementController
    {
        private double _speed = 4.5;

        public void ProcessPlayerMovement(Player player, DungeonRoom map)
        {
            double nextX = player.X;
            double nextY = player.Y;

            // Gather standard movement vector states
            if (SplashKit.KeyDown(KeyCode.WKey) || SplashKit.KeyDown(KeyCode.UpKey))    nextY -= _speed;
            if (SplashKit.KeyDown(KeyCode.SKey) || SplashKit.KeyDown(KeyCode.DownKey))  nextY += _speed;
            if (SplashKit.KeyDown(KeyCode.AKey) || SplashKit.KeyDown(KeyCode.LeftKey))  nextX -= _speed;
            if (SplashKit.KeyDown(KeyCode.DKey) || SplashKit.KeyDown(KeyCode.RightKey)) nextX += _speed;

            // X-Axis Axis-Aligned Bounding Box (AABB) checking pass
            if (!map.IsColliding(nextX, player.Y, player.Width, player.Height))
            {
                player.X = nextX;
            }

            // Y-Axis Axis-Aligned Bounding Box (AABB) checking pass
            if (!map.IsColliding(player.X, nextY, player.Width, player.Height))
            {
                player.Y = nextY;
            }
        }
    }
}