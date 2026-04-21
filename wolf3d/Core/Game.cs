using System;
using Raylib_cs;
using wolf3d.World;
using wolf3d.Entities;
using wolf3d.Rendering;

namespace wolf3d.Core
{
    public class Game
    {
        private Map _map;
        private Player _player;
        private Renderer _renderer;

        public Game()
        {
            _map = new Map();
            _player = new Player { X = 1.5, Y = 1.5, Angle = 0 }; 
        }

        public void Start()
        {
            Raylib.InitWindow(800, 600, "Wolf 3D");
            Raylib.SetTargetFPS(60);
            
            _renderer = new Renderer(800, 600);

            while (!Raylib.WindowShouldClose())
            {
                Update();

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                
                _renderer.Render(_player, _map);
                
                Raylib.EndDrawing();
            }

            _renderer.Unload();
            Raylib.CloseWindow();
        }

        private void Update()
        {
            float dt = Raylib.GetFrameTime();

            if (Raylib.IsKeyDown(KeyboardKey.W)) _player.Move(1, _map, dt);
            if (Raylib.IsKeyDown(KeyboardKey.S)) _player.Move(-1, _map, dt);
            if (Raylib.IsKeyDown(KeyboardKey.A)) _player.Rotate(-1, dt);
            if (Raylib.IsKeyDown(KeyboardKey.D)) _player.Rotate(1, dt);

            if (Raylib.IsKeyPressed(KeyboardKey.Space))
            {
                _player.Interact(_map);
            }
        }
    }
}