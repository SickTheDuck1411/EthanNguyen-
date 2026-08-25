using System;
using System.Collections.Generic;

namespace BulletHell
{
    public class IdentifiableObject
    {
        private List<string> _identifiers;

        public IdentifiableObject(string[] idents) 
        {
            _identifiers = new List<string>();
            foreach (string id in idents)
            {
                _identifiers.Add(id.ToLower());
            }
        }

        public bool AreYou(string id)
        {
            return _identifiers.Contains(id.ToLower());
        }

        public string FirstId
        {
            get
            {
                if (_identifiers.Count > 0) return _identifiers[0];
                return "";
            }
        }
    }
}