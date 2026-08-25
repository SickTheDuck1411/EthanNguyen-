using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace BulletHell
{
    public class GameEngine
    {
        // Viewport and Window Dimensions
        private readonly int _windowWidth;
        private readonly int _windowHeight;
        private readonly Window _gameWindow;

        // Core Architectural Systems
        private readonly DungeonRoom _worldMap;
        private readonly BulletManager _playerWeaponSystem;
        private readonly MovementController _movementController;
        private readonly Player _player;
        private readonly Minimap _hudMinimap;
        private readonly UIController _uiController;

        // Entity Collections & Tracking States
        private readonly List<KoopaEnemy> _roomEnemies;
        private bool _hasSpawnedAmbush;
        private double _cameraX;
        private double _cameraY;

        // 🎵 Audio Resources
        private readonly SoundEffect _mainTheme;
        private readonly SoundEffect _ambushSound;
        private readonly SoundEffect _shootSound;
        private readonly SoundEffect _hitSound;
        public enum GameState { Menu, Playing, Credits }
        private GameState _currentState;
        private readonly MenuSystem _menu;

        // Boss Architecture Fields
        private Sakuya _sakuyaBoss;
        private readonly BulletManager _bossWeaponSystem; // Separate system prevents friendly fire

        public GameEngine()
        {
            // 1. Initialize Window Frame & System Clocks
            _windowWidth = 1440;
            _windowHeight = 880;
            _gameWindow = new Window("Complete Multi-Biome 8bit Sandbox", _windowWidth, _windowHeight);

            // Menu Setup
            _menu = new MenuSystem();
            _currentState = GameState.Menu;

            // SplashKit native timer setup
            SplashKit.CreateTimer("GameTimer");
            SplashKit.StartTimer("GameTimer");

            // 2. Instantiate Decoupled Processing Systems
            _worldMap = new DungeonRoom();
            _playerWeaponSystem = new BulletManager();
            _bossWeaponSystem = new BulletManager(); // Initialize Boss Weapon System
            _movementController = new MovementController();
            _hudMinimap = new Minimap(20, 55, 2);
            _uiController = new UIController();

            // 3. Initialize Player Entities
            double spawnPlayerX = 48 * DungeonRoom.TILE_SIZE;
            double spawnPlayerY = 78 * DungeonRoom.TILE_SIZE;
            _player = new Player("Tuyen", "a powerful cyber-mage navigating polymorphic dungeon grids.", spawnPlayerX, spawnPlayerY);

            // 4. Load Synced Sound Resources from Assets Path
            _mainTheme = new SoundEffect("FloweringNight", "Resources/Sound/Flowering_Night.mp3");
            _ambushSound = new SoundEffect("AmbushAlarm", "Resources/Sound/AmbushSound.wav");
            _shootSound = new SoundEffect("LaserShoot", "Resources/Sound/LaserSound.wav");
            _hitSound = new SoundEffect("EnemyHit", "Resources/Sound/HitSound.wav");

            // 5. Fire Up Background Audio Track Immediately (-1 sets infinite loops)
            _mainTheme.Play(-1);

            // 6. Set Initial Runtime State Parameters
            _roomEnemies = new List<KoopaEnemy>();
            _hasSpawnedAmbush = false;
            _cameraX = 0;
            _cameraY = 0;

            // =================================================================
            // 🚨 TRUE BOSS ROOM PLACEMENT
            // =================================================================
            _sakuyaBoss = new Sakuya(92 * DungeonRoom.TILE_SIZE, 42 * DungeonRoom.TILE_SIZE);
        }

        public void Run()
        {
            while (!_gameWindow.CloseRequested)
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen(Color.RGBColor(12, 10, 24));

                switch (_currentState)
                {
                    case GameState.Menu:
                        _menu.Draw();
                        _menu.HandleInput(ref _currentState);

                        if (_currentState == GameState.Playing)
                        {
                            _playerWeaponSystem.ResetCooldowns();
                            _bossWeaponSystem.ResetCooldowns();
                        }
                        break;

                    case GameState.Playing:
                        HandleInput();
                        UpdateStates();
                        CalculateCamera();
                        RenderPass();
                        break;

                    case GameState.Credits:
                        SplashKit.DrawText("CREDITS", Color.White, "Arial", 30, 600, 200);
                        if (SplashKit.KeyTyped(KeyCode.EscapeKey)) _currentState = GameState.Menu;
                        break;
                }

                SplashKit.RefreshScreen(60);
            }
            _gameWindow.Close();
        }

        private void HandleInput()
        {
            _movementController.ProcessPlayerMovement(_player, _worldMap);

            if (SplashKit.KeyTyped(KeyCode.QKey))
            {
                _player.SwitchWeapon();
            }

            double pCenterX = _player.X + (_player.Width / 2.0);
            double pCenterY = _player.Y + (_player.Height / 2.0);

            _playerWeaponSystem.ProcessFiring(_player, pCenterX, pCenterY, _cameraX, _cameraY);

            if (SplashKit.MouseDown(MouseButton.LeftButton))
            {
                _shootSound.Play();
            }

            if (SplashKit.KeyTyped(KeyCode.Num1Key)) _worldMap.CombatZone.UnlockRoom(_worldMap);
            if (SplashKit.KeyTyped(KeyCode.Num2Key)) _worldMap.CombatZone.LockRoom(_worldMap);
        }

        private void UpdateStates()
        {
            // 1. Basic World & Player Bullet Updates
            _worldMap.Update(_player);
            _playerWeaponSystem.Update(_worldMap);

            // 2. Run Sakuya's AI calculations and target tracking fire loop
            if (_sakuyaBoss != null && _sakuyaBoss.IsAlive)
            {
                _sakuyaBoss.Update(_player, _bossWeaponSystem);
            }

            // 3. Progress the physics/movement vectors of her active projectiles
            _bossWeaponSystem.Update(_worldMap);

            // 4. Run central collision checks via CombatSystem Matrix
            CombatSystem.ResolveBulletCollisions(_playerWeaponSystem.ActiveBullets, _roomEnemies);
            
            if (_sakuyaBoss != null)
            {
                CombatSystem.ResolveBossCollision(_playerWeaponSystem.ActiveBullets, _sakuyaBoss);
            }
            
            CombatSystem.ResolvePlayerDamage(_bossWeaponSystem.ActiveBullets, _player);

            // 5. Evaluate dynamic zone traps (Ambush Room)
            int playerTileX = (int)(_player.X / DungeonRoom.TILE_SIZE);
            int playerTileY = (int)(_player.Y / DungeonRoom.TILE_SIZE);

            if (!_hasSpawnedAmbush)
            {
                if (playerTileX >= 45 && playerTileX <= 75 && playerTileY >= 36 && playerTileY <= 64)
                {
                    Console.WriteLine("🚨 AMBUSH! Arena entrance locked down! 🚨");
                    _ambushSound.Play();

                    _roomEnemies.Add(new KoopaEnemy(48 * DungeonRoom.TILE_SIZE, 42 * DungeonRoom.TILE_SIZE));
                    _roomEnemies.Add(new KoopaEnemy(56 * DungeonRoom.TILE_SIZE, 50 * DungeonRoom.TILE_SIZE));
                    _roomEnemies.Add(new KoopaEnemy(64 * DungeonRoom.TILE_SIZE, 45 * DungeonRoom.TILE_SIZE));

                    _hasSpawnedAmbush = true;
                }
            }

            // 6. Process normal enemy AI tracking and list pruning
            for (int i = _roomEnemies.Count - 1; i >= 0; i--)
            {
                if (_roomEnemies[i].IsAlive)
                {
                    _roomEnemies[i].Update(_player, _worldMap);
                }
                else
                {
                    _roomEnemies.RemoveAt(i);
                    _hitSound.Play();
                }
            }

            if (_worldMap.CombatZone.IsLockedDown && _roomEnemies.Count == 0)
            {
                Console.WriteLine("✨ Victory! Room clear. Opening dungeon exits... ✨");
                _worldMap.CombatZone.UnlockRoom(_worldMap);
            }
        }

        private void CalculateCamera()
        {
            double targetCamX = (_player.X + _player.Width / 2.0) - (_windowWidth / 2.0);
            double targetCamY = (_player.Y + _player.Height / 2.0) - (_windowHeight / 2.0);
            _cameraX = Math.Max(0, Math.Min(targetCamX, _worldMap.PixelWidth - _windowWidth));
            _cameraY = Math.Max(0, Math.Min(targetCamY, _worldMap.PixelHeight - _windowHeight));
        }

        private void RenderPass()
        {
            // LAYER 1: Backgrounds
            _worldMap.Draw(_cameraX, _cameraY);

            // LAYER 2: Entities (Boss and Enemies together)
            if (_sakuyaBoss != null && _sakuyaBoss.IsAlive)
            {
                _sakuyaBoss.Draw(_cameraX, _cameraY);
                
                // Optional: Debug red hitbox visualization box removed/left as tiny center indicator
                SplashKit.FillRectangle(Color.Red, _sakuyaBoss.X - _cameraX, _sakuyaBoss.Y - _cameraY, 128, 128);
            }

            for (int i = 0; i < _roomEnemies.Count; i++)
            {
                if (_roomEnemies[i].IsAlive)
                {
                    _roomEnemies[i].Draw(_cameraX, _cameraY);
                }
            }

            // Draw Player
            _player.Draw(_cameraX, _cameraY);

            // LAYER 3: Projectiles
            _playerWeaponSystem.Draw(_cameraX, _cameraY);
            _bossWeaponSystem.Draw(_cameraX, _cameraY);

            // LAYER 4: UI/HUD
            _hudMinimap.Draw(_worldMap, _player);
            _uiController.DrawStats(_player, _windowWidth);
        }
    }
}