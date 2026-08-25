using System;
using SplashKitSDK;

namespace BulletHell
{
    public abstract class Weapon : Item
    {
        public uint FireRateDelayMs { get; set; }

        public Weapon(string[] ids, string name, string desc, uint fireRateDelay) 
            : base(ids, name, desc)
        {
            FireRateDelayMs = fireRateDelay;
        }

        // Shared abstract drawing method every unique firearm must implement
        public abstract void RenderPixels(int x, int y, int pixelSize);
    }
}