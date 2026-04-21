using System;
using System.Data;
using System.Threading;
using wolf3d.World;
using wolf3d.Entities;
using wolf3d.Rendering;
using Raylib_cs;

namespace wolf3d.Core;

public class Game
{
    private bool _isRunning;
    private Map _map;
    private Player _player;
    private Renderer _renderer;

    public Game()
    {
        _map = new Map();
        _player = new Player {X = 2.5, Y = 2.5, Angle = 0};
        _renderer = new Renderer(800, 600);
    }

    public void Start()
    {
        Raylib.InitWindow(800, 600, "Wolf3D Game");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Update();
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            
            _renderer.Render(_player, _map);
            Raylib.EndDrawing();
        }
        
        Raylib.EndDrawing();
    }

    private void GameLoop()
    {
        while (_isRunning)
        {
            Update();
            _renderer.Render(_player, _map);
            
            Thread.Sleep(16);
        }
    }

    private void Update()
    {
        float dt = Raylib.GetFrameTime();
        
        if (Raylib.IsKeyDown(KeyboardKey.W)) _player.Move(1, _map, dt);
        if (Raylib.IsKeyDown(KeyboardKey.S)) _player.Move(-1, _map, dt);
        if (Raylib.IsKeyDown(KeyboardKey.A)) _player.Rotate(-1, dt);
        if (Raylib.IsKeyDown(KeyboardKey.D)|| Raylib.IsKeyDown(KeyboardKey.E)) _player.Rotate(1, dt);
    }

    private void Render()
    {
        Console.SetCursorPosition(0, 0);
        Console.Write($"Position: X={_player.X:F2}, Y={_player.Y:F2}");
        Console.WriteLine($"Angle: {_player.Angle:F2}");
        Console.WriteLine($"FOV: {_player.FOV}");
        Console.WriteLine("\nGame is running... Press Ctrl+C to exit.");
    }
}