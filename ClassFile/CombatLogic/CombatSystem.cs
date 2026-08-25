using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace BulletHell
{
    public static class CombatSystem
    {
        // ✅ Changed parameter to accept your working KoopaEnemy list directly
        public static void ResolveBulletCollisions(List<Bullet> activeBullets, List<KoopaEnemy> spawnedEnemies)
        {
            for (int b = 0; b < activeBullets.Count; b++)
            {
                Bullet bullet = activeBullets[b];
                if (!bullet.IsActive) continue;

                Rectangle bulletBox = SplashKit.RectangleFrom(bullet.X, bullet.Y, bullet.Size, bullet.Size);

                for (int e = 0; e < spawnedEnemies.Count; e++)
                {
                    KoopaEnemy enemy = spawnedEnemies[e];
                    if (!enemy.IsAlive) continue;

                    // ✅ Generates the rectangle bounding box directly from the enemy properties
                    Rectangle enemyBox = SplashKit.RectangleFrom(enemy.X, enemy.Y, enemy.Width, enemy.Height);

                    // AABB Check: Do the two rectangles intersect?
                    if (SplashKit.RectanglesIntersect(bulletBox, enemyBox))
                    {
                        // 1. Inflict damage to the enemy
                        enemy.Health -= 15;
                        if (enemy.Health <= 0)
                        {
                            enemy.Health = 0;
                            enemy.IsAlive = false;
                            Console.WriteLine("Koopa Enemy has been eliminated!");
                        }

                        // 2. Kill the bullet pellet
                        bullet.IsActive = false;

                        break;
                    }
                }
            }
        }
        public static void ResolveBossCollision(List<Bullet> activeBullets, BossBase boss)
        {
            if (!boss.IsAlive) return;

            foreach (Bullet bullet in activeBullets)
            {
                if (!bullet.IsActive) continue;

                Rectangle bulletBox = SplashKit.RectangleFrom(bullet.X, bullet.Y, bullet.Size, bullet.Size);

                // Use the boss's Hitbox property we defined earlier
                if (SplashKit.RectanglesIntersect(bulletBox, boss.Hitbox))
                {
                    boss.TakeDamage(25);
                    bullet.IsActive = false;
                }
            }
        }
        public static void ResolvePlayerDamage(List<Bullet> bossBullets, Player player)
        {
            foreach (Bullet bullet in bossBullets)
            {
                if (!bullet.IsActive) continue;

                // Check intersection between boss bullets and player hitbox
                if (SplashKit.RectanglesIntersect(bullet.Hitbox, player.Hitbox))
                {
                    player.TakeDamage(10); // Inflict 10 damage to player
                    bullet.IsActive = false; // Destroy the bullet upon impact
                }
            }
        }
    }
}