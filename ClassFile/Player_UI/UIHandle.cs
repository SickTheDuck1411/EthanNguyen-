using System;
using SplashKitSDK;

namespace BulletHell
{
    public class UIController
    {
        public void DrawStats(Player player, int windowWidth)
        {
            // Position settings
            int barWidth = 200;
            int barHeight = 20;
            int x = windowWidth - barWidth - 20; // Top-right alignment
            int y = 20;

            // 1. Draw Health Bar
            double healthPercent = (double)player.Health / player.MaxHealth;
            SplashKit.DrawText("HEALTH", Color.White, "Arial", 12, x, y - 15);
            SplashKit.FillRectangle(Color.DarkGray, x, y, barWidth, barHeight);
            SplashKit.FillRectangle(Color.Red, x, y, barWidth * healthPercent, barHeight);
            SplashKit.DrawRectangle(Color.White, x, y, barWidth, barHeight);

            // 2. Draw Ammo/Energy Bar
            double ammoPercent = (double)player.CurrentAmmo / player.MaxAmmo;
            SplashKit.DrawText("AMMO", Color.White, "Arial", 12, x, y + 35);
            SplashKit.FillRectangle(Color.DarkGray, x, y + 50, barWidth, barHeight);
            SplashKit.FillRectangle(Color.Cyan, x, y + 50, barWidth * ammoPercent, barHeight);
            SplashKit.DrawRectangle(Color.White, x, y + 50, barWidth, barHeight);
        }
    }
}