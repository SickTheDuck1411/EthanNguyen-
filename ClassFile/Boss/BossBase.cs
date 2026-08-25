using System;
using SplashKitSDK;

namespace BulletHell
{
    public abstract class BossBase
    {
        // Positional Coordinates & Hitbox Dimensions
        public double X { get; protected set; }
        public double Y { get; protected set; }
        public int Width { get; protected set; } = 32;
        public int Height { get; protected set; } = 32;

        // Shared Combat Attributes
        public int MaxHP { get; protected set; }
        public int CurrentHP { get; protected set; }
        public bool IsAlive { get; set; } = true;
        public double Speed { get; protected set; }

        // AI Logic Timers
        protected double MoveTimer { get; set; } = 0;
        protected uint LastFireTime { get; set; } = 0;
        protected uint FireCooldownMs { get; set; } = 800;

        // protected readonly Bitmap Sprite;
        protected readonly Random Rng;

        protected Bitmap Sprite { get; set; } // Make setter public or protected

        public BossBase(double spawnX, double spawnY, int maxHp, double speed, string spriteId)
        {
            X = spawnX;
            Y = spawnY;
            MaxHP = maxHp;
            CurrentHP = maxHp;
            Speed = speed;
            Rng = new Random();
            // Do NOT load the bitmap here.
        }

        public void LoadSprite(string id, string filename)
        {
            Sprite = SplashKit.LoadBitmap(id, filename);
        }


        public abstract void Update(Player targetPlayer, BulletManager bossWeaponSystem);

     
        public virtual void TakeDamage(int damageAmount)
        {
            if (!IsAlive) return;

            CurrentHP -= damageAmount;
            Console.WriteLine($"💥 Boss hit! Health remaining: {CurrentHP}/{MaxHP}");

            if (CurrentHP <= 0)
            {
                CurrentHP = 0;
                IsAlive = false;
                Console.WriteLine("💀 Boss Defeated!");
            }
        }
        public Rectangle Hitbox
        {
            get 
            {
                // Centers the hitbox on X, Y
                return SplashKit.RectangleFrom(X - (Width / 2.0), Y - (Height / 2.0), Width, Height);
            }
        }
            public virtual void Draw(double cameraX, double cameraY)
        {
            // Fetch the asset directly from the global registry by its ID
            Bitmap activeSprite = SplashKit.BitmapNamed("SakuyaBoss");

            if (!IsAlive || activeSprite == null) return;

            double renderX = X - cameraX;
            double renderY = Y - cameraY;

            // Use the activeSprite we just fetched
            double scaleX = (double)Width / activeSprite.Width;
            double scaleY = (double)Height / activeSprite.Height;
            DrawingOptions options = SplashKit.OptionScaleBmp(scaleX, scaleY);

            SplashKit.DrawBitmap(activeSprite, renderX, renderY, options);
        }
    }
}