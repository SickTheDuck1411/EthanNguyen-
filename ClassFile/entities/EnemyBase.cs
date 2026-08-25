using System;
using SplashKitSDK;

namespace BulletHell
{
    public abstract class Enemy
    {
        // Vector positioning coordinates
        public double X { get; set; }
        public double Y { get; set; }
        
        // Dimensional footprint bounds for bounding-box collision detection
        public int Width { get; protected set; }
        public int Height { get; protected set; }
        
        // Structural health and state properties
        public int Health { get; protected set; }
        public int MaxHealth { get; protected set; }
        public double Speed { get; protected set; }
        public bool IsAlive { get; set; } = true;

        // Base constructor ensuring all enemies initialize with foundational properties
        public Enemy(double spawnX, double spawnY, int maxHealth, double speed)
        {
            X = spawnX;
            Y = spawnY;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Speed = speed;
        }

        // Concrete common logic: Any enemy type can cleanly receive damage the same way
        public virtual void TakeDamage(int amount)
        {
            if (!IsAlive) return;

            Health -= amount;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
                Console.WriteLine($"{GetType().Name} has been fully eliminated.");
            }
        }

        // Protected pixel filling tool matching your standard structural styling
        protected void FillPixelBlock(int screenX, int screenY, int localX, int localY, int width, int height, Color blockColor, int pSize)
        {
            SplashKit.FillRectangle(
                blockColor,
                screenX + (localX * pSize),
                screenY + (localY * pSize),
                width * pSize,
                height * pSize
            );
        }

        // Abstract Methods: Mandatory custom functionality every single subclass MUST implement
        public abstract void Update(Player targetPlayer, DungeonRoom map);
        public abstract void Draw(double cameraX, double cameraY);
    }
}