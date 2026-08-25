using System;
using System.Collections.Generic;
using System.IO;
using SplashKitSDK;

namespace BulletHell
{
    public abstract class GameObject : IdentifiableObject
    {
        private readonly List<string> _identifiers = new List<string>();
        private string _name;
        private string _description;

        // --- New 2D Physics Vector Extensions ---
        public double X { get; set; }
        public double Y { get; set; }
        public int Width { get; protected set; } = 32;
        public int Height { get; protected set; } = 36;

        public GameObject(string[] ids, string name, string desc) : base(ids)
        {
            _name = name;
            _description = desc;
            foreach (string id in ids)
            {
                _identifiers.Add(id.ToLower());
            }
        }

        public string Name => _name;
        public string ShortDescription => _name;
        public virtual string FullDescription => _description;

        public new bool AreYou(string id)
        {
            return _identifiers.Contains(id.ToLower());
        }

        // --- Real-time Graphical Loop Extensions ---
        public abstract void Draw(double cameraX, double cameraY);
    }
}