using System;
using System.IO;
using System.Collections.Generic;
using SplashKitSDK;

namespace BulletHell
{
    public class Player : GameObject
    {
        private InventorySpace _inventory;
        // private Location _location; // Ready to link to DungeonRooms later!

        // Polmorphically tracks whichever abstract Weapon is active up front
        public Weapon EquippedWeapon { get; set; }
        // public int Health { get; set; } = 100;
        public int MaxHealth { get; } = 100;

        public int CurrentAmmo { get; set; } = 50;
        public int MaxAmmo { get; } = 50;
        private int _currentHealth = 100;
        public Player(string name, string desc, double startX, double startY)
            : base(new string[] { "me", "inventory", "player" }, name, desc)
        {
            _inventory = new InventorySpace();
            X = startX;
            Y = startY;
            Width = 32;
            Height = 36;

            // Instantiate your weapon arsenal
            Gun startingPistol = new Gun();
            Smg startingSmg = new Smg();

            // Store weapons inside the inventory space container
            _inventory.PutItem(startingPistol);
            _inventory.PutItem(startingSmg);

            // Set default active choice
            EquippedWeapon = startingPistol;
        }

        public InventorySpace Inventory => _inventory;

        public GameObject Locate(string id)
        {
            // 1. Check if the text identifier targets the player itself
            if (AreYou(id))
            {
                return this;
            }

            // 2. Check internal inventory pockets
            GameObject item = _inventory.Fetch(id);
            if (item != null)
            {
                return item;
            }

            return null;
        }
        public int Health
        {
            get { return _currentHealth; }
        }
        public override string FullDescription =>
            $"You are {Name}, {base.FullDescription}\nYou are carrying: {_inventory.ItemList}";

        // --- Dynamic Gun Cycle Mechanic ---
        public void SwitchWeapon()
        {
            // Gather all entities in inventory that fall under the Weapon umbrella group
            List<Weapon> availableWeapons = new List<Weapon>();

            // ✅ FIXED: Changed from _inventory._items to _inventory.Items
            foreach (Item item in _inventory.Items)
            {
                if (item is Weapon weapon)
                {
                    availableWeapons.Add(weapon);
                }
            }

            if (availableWeapons.Count <= 1) return; // Can't swap if we don't have multiple guns

            // Locate our current index and move cleanly to the next sequence item slot
            int currentIndex = availableWeapons.IndexOf(EquippedWeapon);
            int nextIndex = (currentIndex + 1) % availableWeapons.Count;

            EquippedWeapon = availableWeapons[nextIndex];
            Console.WriteLine($"Switched weapon to: {EquippedWeapon.Name}");
        }

        // --- Render the Pixel-Art character sprite matching your upload image ---
        public override void Draw(double cameraX, double cameraY)
        {
            int screenX = (int)(X - cameraX);
            int screenY = (int)(Y - cameraY);
            int pSize = 2; // Each raw sprite pixel blown up to a clean 2x2 grid unit

            // Palette mapped directly from your sprite asset sheet
            Color ink = SplashKit.RGBColor(28, 26, 44);
            Color hairBase = SplashKit.RGBColor(106, 78, 66);
            Color hairHigh = SplashKit.RGBColor(141, 109, 93);
            Color skinBase = SplashKit.RGBColor(249, 203, 181);
            Color skinShadow = SplashKit.RGBColor(224, 166, 142);
            Color eyeColor = SplashKit.RGBColor(28, 26, 44);
            Color shirtBase = SplashKit.RGBColor(211, 69, 53);
            Color shirtDark = SplashKit.RGBColor(153, 44, 46);
            Color pants = SplashKit.RGBColor(105, 187, 182);
            Color hands = SplashKit.RGBColor(249, 203, 181);

            // --- LAYER 1: Hair ---
            FillPixelBlock(screenX, screenY, 4, 0, 7, 2, hairBase, pSize);
            FillPixelBlock(screenX, screenY, 3, 2, 9, 2, hairBase, pSize);
            FillPixelBlock(screenX, screenY, 11, 2, 2, 2, hairHigh, pSize);
            FillPixelBlock(screenX, screenY, 2, 4, 3, 4, hairBase, pSize);

            // --- LAYER 2: Face ---
            FillPixelBlock(screenX, screenY, 5, 4, 9, 5, skinBase, pSize);
            FillPixelBlock(screenX, screenY, 12, 5, 2, 4, skinShadow, pSize);
            FillPixelBlock(screenX, screenY, 2, 8, 3, 1, skinShadow, pSize);

            // Eyes
            FillPixelBlock(screenX, screenY, 6, 6, 1, 2, eyeColor, pSize);
            FillPixelBlock(screenX, screenY, 10, 6, 1, 2, eyeColor, pSize);

            // --- LAYER 3: Torso & Arms ---
            FillPixelBlock(screenX, screenY, 2, 10, 12, 4, shirtBase, pSize);
            FillPixelBlock(screenX, screenY, 1, 11, 2, 3, shirtDark, pSize);
            FillPixelBlock(screenX, screenY, 1, 14, 2, 1, hands, pSize);
            FillPixelBlock(screenX, screenY, 13, 14, 2, 1, hands, pSize);

            // --- LAYER 4: Legs/Pants ---
            FillPixelBlock(screenX, screenY, 3, 14, 10, 2, pants, pSize);
            FillPixelBlock(screenX, screenY, 3, 16, 3, 2, pants, pSize);
            FillPixelBlock(screenX, screenY, 10, 16, 3, 2, pants, pSize);

            // --- LAYER 5: Equipped Weapon Attachment ---
            if (EquippedWeapon != null)
            {
                int handAnchorX = screenX + (13 * pSize);
                int handAnchorY = screenY + (11 * pSize);
                if (EquippedWeapon is Smg)
                {
                    // Offset the AK-47 slightly to the left (-22) so the player's hand grips the middle handle, not the buttstock!
                    EquippedWeapon.RenderPixels(handAnchorX - 22, handAnchorY - 6, 1);
                }
                else
                {
                    // Default pistol rendering position
                    EquippedWeapon.RenderPixels(handAnchorX, handAnchorY, 1);
                }
                // ✅ Call updated polymorphic layout method
                // EquippedWeapon.RenderPixels(handAnchorX, handAnchorY, 1);
            }
        }

        private void FillPixelBlock(int bx, int by, int px, int py, int pw, int ph, Color c, int pSize)
        {
            SplashKit.FillRectangle(c, bx + (px * pSize), by + (py * pSize), pw * pSize, ph * pSize);
        }
        public void TakeDamage(int damage)
        {
            // Subtract from health, trigger a hit animation/sound
            _currentHealth -= damage;
            Console.WriteLine($"Player hit! HP: {_currentHealth}");
            if (_currentHealth <= 0)
            {
                Console.WriteLine("Game Over!");
            }
        }
        // Add this to your Player.cs
        public Rectangle Hitbox 
        {
            get 
            {
                return SplashKit.RectangleFrom(X, Y, Width, Height);
            }
        }
    }
}