using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace BulletHell
{
    public class BulletManager
    {
        private readonly List<Bullet> _bullets = new List<Bullet>();

       
        public List<Bullet> ActiveBullets => _bullets;

        // Cooldown timer configurations to govern firing rates safely
        private uint _lastShotTime = 0;

        public void ProcessFiring(Player player, double playerCenterX, double playerCenterY, double cameraX, double cameraY)
        {
            // 1. Guard clause: If the player has no weapon in hand, don't fire anything
            if (player.EquippedWeapon == null) return;

            // 2. Extract the fire rate delay directly from your custom weapon script
            uint currentCooldownDelay = player.EquippedWeapon.FireRateDelayMs;
            uint currentTime = SplashKit.TimerTicks("GameTimer");

            // 3. Evaluate mouse click and cooldown timer constraints
            if (SplashKit.MouseDown(MouseButton.LeftButton) && (currentTime - _lastShotTime >= currentCooldownDelay))
            {
                // Convert screen-space mouse coordinates back into absolute world-space coordinates
                double mouseWorldX = SplashKit.MouseX() + cameraX;
                double mouseWorldY = SplashKit.MouseY() + cameraY;

                // Instantiate an electrical hot pink plasma pellet matching the layout styling
                Color neonPinkPellet = SplashKit.RGBColor(255, 60, 130);
                Bullet newBullet = new Bullet(playerCenterX, playerCenterY, mouseWorldX, mouseWorldY, 9.0, neonPinkPellet);

                _bullets.Add(newBullet);

                // Update the timestamp anchor to current time to reset the countdown window
                _lastShotTime = currentTime;
            }
        }

        public void Update(DungeonRoom map)
        {
            // Batch update all active projectiles
            // Note: Changed to a standard for loop or explicit iteration to prevent potential modification exceptions
            for (int i = 0; i < _bullets.Count; i++)
            {
                _bullets[i].Update(map);
            }

            // Remove dead bullets from the active execution list (hit walls or targets)
            _bullets.RemoveAll(b => !b.IsActive);
        }

        public void Draw(double cameraX, double cameraY)
        {
            for (int i = 0; i < _bullets.Count; i++)
            {
                _bullets[i].Draw(cameraX, cameraY);
            }
        }

        // ✅ CLEAN INTERACTION PIPELINE (Encapsulated alternative option)
        public void CheckCollisionsAgainst(List<KoopaEnemy> enemies)
        {
            // Calls our combat system using its internal private bullet list directly
            CombatSystem.ResolveBulletCollisions(_bullets, enemies);
        }
        public void ResetCooldowns()
        {
            // Synchronize the last shot time to the current timer
            // so the very first click is always accepted.
            _lastShotTime = SplashKit.TimerTicks("GameTimer");
        }
        
        public void FireBullet(double startX, double startY, double targetX, double targetY, double speed, Color bulletColor)
        {
            Bullet newBullet = new Bullet(startX, startY, targetX, targetY, speed, bulletColor);
            _bullets.Add(newBullet);
        }
    }
}