using SplashKitSDK;

namespace BulletHell
{
    public class MenuSystem
    {
        private int _menuSelection = 0;

        // Remove the enum definition from here!

        public void Draw()
        {
            SplashKit.DrawText("BULLET HELL DYNAMO", Color.White, "Arial", 50, 500, 200);
            SplashKit.DrawText("> PLAY", (_menuSelection == 0) ? Color.Yellow : Color.White, "Arial", 30, 600, 400);
            SplashKit.DrawText("> CREDITS", (_menuSelection == 1) ? Color.Yellow : Color.White, "Arial", 30, 600, 450);
        }

        public void HandleInput(ref GameEngine.GameState state)
        {
            if (SplashKit.KeyTyped(KeyCode.UpKey) || SplashKit.KeyTyped(KeyCode.DownKey))
                _menuSelection = 1 - _menuSelection;

            if (SplashKit.KeyTyped(KeyCode.ReturnKey))
            {
                if (_menuSelection == 0) state = GameEngine.GameState.Playing;
                else state = GameEngine.GameState.Credits;
            }
        }
        
    }
}