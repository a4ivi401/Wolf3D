using System;
using Raylib_cs;
using wolf3d.Entities;
using wolf3d.World;

namespace wolf3d.Rendering
{
    public class Renderer
    {
        private readonly int _width;
        private readonly int _height;

        public Renderer(int width, int height)
        {
            _width = width;
            _height = height;
        }

        public void Render(Player player, Map map)
        {
            Raylib.DrawRectangle(0, 0, _width, _height / 2, Color.DarkGray);
            Raylib.DrawRectangle(0, _height / 2, _width, _height / 2, Color.Brown);

            for (int x = 0; x < _width; x++)
            {
                double rayAngle = (player.Angle - player.FOV / 2.0) + ((double)x / _width) * player.FOV;

                double distanceToWall = 0;
                bool hitWall = false;
                int hitWallType = 0; // Зберігаємо тип стіни, в яку влучили

                double eyeX = Math.Cos(rayAngle);
                double eyeY = Math.Sin(rayAngle);

                while (!hitWall && distanceToWall < 20.0) 
                {
                    distanceToWall += 0.05; 

                    int testX = (int)(player.X + eyeX * distanceToWall);
                    int testY = (int)(player.Y + eyeY * distanceToWall);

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

                distanceToWall *= Math.Cos(rayAngle - player.Angle);

                int ceiling = (int)(_height / 2.0 - _height / distanceToWall);
                int floor = _height - ceiling;

                int colorIntensity = (int)(255 - (distanceToWall * 12));
                if (colorIntensity < 20) colorIntensity = 20; 
                if (colorIntensity > 255) colorIntensity = 255;
                
                Color baseColor = Color.Blue; // Типовий (1)
                
                if (hitWallType == 2) baseColor = Color.Gold;      // Двері
                else if (hitWallType == 3) baseColor = Color.Green; // Зелена кімната
                else if (hitWallType == 4) baseColor = Color.Maroon; // Червона кімната

                // Застосовуємо затінення (псевдо-освітлення)
                float shade = colorIntensity / 255.0f;
                Color wallColor = new Color(
                    (int)(baseColor.R * shade),
                    (int)(baseColor.G * shade),
                    (int)(baseColor.B * shade),
                    255
                );

                Raylib.DrawLine(x, ceiling, x, floor, wallColor);
            }
        }
    }
}