using System;
using System.Numerics;
using Raylib_cs;
using wolf3d.Entities;
using wolf3d.World;

namespace wolf3d.Rendering
{
    public class Renderer
    {
        private readonly int _width;
        private readonly int _height;
        
        private Texture2D[] _textures;

        public Renderer(int width, int height)
        {
            _width = width;
            _height = height;
            _textures = new Texture2D[5];

            _textures[1] = LoadTextureSafe("Textures/WallBlue.png");
            _textures[2] = LoadTextureSafe("Textures/DoorBlue.png");
            _textures[3] = LoadTextureSafe("Textures/WallStone.png");
            _textures[4] = LoadTextureSafe("Textures/WallDirt.png");
        }

        private Texture2D LoadTextureSafe(string path)
        {
            if (!System.IO.File.Exists(path))
            {
                Console.WriteLine($"ПОМИЛКА: Файл {path} не знайдено!");
            }

            return Raylib.LoadTexture(path);
        }
        
        public void Unload()
        {
            for (int i = 1; i < _textures.Length; i++)
            {
                Raylib.UnloadTexture(_textures[i]);
            }
        }

        public void Render(Player player, Map map)
        {
            Raylib.DrawRectangle(0, 0, _width, _height / 2, Color.DarkGray);
            Raylib.DrawRectangle(0, _height / 2, _width, _height / 2, Color.Black);

            for (int x = 0; x < _width; x++)
            {
                double rayAngle = (player.Angle - player.FOV / 2.0) + ((double)x / _width) * player.FOV;

                double distanceToWall = 0;
                bool hitWall = false;
                int hitWallType = 0;

                double eyeX = Math.Cos(rayAngle);
                double eyeY = Math.Sin(rayAngle);
                
                double hitX = 0, hitY = 0; 

                while (!hitWall && distanceToWall < 20.0) 
                {
                    distanceToWall += 0.02;

                    hitX = player.X + eyeX * distanceToWall;
                    hitY = player.Y + eyeY * distanceToWall;
                    
                    int testX = (int)hitX;
                    int testY = (int)hitY;

                    if (testX < 0 || testX >= map.Width || testY < 0 || testY >= map.Height)
                    {
                        hitWall = true;
                        hitWallType = 1;
                        distanceToWall = 20.0; 
                    }
                    else 
                    {
                        int cell = map.GetCell(testX, testY);
                        if (cell != 0) 
                        {
                            hitWall = true;
                            hitWallType = cell;
                        }
                    }
                }
                
                double fractX = hitX - Math.Floor(hitX);
                double fractY = hitY - Math.Floor(hitY);

                double distToVert = Math.Min(fractX, 1.0 - fractX);
                double distToHoriz = Math.Min(fractY, 1.0 - fractY);

                double wallX;
                if (distToVert < distToHoriz) 
                {
                    wallX = fractY;
                    if (eyeX < 0) wallX = 1.0 - wallX;
                } 
                else 
                {
                    wallX = fractX;
                    if (eyeY > 0) wallX = 1.0 - wallX;
                }
                
                Texture2D currentTex = _textures[hitWallType];
                
                int texX = (int)(wallX * currentTex.Width);
                
                if (texX < 0) texX = 0;
                if (texX >= currentTex.Width) texX = currentTex.Width - 1;

                distanceToWall *= Math.Cos(rayAngle - player.Angle);

                int ceiling = (int)(_height / 2.0 - _height / distanceToWall);
                int floor = _height - ceiling;
                int wallHeight = floor - ceiling;
                
                int shading = (int)(255 - (distanceToWall * 10));
                shading = Math.Clamp(shading, 50, 255);
                Color tint = new Color(shading, shading, shading, 255);
                
                if (currentTex.Id == 0 || currentTex.Height == 0)
                {
                    Color fallbackColor = hitWallType == 2 ? Color.Gold : Color.Blue;
                    Raylib.DrawLine(x, ceiling, x, floor, new Color(
                        (int)(fallbackColor.R * (shading/255f)), 
                        (int)(fallbackColor.G * (shading/255f)), 
                        (int)(fallbackColor.B * (shading/255f)), 255));
                }
                else
                {
                    Rectangle src = new Rectangle(texX, 0, 1, currentTex.Height);
                    Rectangle dst = new Rectangle(x, ceiling, 1, wallHeight);
                    Raylib.DrawTexturePro(currentTex, src, dst, Vector2.Zero, 0, tint);
                }
            }
        }
    }
}