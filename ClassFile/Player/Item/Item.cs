using System;

namespace BulletHell
{
    public class Item : GameObject
    {
        public Item(string[] ids, string name, string desc) : base(ids, name, desc) 
        {
        }

        public virtual void ApplyStatBonus(BulletManager weaponSystem)
        {
            // Derived weapons/powerups override this to change fire rates, bullet speeds, etc.
        }

        public override void Draw(double cameraX, double cameraY)
        {
            // Can be used to draw the item sitting physically on the ground!
        }
    }
}