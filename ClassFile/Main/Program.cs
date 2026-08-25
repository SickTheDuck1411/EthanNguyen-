using System;

namespace BulletHell
{
    public class Program
    {
        public static void Main()
        {
            // Instantiates our decoupled controller facade pattern framework
            GameEngine engine = new GameEngine();
            
            // Runs the internal game sequence processing systems loop
            engine.Run();
        }
    }
}